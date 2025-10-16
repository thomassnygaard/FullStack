using System.Security.Claims;

namespace FeedbackSystem.Shared.Abstractions.User;

public interface IUserContext
{
    
    ClaimsIdentity? GetCurrentUser();
}