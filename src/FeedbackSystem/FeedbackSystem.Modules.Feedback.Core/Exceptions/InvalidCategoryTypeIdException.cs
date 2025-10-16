using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class InvalidCategoryTypeIdException : FeedbackException
{
    public InvalidCategoryTypeIdException(Guid id) : base($"Invalid category type ID: {id}", "Kunne ikke finne kategori.")
    {
    }
}