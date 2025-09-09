using Microsoft.AspNetCore.Identity;

namespace Minggu4.Services
{
    public class PasswordService
    {
        private readonly PasswordHasher<string> _passwordHasher = new();

        public string HashPassword(string username, string plainPassword)
        {
            return _passwordHasher.HashPassword(username, plainPassword);
        }
    }
}
