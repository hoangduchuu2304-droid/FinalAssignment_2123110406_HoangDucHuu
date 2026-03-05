using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public decimal UnitPrice { get; set; }
    public string Unit { get; set; } = "/lần";
    public bool IsActive { get; set; }
}
