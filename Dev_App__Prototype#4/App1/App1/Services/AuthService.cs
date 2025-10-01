using System.Threading.Tasks;
using App1.Models;

namespace App1.Services
{
    public sealed class AuthService
    {
        public Task<User?> LoginAsync(string username, string password, string department)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(department))
            {
                return Task.FromResult<User?>(null);
            }

            // Stub: accept any non-empty credentials
            var user = new User
            {
                Username = username.Trim(),
                Department = department.Trim()
            };

            return Task.FromResult<User?>(user);
        }
    }
}



