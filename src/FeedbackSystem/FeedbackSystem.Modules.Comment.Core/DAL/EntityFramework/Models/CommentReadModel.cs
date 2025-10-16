namespace FeedbackSystem.Modules.Comment.Core.DAL.EF.Models;

public class CommentReadModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid ReferenceId { get; set; }
    public string Text { get; set; } = null!;
    public DateTime AtCreated { get; set; }
    public DateTime AtEdited { get; set; }
    public int Version { get; set; }
}