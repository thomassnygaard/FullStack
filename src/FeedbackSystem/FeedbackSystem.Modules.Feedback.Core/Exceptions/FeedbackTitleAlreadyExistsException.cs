using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class FeedbackTitleAlreadyExistsException : FeedbackException
{
    public FeedbackTitleAlreadyExistsException(string title) : base($"Feedback title: '{title}' already exists.", "Tilbakemelding tittel eksisterer allerede.")
    {
    }
}