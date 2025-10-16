using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

public class InvalidStatusTypeException : DomainException
{
    public InvalidStatusTypeException() : base("Given status does not match any feedback statuses","Gitt status sammensvarer ikke med tilbakemeldings statuser.")
    {
    }
}