using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class RoomTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    public string? Description { get; set; }
}
