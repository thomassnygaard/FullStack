namespace FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;

public class RatingItem
{
    public DateTime AtCreated { get; set; }
    public DateTime AtEdited { get; set; } 
    public Guid UserId { get; set; } 
    public bool Value { get; set; }

    public RatingItem(Guid userId)
    {
        UserId = userId;
        Value = true;
        AtCreated = DateTime.UtcNow;
    }
    
   

}

