using FeedbackSystem.Modules.User.Core.DTO;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Jwt;
using FeedbackSystem.Shared.Abstractions.Pagination;

namespace FeedbackSystem.Modules.User.Core.Services
{

    public interface IIdentityService
    {
        Task<AppUserDto> GetAsync(Guid id);

        Task<JwtToken> AuthenticateAsync(AuthenticateDto dto);

        Task<bool> RegisterAsync(RegisterDto dto);

        Task<Paged<AppUserDto>> SearchUsers(string search, int page, int count);
    }
}