using Bourt.Data;
using Bourt.Models;
using Bourt.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace Bourt.Repositories.Implementation
{
    public class AuthRepository: IAuthRepository
    {
        private readonly AppDbContext _db;
        public AuthRepository(AppDbContext db)
        {
            _db = db;
        }

        public async Task<User?> GetByUsernameOrEmail(string username, string email, CancellationToken cancellationToken)
        {
            var normalizedUsername = username.Trim().ToLower();
            var normalizedEmail = email.Trim().ToLower();

            return await _db.Users
                .FirstOrDefaultAsync(x => x.Username.ToLower() == normalizedUsername|| x.Email.ToLower() == normalizedEmail, cancellationToken);
        }

        public async Task<User?> GetUserByEmail(string email, CancellationToken cancellationToken)
        {
            return await _db.Users
                .FirstOrDefaultAsync(x => x.Email == email, cancellationToken);
        }

        public async Task<User?> GetByUserId(Guid id, CancellationToken cancellationToken)
        {
            return await _db.Users
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task SaveChanges(CancellationToken cancellationToken)
        {
            await _db.SaveChangesAsync(cancellationToken);
        }

        public void AddUser(User user)
        {
            _db.Users.Add(user);
        }
    }
}
