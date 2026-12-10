using Bourt.Services.Interface;

namespace Bourt.Services.Implementation
{
    public class CryptographyService : ICryptographyService
    {
        public string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public bool VerifyPassword(string input, string hashedPassword)
        {
            return BCrypt.Net.BCrypt.Verify(input, hashedPassword);
        }
    }
}
