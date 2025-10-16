using System.Security.Claims;
using FeedbackSystem.Shared.Abstractions.User;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using Microsoft.AspNetCore.Http;

namespace FeedbackSystem.Shared.Infrastructure.User;

public class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _contextAccessor;

    public UserContext(IHttpContextAccessor contextAccessor)
    {
        _contextAccessor = contextAccessor;
    }

    /// <summary>
    /// Returns the current logged in user.
    /// </summary>
    /// <returns>ClaimsIdentity</returns>  
    public ClaimsIdentity? GetCurrentUser()
    {
        var user = _contextAccessor?.HttpContext?.User.Identities.First();

        if (user == null)
        {
            return null;
        }

        return user;
    }
}