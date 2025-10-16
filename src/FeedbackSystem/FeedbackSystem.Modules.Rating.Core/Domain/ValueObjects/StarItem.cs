using FeedbackSystem.Modules.Rating.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Rating.Core.Domain.ValueObjects;

public class StarItem
{
    public DateTime AtCreated { get; set; }
    public DateTime AtEdited { get; set; } 
    public Guid UserId { get; set; } 
    public double Value { get; set; }

    public StarItem(Guid userId, double value)
    {
        if (value is >= 0 and <= 5)
        {
            UserId = userId;
            Value = value;   
            AtCreated = DateTime.UtcNow;
        }
        else
        {
            throw new InvalidStarValueException();
        } 
    }
}