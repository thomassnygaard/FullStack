using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Feedback.Core.Queries;

public class TryPublishFeedback : IQuery<bool>
{
    public Guid id { get; set; }
}