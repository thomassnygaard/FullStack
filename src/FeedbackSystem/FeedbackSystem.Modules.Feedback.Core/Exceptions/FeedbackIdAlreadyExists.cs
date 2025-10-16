using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class FeedbackIdAlreadyExists : FeedbackException
{
    public FeedbackIdAlreadyExists(Guid id) : base($"Feedback with ID: '{id}' already exists.", "Tilbakemeldingen eksister allerede.")
    {
    }
}