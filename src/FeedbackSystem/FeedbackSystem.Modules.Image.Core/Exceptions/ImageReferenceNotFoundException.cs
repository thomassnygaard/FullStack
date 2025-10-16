using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Image.Core.Exceptions;

public class ImageReferenceNotFoundException : CustomException
{
    public ImageReferenceNotFoundException(Guid id) : base($"Image reference with ID: {id} not found.", "Kunne ikke finne bildet.")
    {
    }
}