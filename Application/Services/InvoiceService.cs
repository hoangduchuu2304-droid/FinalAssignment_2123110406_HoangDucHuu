using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class InvoiceService
{
    private readonly IUnitOfWork _uow;
    public InvoiceService(IUnitOfWork uow) => _uow = uow;

    // ✅ <= 20 ký tự vì DB HasMaxLength(20)
    // "INV"(3) + yyyyMMddHHmmss(14) + 3 digits = 20
    private static string NewInvoiceCodeRaw()
        => $"INV{DateTime.Now:yyyyMMddHHmmss}{Random.Shared.Next(100, 999)}";

    public static string NewInvoiceCode()
        => NewInvoiceCodeRaw();

    public async Task<List<InvoiceDto>> GetAllAsync(string? keyword = null)
    {
        var invoices = await _uow.Invoices.GetAllAsync();
        var bookings = await _uow.Bookings.GetAllAsync();
        var rooms = await _uow.Rooms.GetAllAsync();
        var customers = await _uow.Customers.GetAllAsync();

        var bookingMap = bookings.ToDictionary(x => x.Id);
        var roomMap = rooms.ToDictionary(x => x.Id);
        var customerMap = customers.ToDictionary(x => x.Id);

        var list = new List<InvoiceDto>(invoices.Count);

        foreach (var i in invoices)
        {
            if (!bookingMap.TryGetValue(i.BookingId, out var b)) continue;
            if (!roomMap.TryGetValue(b.RoomId, out var r)) continue;
            if (!customerMap.TryGetValue(b.CustomerId, out var c)) continue;

            list.Add(new InvoiceDto
            {
                Id = i.Id,
                InvoiceCode = i.InvoiceCode,
                BookingId = i.BookingId,
                BookingCode = b.BookingCode,
                RoomNumber = r.RoomNumber,
                CustomerName = c.FullName,
                RoomAmount = i.RoomAmount,
                ServiceAmount = i.ServiceAmount,
                Discount = i.Discount,
                TotalAmount = i.TotalAmount,
                IsPaid = i.IsPaid,
                PaidAt = i.PaidAt,
                PaymentMethod = i.PaymentMethod,
                CreatedAt = i.CreatedAt
            });
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            list = list.Where(x =>
                x.InvoiceCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                x.BookingCode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                x.CustomerName.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        return list.OrderByDescending(x => x.CreatedAt).ToList();
    }

    public async Task CreateFromBookingAsync(int bookingId, decimal discount)
    {
        Validators.Require(discount >= 0, "Discount không hợp lệ.");

        var booking = await _uow.Bookings.GetByIdAsync(bookingId)
            ?? throw new Exception("Booking không tồn tại.");

        Validators.Require(booking.Status == "Completed",
            "Chỉ tạo hóa đơn khi booking đã hoàn tất (Completed).");

        var existed = await _uow.Invoices.AnyAsync(x => x.BookingId == bookingId);
        if (existed) throw new Exception("Booking này đã có hóa đơn.");

        var room = await _uow.Rooms.GetByIdAsync(booking.RoomId)
            ?? throw new Exception("Không tìm thấy phòng.");

        var roomType = await _uow.RoomTypes.GetByIdAsync(room.RoomTypeId)
            ?? throw new Exception("Không tìm thấy loại phòng.");

        var nights = (booking.CheckOut.Date - booking.CheckIn.Date).Days;
        Validators.Require(nights > 0, "Số đêm không hợp lệ.");

        var roomAmount = nights * roomType.PricePerNight;

        var items = await _uow.BookingServices.FindAsync(x => x.BookingId == bookingId);
        var serviceAmount = items.Sum(x => x.UnitPrice * x.Quantity);

        var total = roomAmount + serviceAmount - discount;
        Validators.Require(total >= 0, "Tổng tiền không hợp lệ.");

        // ✅ đảm bảo InvoiceCode không trùng (rất hiếm nhưng vẫn nên có)
        string code;
        int tries = 0;
        do
        {
            code = NewInvoiceCodeRaw();
            tries++;
            if (tries > 10) throw new Exception("Không thể tạo InvoiceCode (quá nhiều lần trùng).");
        }
        while (await _uow.Invoices.AnyAsync(x => x.InvoiceCode == code));

        await _uow.Invoices.AddAsync(new Invoice
        {
            InvoiceCode = code,
            BookingId = bookingId,
            RoomAmount = roomAmount,
            ServiceAmount = serviceAmount,
            Discount = discount,
            TotalAmount = total,
            IsPaid = false,
            PaymentMethod = "Cash",
            CreatedAt = DateTime.Now
        });

        await _uow.SaveChangesAsync();
    }

    public async Task PayAsync(int invoiceId, string paymentMethod)
    {
        Validators.Require(!string.IsNullOrWhiteSpace(paymentMethod), "PaymentMethod không hợp lệ.");

        var inv = await _uow.Invoices.GetByIdAsync(invoiceId)
            ?? throw new Exception("Không tìm thấy hóa đơn.");

        Validators.Require(!inv.IsPaid, "Hóa đơn đã được thanh toán.");

        inv.IsPaid = true;
        inv.PaidAt = DateTime.Now;
        inv.PaymentMethod = paymentMethod;

        _uow.Invoices.Update(inv);
        await _uow.SaveChangesAsync();
    }
}
