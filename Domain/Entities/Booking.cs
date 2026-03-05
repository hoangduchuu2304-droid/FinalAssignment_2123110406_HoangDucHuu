using System;
using System.Collections.Generic;

namespace Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = null!;

    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; } // > CheckIn

    // Chuẩn nghiệp vụ: Reserved/CheckedIn/Completed/Cancelled
    public string Status { get; set; } = "Reserved";

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<BookingService> BookingServices { get; set; } = new List<BookingService>();
    public Invoice? Invoice { get; set; }
}
