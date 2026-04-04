using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class CustomerService
{
    private readonly IUnitOfWork _uow;

    public CustomerService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<List<CustomerDto>> GetAllAsync(string? keyword = null)
    {
        var customers = await _uow.Customers.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim().ToLower();
            customers = customers.Where(c =>
                    (c.FullName ?? "").ToLower().Contains(keyword)
                    || (c.IdentityNumber ?? "").ToLower().Contains(keyword)
                    || (c.PhoneNumber ?? "").ToLower().Contains(keyword)
                    || (c.Email != null && c.Email.ToLower().Contains(keyword))
                )
                .ToList();
        }

        return customers.Select(c => new CustomerDto
        {
            Id = c.Id,
            FullName = c.FullName,
            IdentityNumber = c.IdentityNumber,
            PhoneNumber = c.PhoneNumber,
            Email = c.Email
        }).ToList();
    }

    public async Task<PagedResult<CustomerDto>> GetPagedAsync(
        string? keyword,
        string? identityNumber,
        string? phoneNumber,
        int pageIndex,
        int pageSize)
    {
        var query = (await GetAllAsync(keyword)).AsQueryable();

        if (!string.IsNullOrWhiteSpace(identityNumber))
        {
            identityNumber = identityNumber.Trim();
            query = query.Where(x => (x.IdentityNumber ?? string.Empty).Contains(identityNumber, StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(phoneNumber))
        {
            phoneNumber = phoneNumber.Trim();
            query = query.Where(x => (x.PhoneNumber ?? string.Empty).Contains(phoneNumber, StringComparison.OrdinalIgnoreCase));
        }

        var total = query.Count();
        var items = query
            .OrderBy(x => x.FullName)
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<CustomerDto>
        {
            Items = items,
            TotalCount = total,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }

    public async Task CreateAsync(CustomerDto dto)
    {
        dto.FullName = dto.FullName?.Trim() ?? "";
        dto.IdentityNumber = dto.IdentityNumber?.Trim() ?? "";
        dto.PhoneNumber = dto.PhoneNumber?.Trim() ?? "";
        dto.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();

        // ✅ validate cơ bản
        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new Exception("Họ tên không được để trống.");

        if (string.IsNullOrWhiteSpace(dto.IdentityNumber))
            throw new Exception("CCCD không được để trống.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new Exception("SĐT không được để trống.");

        // ✅ check trùng CCCD & SĐT
        var all = await _uow.Customers.GetAllAsync();

        if (all.Any(x => x.IdentityNumber == dto.IdentityNumber))
            throw new Exception("CCCD đã tồn tại. Vui lòng nhập CCCD khác.");

        if (all.Any(x => x.PhoneNumber == dto.PhoneNumber))
            throw new Exception("Số điện thoại đã tồn tại. Vui lòng nhập số khác.");

        var entity = new Customer
        {
            FullName = dto.FullName,
            IdentityNumber = dto.IdentityNumber,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email
        };

        await _uow.Customers.AddAsync(entity);
        await _uow.SaveChangesAsync();
    }

    public async Task UpdateAsync(CustomerDto dto)
    {
        dto.FullName = dto.FullName?.Trim() ?? "";
        dto.IdentityNumber = dto.IdentityNumber?.Trim() ?? "";
        dto.PhoneNumber = dto.PhoneNumber?.Trim() ?? "";
        dto.Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim();

        var customer = await _uow.Customers.GetByIdAsync(dto.Id);
        if (customer == null) throw new Exception("Khách hàng không tồn tại.");

        if (string.IsNullOrWhiteSpace(dto.FullName))
            throw new Exception("Họ tên không được để trống.");

        if (string.IsNullOrWhiteSpace(dto.IdentityNumber))
            throw new Exception("CCCD không được để trống.");

        if (string.IsNullOrWhiteSpace(dto.PhoneNumber))
            throw new Exception("SĐT không được để trống.");

        var all = await _uow.Customers.GetAllAsync();

        // ✅ check trùng CCCD (trừ chính nó)
        if (all.Any(x => x.IdentityNumber == dto.IdentityNumber && x.Id != dto.Id))
            throw new Exception("CCCD đã tồn tại. Vui lòng nhập CCCD khác.");

        // ✅ check trùng SĐT (trừ chính nó)
        if (all.Any(x => x.PhoneNumber == dto.PhoneNumber && x.Id != dto.Id))
            throw new Exception("Số điện thoại đã tồn tại. Vui lòng nhập số khác.");

        customer.FullName = dto.FullName;
        customer.IdentityNumber = dto.IdentityNumber;
        customer.PhoneNumber = dto.PhoneNumber;
        customer.Email = dto.Email;

        _uow.Customers.Update(customer);
        await _uow.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var customer = await _uow.Customers.GetByIdAsync(id);
        if (customer == null) throw new Exception("Khách hàng không tồn tại.");

        _uow.Customers.Remove(customer);
        await _uow.SaveChangesAsync();
    }
}
