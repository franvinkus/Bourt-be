namespace Bourt.Services.Interface
{
    public interface ICryptographyService
    {
        public string HashPassword(string password);
        public bool VerifyPassword(string input, string hashedPassword);
    }
}
