namespace FeedbackSystem.Modules.Feedback.Core.DAL.EF.Models;

public class FeedbackUpdateReadModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; }
    public string Text { get; set; }
    public DateTime AtCreated { get; set; }
    public FeedbackReadModel FeedbackEntity { get; set; }
}