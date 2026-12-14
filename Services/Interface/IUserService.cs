using Bourt.DTOs.Request.User;
using Bourt.DTOs.Response.User;

namespace Bourt.Services.Implementation
{
    public interface IUserService
    {
        Task<UserGetPageModel> Get(UserGetRequestModel request, CancellationToken cancellationToken);
    }
}
