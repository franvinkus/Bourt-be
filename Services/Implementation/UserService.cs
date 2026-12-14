using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using Bourt.Data;
using Bourt.DTOs.Request.User;
using Bourt.DTOs.Response.User;
using Bourt.Enums;
using Bourt.Models;
using Bourt.Services.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Bourt.Services.Interface
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _db;
        public UserService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<UserGetPageModel> Get(UserGetRequestModel request, CancellationToken cancellationToken)
        {
            var query = _db.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(request.StringInput))
            {
                var requestInput = request.StringInput.ToLower();
                query = query.Where(x => x.Username.ToLower().Contains(requestInput));
            }

            if (!string.IsNullOrEmpty(request.OrderState))
            {
                if (request.OrderState == "ASC")
                {
                    query = query.OrderBy(x => x.CreatedAt);
                }
                else if (request.OrderState == "DESC")
                {
                    query = query.OrderByDescending(x => x.CreatedAt);
                }
            }

            var totalData = await query.CountAsync(cancellationToken);

            var users = await query
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(x => new UserGetResponseModel
                {
                    UserId = x.Id,
                    UserName = x.Username,
                    Email = x.Email,
                    Role = x.Role.ToString(),
                })
                .ToListAsync(cancellationToken);

            return new UserGetPageModel
            {
                TotalData = totalData,
                TotalPages = (int)Math.Ceiling(totalData / (double)request.PageSize),
                CurrentPage = request.PageNumber,
                Data = users
            };
        }
    }
}
