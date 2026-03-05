using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class BookingDto
{
    public int Id { get; set; }
    public string BookingCode { get; set; } = "";

    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = "";

    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = "";

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    public string Status { get; set; } = "Active"; // Active/Completed/Cancelled

    public int CreatedByUserId { get; set; }
    public string CreatedByUsername { get; set; } = "";

    public DateTime CreatedAt { get; set; }
}

