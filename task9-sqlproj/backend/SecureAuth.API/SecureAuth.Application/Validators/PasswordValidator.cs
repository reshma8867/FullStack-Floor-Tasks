using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SecureAuth.Application.Validators
{
    public static class PasswordValidator
    {
        public static bool IsValid(string password)
        {
            if (password.Length < 8)
                return false;

            if (!Regex.IsMatch(password, "[A-Z]"))
                return false;

            if (!Regex.IsMatch(password, "[0-9]"))
                return false;

            if (!Regex.IsMatch(password, "[!@#$%^&*(),.?\":{}|<>]"))
                return false;

            return true;
        }
    }
}
