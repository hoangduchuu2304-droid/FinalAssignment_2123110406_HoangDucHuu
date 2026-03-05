using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class CustomerDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = null!;
    public string IdentityNumber { get; set; } = null!; // CCCD
    public string PhoneNumber { get; set; } = null!;
    public string? Email { get; set; }
}

