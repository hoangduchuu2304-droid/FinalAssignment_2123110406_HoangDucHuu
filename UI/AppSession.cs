using System;
using System.Linq;

namespace UI;

public static class AppSession
{
    public static int UserId { get; set; }
    public static string Username { get; set; } = "";
    public static string Role { get; set; } = "";

    /// <summary>
    /// Kiểm tra user có thuộc 1 trong các role cho phép không
    /// </summary>
    public static bool HasRole(params string[] roles)
        => roles.Any(r => string.Equals(r, Role, StringComparison.OrdinalIgnoreCase));

    public static void Clear()
    {
        UserId = 0;
        Username = "";
        Role = "";
    }
}
