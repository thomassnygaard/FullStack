using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

internal class EmptyRoleNameException : DomainException
{
    public EmptyRoleNameException() : base("Role name cannot be empty.","Rolle kan ikke være tom.")
    {
    }
}