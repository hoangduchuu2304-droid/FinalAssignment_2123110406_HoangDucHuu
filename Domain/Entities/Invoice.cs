using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public string InvoiceCode { get; set; } = null!;

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;

    public decimal RoomAmount { get; set; }
    public decimal ServiceAmount { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }

    public bool IsPaid { get; set; }
    public DateTime? PaidAt { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
