using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace ConnectHub.Services
{
    public static class ValidationHelper
    {
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return false;
            if (username.Length < 3 || username.Length > 20) return false;
            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$");
        }

        public static bool IsStrongPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password)) return false;
            if (password.Length < 8) return false;
            return password.Any(char.IsDigit) &&
                   password.Any(char.IsLetter);
        }

        public static bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        public static string GetUsernameValidationMessage(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return "Username is required.";

            if (username.Length < 3 || username.Length > 20)
                return "Username must be between 3 and 20 characters.";

            if (!Regex.IsMatch(username, @"^[a-zA-Z0-9_]+$"))
                return "Username can only contain letters, numbers, and underscores.";

            return null; // No error
        }

        public static string GetPasswordValidationMessage(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password is required.";

            if (password.Length < 8)
                return "Password must be at least 8 characters long.";

            if (!password.Any(char.IsDigit))
                return "Password must contain at least one number.";

            if (!password.Any(char.IsLetter))
                return "Password must contain at least one letter.";

            return null; // No error
        }
    }
}
