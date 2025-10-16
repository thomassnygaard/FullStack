namespace FeedbackSystem.Modules.Analytics.Core.Entities;

public class AnalyticsEntity
{
    public Guid Id { get; set; }
    public string Type { get; set; } = null!;
    public DateTime AtCreated { get; set; }

    public bool Completed { get; set; } = false;
    public DateTime AtCompleted { get; set; }
}