using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

public class FeedbackPingTooSoonException : DomainException
{
    public FeedbackPingTooSoonException() : base("Feedback is not within pingable date.","Tilbakemeldingen er ikke innenfor ping-bar tid.")
    {
    }
}