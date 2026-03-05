using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class RoomDto
{
    public int Id { get; set; }
    public string RoomNumber { get; set; } = null!;
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = "";
    public string Status { get; set; } = "Available";
    public string? Note { get; set; }
}

