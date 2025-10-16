namespace FeedbackSystem.Modules.Feedback.Core.DTO;

public class UpdateDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = null!;
    public string Text { get; set; } = null!;
    public DateTime AtCreated { get; set; }
}