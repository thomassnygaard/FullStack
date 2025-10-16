using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

public class UnAuthorizedUserException : DomainException
{
    public UnAuthorizedUserException() : base("User id does not have permission","Bruker ID har ikke tilgang.")
    {
    }
}