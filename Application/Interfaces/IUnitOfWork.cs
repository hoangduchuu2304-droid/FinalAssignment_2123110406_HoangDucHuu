using System;
using System.Collections.Generic;
using System.Text;

using Domain.Entities;

namespace Application.Interfaces;

public interface IUnitOfWork
{
    IGenericRepository<User> Users { get; }
    IGenericRepository<RoomType> RoomTypes { get; }
    IGenericRepository<Room> Rooms { get; }
    IGenericRepository<Customer> Customers { get; }
    IGenericRepository<Booking> Bookings { get; }
    IGenericRepository<Service> Services { get; }
    IGenericRepository<BookingService> BookingServices { get; }
    IGenericRepository<Invoice> Invoices { get; }

    Task<int> SaveChangesAsync();
}

