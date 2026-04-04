using System;
using System.Collections.Generic;
using System.Text;

using Application.Interfaces;

namespace Application.Services;

public class DashboardSummary
{
    public int TotalRooms { get; set; }
    public int AvailableRooms { get; set; }
    public int OccupiedRooms { get; set; }

    public int TotalBookings { get; set; }
    public int ActiveBookings { get; set; }
    public int CompletedBookings { get; set; }
    public int CancelledBookings { get; set; }

    public int TotalInvoices { get; set; }
    public int UnpaidInvoices { get; set; }
    public int PaidInvoices { get; set; }

    public decimal RevenuePaid { get; set; }
}

public class DashboardService
{
    private readonly IUnitOfWork _uow;
    public DashboardService(IUnitOfWork uow) => _uow = uow;

    public async Task<DashboardSummary> GetSummaryAsync(DateTime fromDate, DateTime toDate)
    {
        // normalize date range
        var from = fromDate.Date;
        var to = toDate.Date.AddDays(1).AddTicks(-1);

        var rooms = await _uow.Rooms.GetAllAsync();
        var bookings = await _uow.Bookings.GetAllAsync();
        var invoices = await _uow.Invoices.GetAllAsync();

        var totalRooms = rooms.Count;
        var availableRooms = rooms.Count(r => r.Status == RoomStatuses.Available);
        var occupiedRooms = rooms.Count(r => r.Status == RoomStatuses.Occupied);

        var totalBookings = bookings.Count;
        var activeBookings = bookings.Count(b => b.Status == BookingStatuses.Reserved || b.Status == BookingStatuses.CheckedIn);
        var completedBookings = bookings.Count(b => b.Status == BookingStatuses.Completed);
        var cancelledBookings = bookings.Count(b => b.Status == BookingStatuses.Cancelled);

        var totalInvoices = invoices.Count;
        var paidInvoices = invoices.Count(i => i.IsPaid);
        var unpaidInvoices = invoices.Count(i => !i.IsPaid);

        // Revenue: chỉ tính hóa đơn đã paid, trong khoảng ngày PaidAt
        var revenuePaid = invoices
            .Where(i => i.IsPaid && i.PaidAt.HasValue && i.PaidAt.Value >= from && i.PaidAt.Value <= to)
            .Sum(i => i.TotalAmount);

        return new DashboardSummary
        {
            TotalRooms = totalRooms,
            AvailableRooms = availableRooms,
            OccupiedRooms = occupiedRooms,

            TotalBookings = totalBookings,
            ActiveBookings = activeBookings,
            CompletedBookings = completedBookings,
            CancelledBookings = cancelledBookings,

            TotalInvoices = totalInvoices,
            PaidInvoices = paidInvoices,
            UnpaidInvoices = unpaidInvoices,

            RevenuePaid = revenuePaid
        };
    }
}
