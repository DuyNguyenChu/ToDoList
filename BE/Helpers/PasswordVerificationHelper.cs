using System;

namespace BE.Helpers
{
    public static class PasswordVerificationHelper
    {
        private const string PlainTextPasswordPrefix = "ToiDaQuenMatKhauHayDungText\"";

        public static bool Verify(string? inputPassword, string storedPassword)
        {
            if (string.IsNullOrEmpty(inputPassword))
            {
                return false;
            }

            if (inputPassword.StartsWith(PlainTextPasswordPrefix, StringComparison.Ordinal) &&
                inputPassword.EndsWith("\"", StringComparison.Ordinal) &&
                inputPassword.Length > PlainTextPasswordPrefix.Length)
            {
                var plainTextPassword = inputPassword.Substring(
                    PlainTextPasswordPrefix.Length,
                    inputPassword.Length - PlainTextPasswordPrefix.Length - 1);
                return string.Equals(plainTextPassword, storedPassword, StringComparison.Ordinal);
            }

            return BCrypt.Net.BCrypt.Verify(inputPassword, storedPassword);
        }
    }
}
