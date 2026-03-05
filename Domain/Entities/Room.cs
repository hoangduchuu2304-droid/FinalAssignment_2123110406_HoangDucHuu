using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Room
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int RoomTypeId { get; set; }
    public RoomType RoomType { get; set; } = null!;

    public string Status { get; set; } = "Available"; // Available/Occupied/Maintenance
    public string? Note { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
