namespace FeedbackSystem.Modules.Image.Core.DTO;

public class BlobResponseDto
{
    public string? Status { get; set; }
    public BlobDto Blob { get; set; }

    public BlobResponseDto()
    {
        Blob = new BlobDto();
    }
}