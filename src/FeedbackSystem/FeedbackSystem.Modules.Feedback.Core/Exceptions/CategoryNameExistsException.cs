using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Exceptions;

public class CategoryNameExistsException : FeedbackException
{
    public CategoryNameExistsException() : base("Category name exists.", "Kategori navn eksisterer allerede.")
    {
    }
}