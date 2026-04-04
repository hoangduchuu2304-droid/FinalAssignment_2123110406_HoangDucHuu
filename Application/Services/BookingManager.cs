using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class BookingManager
{
    private readonly IUnitOfWork _uow;
    public BookingManager(IUnitOfWork uow) => _uow = uow;

    public async Task<List<Booking>> GetAllAsync(string? keyword = null, string? status = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        var q = _uow.Bookings.Query();

        if (!string.IsNullOrWhiteSpace(keyword))
            q = q.Where(b => b.BookingCode.Contains(keyword));

        if (!string.IsNullOrWhiteSpace(status))
            q = q.Where(b => b.Status == status);

        if (fromDate.HasValue)
        {
            var from = fromDate.Value.Date;
            q = q.Where(b => b.CheckIn >= from);
        }

        if (toDate.HasValue)
        {
            var to = toDate.Value.Date;
            q = q.Where(b => b.CheckOut <= to);
        }

        return q.OrderByDescending(x => x.CreatedAt).ToList();
    }

    // ✅ <= 20 ký tự: "BK" + yyyyMMddHHmmss(14) + 4 digits = 20
    private static string NewBookingCodeRaw()
        => $"BK{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(1000, 9999)}";

    private static DateTime D(DateTime x) => x.Date;

    public async Task CreateAsync(int customerId, int roomId, DateTime checkIn, DateTime checkOut, int createdByUserId)
    {
        checkIn = D(checkIn);
        checkOut = D(checkOut);

        Validators.Require(checkOut > checkIn, "CheckOut phải sau CheckIn.");

        var room = await _uow.Rooms.GetByIdAsync(roomId) ?? throw new Exception("Không tìm thấy phòng.");
        Validators.Require(room.Status != RoomStatuses.Maintenance, "Phòng đang bảo trì.");

        // Chống trùng lịch: newIn < oldOut && oldIn < newOut
        var hasOverlap = await _uow.Bookings.AnyAsync(b =>
            b.RoomId == roomId &&
            b.Status != BookingStatuses.Cancelled &&
            b.Status != BookingStatuses.Completed &&
            checkIn < b.CheckOut &&
            b.CheckIn < checkOut
        );
        Validators.Require(!hasOverlap, "Phòng đã có booking trùng thời gian.");

        // ✅ đảm bảo code không trùng (rất hiếm nhưng vẫn nên có)
        string code;
        int tries = 0;
        do
        {
            code = NewBookingCodeRaw();
            tries++;
            if (tries > 10) throw new Exception("Không thể tạo BookingCode (quá nhiều lần trùng).");
        }
        while (await _uow.Bookings.AnyAsync(x => x.BookingCode == code));

        await _uow.Bookings.AddAsync(new Booking
        {
            BookingCode = code,
            CustomerId = customerId,
            RoomId = roomId,
            CheckIn = checkIn,
            CheckOut = checkOut,
            Status = BookingStatuses.Reserved,
            CreatedByUserId = createdByUserId,
            CreatedAt = DateTime.Now
        });

        await _uow.SaveChangesAsync();
    }

    public async Task CheckInAsync(int bookingId)
    {
        var b = await _uow.Bookings.GetByIdAsync(bookingId) ?? throw new Exception("Không tìm thấy booking.");
        Validators.Require(b.Status == BookingStatuses.Reserved, "Chỉ check-in khi booking ở trạng thái Reserved.");

        var room = await _uow.Rooms.GetByIdAsync(b.RoomId) ?? throw new Exception("Không tìm thấy phòng.");
        Validators.Require(room.Status == RoomStatuses.Available, "Phòng không sẵn sàng để check-in.");
        Validators.Require(room.Status != RoomStatuses.Maintenance, "Phòng đang bảo trì.");

        b.Status = BookingStatuses.CheckedIn;
        room.Status = RoomStatuses.Occupied;

        _uow.Bookings.Update(b);
        _uow.Rooms.Update(room);
        await _uow.SaveChangesAsync();
    }

    public async Task CompleteAsync(int bookingId)
    {
        var b = await _uow.Bookings.GetByIdAsync(bookingId) ?? throw new Exception("Không tìm thấy booking.");
        Validators.Require(b.Status == BookingStatuses.CheckedIn, "Chỉ hoàn tất khi booking đang CheckedIn.");

        var room = await _uow.Rooms.GetByIdAsync(b.RoomId) ?? throw new Exception("Không tìm thấy phòng.");

        b.Status = BookingStatuses.Completed;
        room.Status = RoomStatuses.Available;

        _uow.Bookings.Update(b);
        _uow.Rooms.Update(room);
        await _uow.SaveChangesAsync();
    }

    public async Task<PagedResult<Booking>> GetPagedAsync(
        string? keyword,
        string? status,
        DateTime? fromDate,
        DateTime? toDate,
        int pageIndex,
        int pageSize)
    {
        var q = (await GetAllAsync(keyword, status, fromDate, toDate)).AsQueryable();

        var total = q.Count();

        var items = q
            .OrderByDescending(b => b.CreatedAt)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<Booking>
        {
            Items = items,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }


    public async Task CancelAsync(int bookingId)
    {
        var b = await _uow.Bookings.GetByIdAsync(bookingId) ?? throw new Exception("Không tìm thấy booking.");
        Validators.Require(b.Status != BookingStatuses.Completed && b.Status != BookingStatuses.Cancelled, "Booking đã hoàn tất hoặc đã bị hủy.");

        var room = await _uow.Rooms.GetByIdAsync(b.RoomId) ?? throw new Exception("Không tìm thấy phòng.");

        if (b.Status == BookingStatuses.CheckedIn)
        {
            room.Status = RoomStatuses.Available;
            _uow.Rooms.Update(room);
        }

        b.Status = BookingStatuses.Cancelled;
        _uow.Bookings.Update(b);

        await _uow.SaveChangesAsync();
    }
}
