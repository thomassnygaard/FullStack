using Azure;
using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Image.Core.Exceptions;

public class BlobUnexpectedErrorException : CustomException
{
    public BlobUnexpectedErrorException(RequestFailedException ex) : base($"Unexpected error: {ex.StackTrace}. Check log with StackTrace ID.", "Ukjent feil oppsto.")
    {
    }
}