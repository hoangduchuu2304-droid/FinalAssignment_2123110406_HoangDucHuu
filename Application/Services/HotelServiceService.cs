using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class HotelServiceService
{
    private readonly IUnitOfWork _uow;

    public HotelServiceService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<List<ServiceDto>> GetAllAsync(string? keyword = null)
    {
        var list = await _uow.Services.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            list = list
                .Where(s => s.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return list.Select(s => new ServiceDto
        {
            Id = s.Id,
            Name = s.Name,
            UnitPrice = s.UnitPrice,
            Unit = s.Unit,
            IsActive = s.IsActive
        }).ToList();
    }

    public async Task<ServiceDto?> GetByIdAsync(int id)
    {
        var s = await _uow.Services.GetByIdAsync(id);
        if (s == null) return null;

        return new ServiceDto
        {
            Id = s.Id,
            Name = s.Name,
            UnitPrice = s.UnitPrice,
            Unit = s.Unit,
            IsActive = s.IsActive
        };
    }

    public async Task CreateAsync(ServiceDto dto)
    {
        Validators.Require(!string.IsNullOrWhiteSpace(dto.Name), "Tên dịch vụ không được rỗng.");
        Validators.Require(dto.UnitPrice >= 0, "Giá không hợp lệ.");

        var entity = new Service
        {
            Name = dto.Name.Trim(),
            UnitPrice = dto.UnitPrice,
            Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "lần" : dto.Unit.Trim(),
            IsActive = dto.IsActive
        };

        await _uow.Services.AddAsync(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(ServiceDto dto)
    {
        Validators.Require(dto.Id > 0, "Dịch vụ không hợp lệ.");
        Validators.Require(!string.IsNullOrWhiteSpace(dto.Name), "Tên dịch vụ không được rỗng.");
        Validators.Require(dto.UnitPrice >= 0, "Giá không hợp lệ.");

        var entity = await _uow.Services.GetByIdAsync(dto.Id)
            ?? throw new Exception("Không tìm thấy dịch vụ.");

        entity.Name = dto.Name.Trim();
        entity.UnitPrice = dto.UnitPrice;
        entity.Unit = string.IsNullOrWhiteSpace(dto.Unit) ? "lần" : dto.Unit.Trim();
        entity.IsActive = dto.IsActive;

        _uow.Services.Update(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _uow.Services.GetByIdAsync(id)
            ?? throw new Exception("Không tìm thấy dịch vụ.");

        _uow.Services.Remove(entity);
        await _uow.SaveChangesAsync();
    }
}
