using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

internal class NullOrEmptyUpdateItemsException : FeedbackException
{
    public NullOrEmptyUpdateItemsException() : base("Feedback update items is null or empty", "Tilbakemeldingen inneholder ikke hendelser.")
    {
    }
}