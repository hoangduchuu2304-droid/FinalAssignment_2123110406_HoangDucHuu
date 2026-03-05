using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string Role { get; set; } = "Staff"; // Admin/Staff
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
