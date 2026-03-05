using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string IdentityNumber { get; set; } = null!; // CCCD
    public string PhoneNumber { get; set; } = null!;
    public string? Email { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}

