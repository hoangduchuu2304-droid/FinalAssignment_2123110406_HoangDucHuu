using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Services;

public static class Validators
{
    public static readonly Regex CCCD = new(@"^\d{12}$", RegexOptions.Compiled);
    public static readonly Regex Phone = new(@"^(0|\+84)\d{9}$", RegexOptions.Compiled);
    public static readonly Regex PasswordStrong = new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$", RegexOptions.Compiled);

    public static void Require(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
