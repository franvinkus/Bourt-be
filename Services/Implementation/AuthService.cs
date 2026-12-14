using Bourt.Data;
using Bourt.DTOs.Request.User;
using Bourt.DTOs.Response.User;
using Bourt.Enums;
using Bourt.Models;
using Bourt.Repositories.Interface;
using Bourt.Services.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bourt.Services.Implementation
{
    public class AuthService: IAuthService
    {
        private readonly IAuthRepository _a;
        private readonly ICryptographyService _cr;
        private readonly IJwtService _js;

        public AuthService(IAuthRepository a, ICryptographyService cr, IJwtService js)
        {
            _a = a;
            _cr = cr;
            _js = js;
        }

        public async Task<UserRegisterResponseModel> Register(UserRegisterRequestModel request, CancellationToken cancellationToken)
        {
            var isUsernameExist = await _a.GetByUsernameOrEmail(request.Username, request.Email, cancellationToken);

            if (isUsernameExist != null)
            {
                if (isUsernameExist.Username.ToLower() == request.Username.ToLower())
                {
                    return new UserRegisterResponseModel { Message = "Username is Taken" };
                }
                else if (isUsernameExist.Email.ToLower() == request.Email.ToLower())
                {
                    return new UserRegisterResponseModel { Message = "Email is Taken" };
                }
            }
            else
            {
                var passwordHash = _cr.HashPassword(request.Password);

                var newUser = new User
                {
                    Id = Guid.NewGuid(),
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = passwordHash,
                    CreatedAt = DateTime.UtcNow,
                    Role = UserRole.Customer,
                };

                _a.AddUser(newUser);
                _a.SaveChanges(cancellationToken);
            }

            return new UserRegisterResponseModel
            {
                Message = "Success"
            };
        }

        public async Task<UserLoginResponseModel> Login(UserLoginRequestModel request, CancellationToken cancellationToken)
        {
            var checkEmail = await _a.GetUserByEmail(request.Email, cancellationToken);

            if (checkEmail == null || !_cr.VerifyPassword(request.Password, checkEmail.PasswordHash))
            {
                return new UserLoginResponseModel
                {
                    Message = "Email / Password is incorrect"
                };
            }
            else
            {
                var token = _js.CreateToken(checkEmail);
                return new UserLoginResponseModel
                {
                    Message = "Success",
                    Token = token
                };
            }
        }

        public async Task<UserChangeRoleResponseModel> ChangeRole(UserChangeRoleRequestModel request, CancellationToken cancellationToken)
        {
            var checkUser = await _a.GetByUserId(request.Userid, cancellationToken);
            if (checkUser == null)
            {
                return new UserChangeRoleResponseModel
                {
                    Message = "User not found"
                };
            }

            var oldRole = checkUser.Role;

            if (string.IsNullOrEmpty(request.RoleName) 
                || !Enum.TryParse<UserRole>(request.RoleName, true, out var parsedRole)
                || !Enum.IsDefined(typeof(UserRole), parsedRole))
            {
                
                return new UserChangeRoleResponseModel
                {
                    Message = "Invalid role name. input either (Admin, Owner, Customer)"
                };
            }
            if (oldRole == parsedRole)
            {
                return new UserChangeRoleResponseModel
                {
                    Message = $"User already has the {parsedRole} role"
                };
            }

            checkUser.Role = parsedRole;
            await _a.SaveChanges(cancellationToken);

            return new UserChangeRoleResponseModel
            {
                Message = $"Role has been change from {oldRole} to {parsedRole}"
            };
        }
    }
}
