using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;


namespace Application.Services;

public static class PasswordHasher
{
    public static string Sha256(string raw)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
        return Convert.ToHexString(bytes);
    }
}

