using System;
using System.Collections.Generic;
using System.Text;

using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class AuthService
{
    private readonly IUnitOfWork _uow;
    public AuthService(IUnitOfWork uow) => _uow = uow;

    public async Task<User> LoginAsync(string username, string password)
    {
        username = username.Trim();
        var users = await _uow.Users.GetAllAsync();
        var user = users.FirstOrDefault(x => x.Username == username);

        if (user == null || !user.IsActive) throw new Exception("Tài khoản không tồn tại hoặc bị khóa.");

        var hash = PasswordHasher.Sha256(password);
        if (!string.Equals(user.PasswordHash, hash, StringComparison.OrdinalIgnoreCase))
            throw new Exception("Sai mật khẩu.");

        return user;
    }

    public async Task ChangePasswordAsync(int userId, string oldPass, string newPass)
    {
        if (!Validators.PasswordStrong.IsMatch(newPass))
            throw new Exception("Mật khẩu yếu: >=8 ký tự, có hoa, thường, số, ký tự đặc biệt.");

        var user = await _uow.Users.GetByIdAsync(userId) ?? throw new Exception("User không tồn tại.");

        if (!string.Equals(user.PasswordHash, PasswordHasher.Sha256(oldPass), StringComparison.OrdinalIgnoreCase))
            throw new Exception("Mật khẩu cũ không đúng.");

        user.PasswordHash = PasswordHasher.Sha256(newPass);
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync();
    }

    public async Task KhoiTaoTaiKhoanMacDinhAsync()
    {
        var users = await _uow.Users.GetAllAsync();

        var now = DateTime.Now;

        // admin
        if (!users.Any(u => u.Username == "admin"))
        {
            await _uow.Users.AddAsync(new User
            {
                Username = "admin",
                PasswordHash = PasswordHasher.Sha256("Admin@123"),
                Role = Roles.Admin,
                IsActive = true,
                CreatedAt = now
            });
        }

        // lễ tân
        if (!users.Any(u => u.Username == "le_tan"))
        {
            await _uow.Users.AddAsync(new User
            {
                Username = "le_tan",
                PasswordHash = PasswordHasher.Sha256("Letan@123"),
                Role = Roles.Receptionist,
                IsActive = true,
                CreatedAt = now
            });
        }

        // kế toán
        if (!users.Any(u => u.Username == "ke_toan"))
        {
            await _uow.Users.AddAsync(new User
            {
                Username = "ke_toan",
                PasswordHash = PasswordHasher.Sha256("Ketoan@123"),
                Role = Roles.Accountant,
                IsActive = true,
                CreatedAt = now
            });
        }

        await _uow.SaveChangesAsync();
    }

    

}

