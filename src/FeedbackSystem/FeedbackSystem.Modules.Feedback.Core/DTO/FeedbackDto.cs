using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

namespace FeedbackSystem.Modules.Feedback.Core.DTO;

public class FeedbackDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; }= null!;
    public string Text { get; set; }= null!;
    
    public bool Published { get; set; }
    public int TotalLikes { get; set; }
    public string Type { get; set; }= null!;
    public StatusDto Status { get; set; }= null!;
    public CategoryDto Category { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; }
    public DateTime EditedAt { get; set; }
    public DateTime PingedAt { get; set; }
}