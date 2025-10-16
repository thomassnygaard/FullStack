using FeedbackSystem.Modules.User.Core.Constants;
using FeedbackSystem.Modules.User.Core.DTO;
using FeedbackSystem.Modules.User.Core.Services;
using FeedbackSystem.Shared.Abstractions.Jwt;
using FeedbackSystem.Shared.Abstractions.Pagination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FeedbackSystem.Modules.User.Api.Controllers
{

    [Route(BasePath)]
    internal class UserController : BaseController
    {
        private readonly IIdentityService _identityService;

        public UserController(IIdentityService identityService)
        {
            _identityService = identityService;
        }

        [Authorize]
        [HttpGet("get")]
        public async Task<IActionResult> GetAsync([FromQuery]Guid id)
        {
            var result = await _identityService.GetAsync(id);
            return Ok(result);
        }

        [HttpPost("register/")]
        public async Task<ActionResult> RegisterAsync([FromBody]RegisterDto dto)
        {
            dto.Id = Guid.NewGuid();
            dto.Role = AppRoles.User;
            var result = await _identityService.RegisterAsync(dto);
            Console.WriteLine(dto.FirstName);
            return Ok(result);
        }

        [HttpGet("users/")]
        public async Task<ActionResult<Paged<AppUserDto>>> UsersAsync([FromQuery] string? search, int page, int count)
        {
            var result = await _identityService.SearchUsers(search, page, count);
            return Ok(result);
        }

        [HttpPost("authenticate/")]
        public async Task<ActionResult<JwtToken>> AuthenticateAsync([FromBody]AuthenticateDto dto)
        {
            return Ok(await _identityService.AuthenticateAsync(dto));
        }
    }
}