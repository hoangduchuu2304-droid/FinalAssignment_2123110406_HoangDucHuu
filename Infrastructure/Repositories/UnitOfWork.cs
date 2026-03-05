using System;
using System.Collections.Generic;
using System.Text;

using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _db;

    public UnitOfWork(AppDbContext db)
    {
        _db = db;
        Users = new GenericRepository<User>(_db);
        RoomTypes = new GenericRepository<RoomType>(_db);
        Rooms = new GenericRepository<Room>(_db);
        Customers = new GenericRepository<Customer>(_db);
        Bookings = new GenericRepository<Booking>(_db);
        Services = new GenericRepository<Service>(_db);
        BookingServices = new GenericRepository<BookingService>(_db);
        Invoices = new GenericRepository<Invoice>(_db);
    }

    public IGenericRepository<User> Users { get; }
    public IGenericRepository<RoomType> RoomTypes { get; }
    public IGenericRepository<Room> Rooms { get; }
    public IGenericRepository<Customer> Customers { get; }
    public IGenericRepository<Booking> Bookings { get; }
    public IGenericRepository<Service> Services { get; }
    public IGenericRepository<BookingService> BookingServices { get; }
    public IGenericRepository<Invoice> Invoices { get; }

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
