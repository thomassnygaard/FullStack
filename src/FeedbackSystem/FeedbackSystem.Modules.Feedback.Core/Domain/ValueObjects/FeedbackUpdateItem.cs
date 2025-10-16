using System.Runtime.InteropServices.JavaScript;
using FeedbackSystem.Modules.Feedback.Core.Domain.Exceptions;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

public record FeedbackUpdateItem
{
    public string Title { get; }
    public string Text { get; }
    
    public Guid UserId { get; }
    
    public DateTime AtCreated { get; }

    public FeedbackUpdateItem(Guid userId, string title, string text)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new EmptyFeedbackUpdateItemTitleException();
        }

        if (userId == Guid.Empty)
        {
            throw new EmptyUserIdException();
        }


        UserId = userId;
        Title = title;
        Text = text;
        AtCreated = DateTime.UtcNow;
    }
    
    
}