namespace FeedbackSystem.Modules.Rating.Core.DAL.EF.Models;

public class StarReadModel
{
    
    public Guid Id { get; set; }
    public Guid ReferenceId { get; set; }
    public ICollection<StarItemReadModel> StarItems { get; set; } = null!;
    public int Version { get; set; }
}