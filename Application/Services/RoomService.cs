using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Application.Services;

public class RoomService
{
    private readonly IUnitOfWork _uow;
    public RoomService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<RoomDto>> GetAllAsync(string? keyword = null, string? status = null)
    {
        var rooms = await _uow.Rooms.GetAllAsync();
        var types = await _uow.RoomTypes.GetAllAsync();

        // Tối ưu: tạo map RoomTypeId -> Name để không FirstOrDefault nhiều lần
        var typeNameById = types.ToDictionary(t => t.Id, t => t.Name ?? "");

        var query = rooms.Select(r => new RoomDto
        {
            Id = r.Id,
            RoomNumber = r.RoomNumber,
            RoomTypeId = r.RoomTypeId,
            RoomTypeName = typeNameById.TryGetValue(r.RoomTypeId, out var name) ? name : "",
            Status = r.Status,
            Note = r.Note
        });

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => string.Equals(x.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(x =>
                (!string.IsNullOrEmpty(x.Status) &&
                 x.Status.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ||
                (!string.IsNullOrEmpty(x.RoomNumber) &&
                 x.RoomNumber.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                ||
                (!string.IsNullOrEmpty(x.RoomTypeName) &&
                 x.RoomTypeName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            );
        }

        return query.OrderBy(x => x.RoomNumber).ToList();
    }

    public async Task<PagedResult<RoomDto>> GetPagedAsync(string? keyword, string? status, int pageIndex, int pageSize)
    {
        var query = (await GetAllAsync(keyword, status)).AsQueryable();

        var total = query.Count();
        var items = query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<RoomDto>
        {
            Items = items,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }

    public async Task<List<RoomDto>> GetAvailableAsync()
        => await GetAllAsync(status: RoomStatuses.Available);

    public async Task CreateAsync(RoomDto dto)
    {
        Validators.Require(!string.IsNullOrWhiteSpace(dto.RoomNumber), "Số phòng không được rỗng.");

        await _uow.Rooms.AddAsync(new Room
        {
            RoomNumber = dto.RoomNumber.Trim(),
            RoomTypeId = dto.RoomTypeId,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? RoomStatuses.Available : dto.Status,
            Note = dto.Note
        });

        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(RoomDto dto)
    {
        var room = await _uow.Rooms.GetByIdAsync(dto.Id) ?? throw new Exception("Không tìm thấy phòng.");

        room.RoomNumber = dto.RoomNumber.Trim();
        room.RoomTypeId = dto.RoomTypeId;
        room.Status = dto.Status;
        room.Note = dto.Note;

        _uow.Rooms.Update(room);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var room = await _uow.Rooms.GetByIdAsync(id) ?? throw new Exception("Không tìm thấy phòng.");

        _uow.Rooms.Remove(room);
        await _uow.SaveChangesAsync();
    }
}
