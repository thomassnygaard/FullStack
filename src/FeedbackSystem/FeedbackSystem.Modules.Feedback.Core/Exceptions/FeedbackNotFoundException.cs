using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class FeedbackNotFoundException : FeedbackException
{
    public FeedbackNotFoundException(Guid Id) : base($"Feedback with ID: '{Id}' could not be found.", "Fant ikke tilbakemelding med gitt ID.")
    {
    }
}