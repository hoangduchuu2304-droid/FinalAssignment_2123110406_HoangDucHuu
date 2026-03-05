using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class InvoiceDto
{
    public int Id { get; set; }
    public string InvoiceCode { get; set; } = "";

    public int BookingId { get; set; }
    public string BookingCode { get; set; } = "";

    public string RoomNumber { get; set; } = "";
    public string CustomerName { get; set; } = "";

    public decimal RoomAmount { get; set; }
    public decimal ServiceAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public string PaymentMethod { get; set; } = "Cash";

    public DateTime CreatedAt { get; set; }
}
