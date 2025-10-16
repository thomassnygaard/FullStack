namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;

public class RatingReadModel
{
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    public ICollection<RatingItemReadModel> RatingItems { get; set; }
    public int Version { get; set; }
}