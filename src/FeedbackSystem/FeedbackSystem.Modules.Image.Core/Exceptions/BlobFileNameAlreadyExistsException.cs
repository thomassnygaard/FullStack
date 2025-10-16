using FeedbackSystem.Shared.Abstractions.Exceptions;

namespace FeedbackSystem.Modules.Image.Core.Exceptions;

public class BlobFileNameAlreadyExistsException : CustomException
{
    public BlobFileNameAlreadyExistsException(string blobFileId) : base($"File with name {blobFileId} already exists. Please use another name to store your file.", "Fil med gitt navn eksisterer allerede.")
    {
    }
}