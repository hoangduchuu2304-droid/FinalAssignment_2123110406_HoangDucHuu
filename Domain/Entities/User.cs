using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public string Role { get; set; } = "Staff"; // Admin/Staff
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public ICollection<Booking> CreatedBookings { get; set; } = new List<Booking>();
}
