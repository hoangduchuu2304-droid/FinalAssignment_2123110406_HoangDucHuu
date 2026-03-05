using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<BookingService> BookingServices => Set<BookingService>();
    public DbSet<Invoice> Invoices => Set<Invoice>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("Users");
            e.HasKey(x => x.Id);
            e.Property(x => x.Username).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Username).IsUnique();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.Role).HasMaxLength(20).IsRequired();
            e.Property(x => x.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<RoomType>(e =>
        {
            e.ToTable("RoomTypes");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(50).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.PricePerNight).HasColumnType("decimal(18,2)");
            e.Property(x => x.Description).HasMaxLength(200);
        });

        modelBuilder.Entity<Room>(e =>
        {
            e.ToTable("Rooms");
            e.HasKey(x => x.Id);
            e.Property(x => x.RoomNumber).HasMaxLength(10).IsRequired();
            e.HasIndex(x => x.RoomNumber).IsUnique();
            e.Property(x => x.Status).HasMaxLength(20).IsRequired();
            e.Property(x => x.Note).HasMaxLength(200);

            e.HasOne(x => x.RoomType)
             .WithMany(rt => rt.Rooms)
             .HasForeignKey(x => x.RoomTypeId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.ToTable("Customers");
            e.HasKey(x => x.Id);
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            e.Property(x => x.IdentityNumber).HasMaxLength(12).IsRequired();
            e.Property(x => x.PhoneNumber).HasMaxLength(15).IsRequired();
            e.Property(x => x.Email).HasMaxLength(100);

            e.HasIndex(x => x.IdentityNumber).IsUnique();
            e.HasIndex(x => x.PhoneNumber).IsUnique();
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.ToTable("Bookings");
            e.HasKey(x => x.Id);

            e.Property(x => x.BookingCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.BookingCode).IsUnique();

            e.Property(x => x.Status).HasMaxLength(20).IsRequired();

            e.HasOne(x => x.Customer)
             .WithMany(c => c.Bookings)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Room)
             .WithMany(r => r.Bookings)
             .HasForeignKey(x => x.RoomId)
             .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.CreatedByUser)
             .WithMany(u => u.CreatedBookings)
             .HasForeignKey(x => x.CreatedByUserId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Service>(e =>
        {
            e.ToTable("Services");
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(100).IsRequired();
            e.HasIndex(x => x.Name).IsUnique();
            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");
            e.Property(x => x.Unit).HasMaxLength(20).IsRequired();
            e.Property(x => x.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<BookingService>(e =>
        {
            e.ToTable("BookingServices");
            e.HasKey(x => new { x.BookingId, x.ServiceId });

            e.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");

            e.HasOne(x => x.Booking)
             .WithMany(b => b.BookingServices)
             .HasForeignKey(x => x.BookingId);

            e.HasOne(x => x.Service)
             .WithMany(s => s.BookingServices)
             .HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<Invoice>(e =>
        {
            e.ToTable("Invoices");
            e.HasKey(x => x.Id);

            e.Property(x => x.InvoiceCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => x.InvoiceCode).IsUnique();
            e.HasIndex(x => x.BookingId).IsUnique(); // 1 booking 1 invoice

            e.Property(x => x.RoomAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.ServiceAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.Discount).HasColumnType("decimal(18,2)");
            e.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.PaymentMethod).HasMaxLength(20).IsRequired();

            e.HasOne(x => x.Booking)
             .WithOne(b => b.Invoice)
             .HasForeignKey<Invoice>(x => x.BookingId)
             .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
