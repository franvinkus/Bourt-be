using Bourt.Models;

namespace Bourt.Services.Interface
{
    public interface IJwtService
    {
        public string CreateToken(User user);
    }
}
