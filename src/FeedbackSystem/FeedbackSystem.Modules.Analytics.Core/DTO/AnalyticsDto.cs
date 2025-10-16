namespace FeedbackSystem.Modules.Analytics.Core.DTO;

public class AnalyticsDto
{
    public Guid Id { get; set; }
    public string Type { get; set; } = null!;
    public DateTime AtCreated { get; set; }
    public DateTime AtCompleted { get; set; }
}