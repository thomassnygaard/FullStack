using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

public class InvalidFeedbackTypeException : DomainException
{
    public InvalidFeedbackTypeException() : base("Given type does not match any feedback types","Gitt type sammensvarer ikke med tilbakemeldings typer.")
    {
    }
}