using Bourt.Models;

namespace Bourt.Repositories.Interface
{
    public interface IAuthRepository
    {
        public Task<User?> GetByUsernameOrEmail(string username, string email, CancellationToken cancellationToken);
        public Task<User?> GetUserByEmail(string email, CancellationToken cancellationToken);
        public Task<User?> GetByUserId(Guid id, CancellationToken cancellationToken);
        public Task SaveChanges(CancellationToken cancellationToken);
        public void AddUser(User user);
    }
}
