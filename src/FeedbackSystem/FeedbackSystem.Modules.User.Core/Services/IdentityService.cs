
using FeedbackSystem.Modules.User.Core.Constants;
using FeedbackSystem.Modules.User.Core.DAL.EF;
using FeedbackSystem.Modules.User.Core.DTO;
using FeedbackSystem.Modules.User.Core.Exceptions;
using FeedbackSystem.Modules.User.Core.Mappings;
using FeedbackSystem.Modules.User.Core.Models;
using FeedbackSystem.Shared.Abstractions.CQRS.Queries;
using FeedbackSystem.Shared.Abstractions.Jwt;
using FeedbackSystem.Shared.Abstractions.Pagination;
using FeedbackSystem.Shared.Infrastructure.Pagination;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using JsonWebToken = FeedbackSystem.Shared.Abstractions.Jwt.JwtToken;

namespace FeedbackSystem.Modules.User.Core.Services
{

    public class IdentityService : IIdentityService
    {

        private readonly ITokenManager _tokenManager;
        private readonly UserManager<AppUser> _userManager;
        private readonly AppUserDbContext _context;
        private readonly ILogger<IdentityService> _logger;

        public IdentityService(UserManager<AppUser> userManager, ITokenManager tokenManager,
            ILogger<IdentityService> logger, AppUserDbContext context
        )
        {
            _userManager = userManager;
            _tokenManager = tokenManager;
            _logger = logger;
            _context = context;
        }

        /// <summary>
        /// Returns a view model (DTO) of user.
        /// </summary>
        /// <returns>FeedbackSystem.Modules.User.Core.DTO.AppUserDto</returns>   
        public async Task<AppUserDto> GetAsync(Guid id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());
            var dto = user.AsDto();
            return dto;
        }
        
        
        /// <summary>
        /// If user is authenticated a json token is returned.
        /// </summary>
        /// <returns>FeedbackSystem.Shared.Abstractions.Jwt.JsonWebToken</returns>   

        public async Task<JsonWebToken> AuthenticateAsync(AuthenticateDto dto)
        {
            var currentUser = await _userManager.FindByEmailAsync(dto.Email);
            if (currentUser is null)
            {
                throw new UserDoesNotExistException(dto.Email);
            }

            var isPasswordValid = await _userManager.CheckPasswordAsync(currentUser, dto.Password);

            if (!isPasswordValid)
            {
                throw new UserInvalidPasswordException(dto.Email);
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => Equals(u.Email, dto.Email));

            if (user is null)
            {
                throw new UserDoesNotExistException(dto.Email);
            }

            var accessToken = _tokenManager.CreateToken(user.Id.ToString(), user.Role, user.Email, user.FirstName, user.LastName);
            _logger.LogInformation("Authenticated user: {Email}", user.Email);
            return accessToken;

        }

        
        /// <summary>
        /// User registers based on RegisterDto parameters.
        /// Returnes a bool.
        /// </summary>
        public async Task<bool> RegisterAsync(RegisterDto dto)
        {
            var role = AppRoles.User;
            if (dto.Email == "admin@uia.no")
            {
                role = AppRoles.Admin;
            }

            var result = await _userManager.CreateAsync(
                new AppUser
                {
                    Email = dto.Email,
                    UserName = dto.Email.Split('@').FirstOrDefault(),
                    FirstName = dto.FirstName,
                    LastName = dto.LastName,
                    Description = dto.Description,
                    Role = role
                },
                dto.Password
            );

            if (result.Succeeded)
            {
                return true;
            }

            return false;
        }

        
        /// <summary>
        /// Used for searching for user for sorting purposes..
        /// </summary>
        public Task<Paged<AppUserDto>> SearchUsers(string? search, int page, int count)
        {
             var users = _context.Users.AsQueryable();

             if (!string.IsNullOrWhiteSpace(search))
             {
                 users = users.Where(u => (u.FirstName.ToLower()+" "+u.LastName.ToLower()).Contains(search.ToLower()));
             }

             return users.AsNoTracking()
                 .Select(u => u.AsDto())
                 .PaginateQueryAsync(page, count);
        }
    }
}