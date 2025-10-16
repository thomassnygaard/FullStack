namespace FeedbackSystem.Modules.Feedback.Core.DTO;

public class StatusDto
{
    public Guid UserId { get; set; }
    public string Value { get; set; } = null!;
}