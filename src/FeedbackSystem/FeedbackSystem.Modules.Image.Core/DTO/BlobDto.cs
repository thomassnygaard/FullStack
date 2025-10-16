namespace FeedbackSystem.Modules.Image.Core.DTO;

public class BlobDto
{
    public string? Uri { get; set; }
    public string Name { get; set; } = null!;
    public string? ContentType { get; set; }
    public byte[]? Content { get; set; }
}