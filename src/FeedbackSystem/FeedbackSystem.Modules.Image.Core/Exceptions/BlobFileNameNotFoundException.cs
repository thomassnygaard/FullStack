using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Image.Core.Exceptions;

public class BlobFileNameNotFoundException : CustomException
{
    public BlobFileNameNotFoundException(string blobFileName) : base($"File with name: {blobFileName} not found.", "Fant ingen bilder.")
    {
    }
}