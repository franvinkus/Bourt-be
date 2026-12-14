using System.Runtime.CompilerServices;
using Bourt.DTOs.Request.User;
using Bourt.DTOs.Response;
using Bourt.Enums;
using Bourt.Services.Implementation;
using Bourt.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bourt.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _services;
        
        public UserController(IUserService services)
        {
            _services = services;
        }

        [HttpGet("user-get")]
        [Authorize(Roles = nameof(UserRole.Admin))]
        public async Task<IActionResult> Get([FromQuery] UserGetRequestModel model, CancellationToken cancellationToken)
        {
            var result = await _services.Get(model, cancellationToken);

            if (result != null)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }
    }
}
