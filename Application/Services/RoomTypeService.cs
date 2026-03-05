
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class RoomTypeService
{
    private readonly IUnitOfWork _uow;
    public RoomTypeService(IUnitOfWork uow) => _uow = uow;

    public async Task<List<RoomTypeDto>> GetAllAsync(string? keyword = null)
    {
        var list = await _uow.RoomTypes.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(keyword))
            list = list.Where(x => x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

        return list.Select(x => new RoomTypeDto
        {
            Id = x.Id,
            Name = x.Name,
            PricePerNight = x.PricePerNight,
            Capacity = x.Capacity,
            Description = x.Description
        }).ToList();
    }

    public async Task CreateAsync(RoomTypeDto dto)
    {
        Validators.Require(!string.IsNullOrWhiteSpace(dto.Name), "Tên loại phòng không được rỗng.");
        Validators.Require(dto.PricePerNight >= 0, "Giá không hợp lệ.");
        Validators.Require(dto.Capacity > 0, "Sức chứa phải > 0.");

        await _uow.RoomTypes.AddAsync(new RoomType
        {
            Name = dto.Name.Trim(),
            PricePerNight = dto.PricePerNight,
            Capacity = dto.Capacity,
            Description = dto.Description
        });
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(RoomTypeDto dto)
    {
        var entity = await _uow.RoomTypes.GetByIdAsync(dto.Id) ?? throw new Exception("Không tìm thấy loại phòng.");
        entity.Name = dto.Name.Trim();
        entity.PricePerNight = dto.PricePerNight;
        entity.Capacity = dto.Capacity;
        entity.Description = dto.Description;

        _uow.RoomTypes.Update(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _uow.RoomTypes.GetByIdAsync(id) ?? throw new Exception("Không tìm thấy loại phòng.");
        _uow.RoomTypes.Remove(entity);
        await _uow.SaveChangesAsync();
    }
}

