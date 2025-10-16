namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;

public class StarItemReadModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public double Value { get; set; }
    public DateTime AtCreated { get; set; }
    public DateTime AtEdited { get; set; }
    
    public StarReadModel StarEntity { get; set; }= null!;
}