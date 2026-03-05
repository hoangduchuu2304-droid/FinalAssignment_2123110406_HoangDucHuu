using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class RoomType
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; } = 2;
    public string? Description { get; set; }

    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
