using Microsoft.AspNetCore.Http;

namespace FeedbackSystem.Modules.Image.Core.DTO;

public class BlobUploadDto
{
    public Guid ReferenceId { get; set; }
    public IFormFile File { get; set; } = null!;
}