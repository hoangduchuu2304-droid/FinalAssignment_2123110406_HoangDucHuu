using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class BookingService
{
    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public int ServiceId { get; set; }
    public Service Service { get; set; } = null!;

    public int Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; } // snapshot tại thời điểm dùng
}

