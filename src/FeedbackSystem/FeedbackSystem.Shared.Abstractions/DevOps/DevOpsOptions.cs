namespace FeedbackSystem.Shared.Abstractions.DevOps;

public class DevOpsOptions
{
    public string Url { get; set; } = null!;
    public string ProjectName { get; set; }= null!;
    public string AccessToken { get; set; }= null!;
    public string ApiVersion { get; set; } = null!;
}