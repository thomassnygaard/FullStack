namespace FeedbackSystem.Shared.Abstractions.Blob;

public class AzureBlobOptions
{
    public string ConnectionString { get; set; } = null!;
    public string ContainerName { get; set; } = null!;
}