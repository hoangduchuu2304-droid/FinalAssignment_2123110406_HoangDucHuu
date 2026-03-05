using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _db;
    protected readonly DbSet<T> _set;

    private static readonly PropertyInfo? _idProp = typeof(T).GetProperty("Id");

    public GenericRepository(AppDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public Task<List<T>> GetAllAsync()
        => _set.AsNoTracking().ToListAsync();

    public Task<T?> GetByIdAsync(int id)
        => _set.AsNoTracking()
               .FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id);

    public Task AddAsync(T entity)
        => _set.AddAsync(entity).AsTask();

    // ✅ FIX TRIỆT ĐỂ lỗi "already being tracked"
    public void Update(T entity)
    {
        var id = GetId(entity);

        // tìm entity đang bị track trong DbContext (Local)
        var tracked = _set.Local.FirstOrDefault(e => GetId(e) == id);
        if (tracked != null && !ReferenceEquals(tracked, entity))
        {
            _db.Entry(tracked).State = EntityState.Detached;
        }

        _set.Attach(entity);
        _db.Entry(entity).State = EntityState.Modified;
    }

    public void Remove(T entity)
    {
        var id = GetId(entity);

        var tracked = _set.Local.FirstOrDefault(e => GetId(e) == id);
        if (tracked != null && !ReferenceEquals(tracked, entity))
        {
            _db.Entry(tracked).State = EntityState.Detached;
        }

        _set.Attach(entity);
        _set.Remove(entity);
    }

    public IQueryable<T> Query() => _set.AsNoTracking().AsQueryable();


    public Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => _set.AsNoTracking().Where(predicate).ToListAsync();

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        => _set.AsNoTracking().AnyAsync(predicate);

    private static int GetId(T entity)
    {
        if (_idProp == null)
            throw new InvalidOperationException($"Entity {typeof(T).Name} không có property 'Id'.");

        var val = _idProp.GetValue(entity);
        if (val == null) return 0;

        return Convert.ToInt32(val);
    }
}
