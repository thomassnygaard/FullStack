namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;

public class RatingItemReadModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public bool Value { get; set; }
    public DateTime AtCreated { get; set; }
    public DateTime AtEdited { get; set; }
    
    public RatingReadModel RatingEntity { get; set; }= null!;
}