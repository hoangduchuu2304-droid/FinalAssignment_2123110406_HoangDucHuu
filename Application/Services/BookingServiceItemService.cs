using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class BookingServiceItemService
{
    private readonly IUnitOfWork _uow;
    public BookingServiceItemService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<BookingService>> GetByBookingAsync(int bookingId)
        => await _uow.BookingServices.FindAsync(x => x.BookingId == bookingId);

    public async Task AddOrIncreaseAsync(int bookingId, int serviceId, int quantity)
    {
        Validators.Require(quantity > 0, "Số lượng phải > 0.");

        var booking = await _uow.Bookings.GetByIdAsync(bookingId)
            ?? throw new Exception("Booking không tồn tại.");

        Validators.Require(booking.Status != "Cancelled" && booking.Status != "Completed",
            "Không thể thêm dịch vụ cho booking đã hoàn tất/đã hủy.");

        var service = await _uow.Services.GetByIdAsync(serviceId)
            ?? throw new Exception("Dịch vụ không tồn tại.");

        Validators.Require(service.IsActive, "Dịch vụ đang ngừng hoạt động.");

        // Vì composite key nên không có GetById(int)
        var existing = (await _uow.BookingServices.FindAsync(x =>
            x.BookingId == bookingId && x.ServiceId == serviceId)).FirstOrDefault();

        if (existing == null)
        {
            await _uow.BookingServices.AddAsync(new BookingService
            {
                BookingId = bookingId,
                ServiceId = serviceId,
                Quantity = quantity,
                UnitPrice = service.UnitPrice // snapshot
            });
        }
        else
        {
            existing.Quantity += quantity;
            _uow.BookingServices.Update(existing);
        }

        await _uow.SaveChangesAsync();
    }

    public async Task UpdateQuantityAsync(int bookingId, int serviceId, int quantity)
    {
        Validators.Require(quantity > 0, "Số lượng phải > 0.");

        var booking = await _uow.Bookings.GetByIdAsync(bookingId)
            ?? throw new Exception("Booking không tồn tại.");

        Validators.Require(booking.Status != "Cancelled" && booking.Status != "Completed",
            "Không thể sửa dịch vụ của booking đã hoàn tất/đã hủy.");

        var item = (await _uow.BookingServices.FindAsync(x =>
            x.BookingId == bookingId && x.ServiceId == serviceId)).FirstOrDefault()
            ?? throw new Exception("Dòng dịch vụ không tồn tại.");

        item.Quantity = quantity;
        _uow.BookingServices.Update(item);
        await _uow.SaveChangesAsync();
    }

    public async Task RemoveAsync(int bookingId, int serviceId)
    {
        var booking = await _uow.Bookings.GetByIdAsync(bookingId)
            ?? throw new Exception("Booking không tồn tại.");

        Validators.Require(booking.Status != "Cancelled" && booking.Status != "Completed",
            "Không thể xóa dịch vụ của booking đã hoàn tất/đã hủy.");

        var item = (await _uow.BookingServices.FindAsync(x =>
            x.BookingId == bookingId && x.ServiceId == serviceId)).FirstOrDefault()
            ?? throw new Exception("Dòng dịch vụ không tồn tại.");

        _uow.BookingServices.Remove(item);
        await _uow.SaveChangesAsync();
    }

    public async Task<decimal> GetServiceAmountAsync(int bookingId)
    {
        var items = await _uow.BookingServices.FindAsync(x => x.BookingId == bookingId);
        return items.Sum(x => x.UnitPrice * x.Quantity);
    }
}
