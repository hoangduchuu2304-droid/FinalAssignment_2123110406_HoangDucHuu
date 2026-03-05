using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class BookingServiceDto
{
    public int BookingId { get; set; }
    public string BookingCode { get; set; } = "";

    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = "";

    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => UnitPrice * Quantity;
}
