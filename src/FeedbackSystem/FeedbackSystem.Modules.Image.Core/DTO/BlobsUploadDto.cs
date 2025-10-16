using Microsoft.AspNetCore.Http;

namespace FeedbackSystem.Modules.Image.Core.DTO;

public class BlobsUploadDto
{
        public Guid ReferenceId { get; set; }
        public IEnumerable<IFormFile> Files { get; set; }= new List<IFormFile>();
}