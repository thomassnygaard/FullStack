using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Image.Core.Exceptions;

public class InvalidImageReferenceIdException : CustomException
{
    public InvalidImageReferenceIdException() : base("Invalid image reference ID", "Ugyldig bilde referanse.")
    {
    }
}