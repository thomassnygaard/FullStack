using FeedbackSystem.Shared.Abstractions.CQRS.Queries;

namespace FeedbackSystem.Modules.Feedback.Core.Queries;

public class GetFeedbackTitle : IQuery<string>
{
    public Guid id { get; set; }
}