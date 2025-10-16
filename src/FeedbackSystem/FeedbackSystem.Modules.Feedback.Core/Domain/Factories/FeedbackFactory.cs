using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Factories;

internal class FeedbackFactory : IFeedbackFactory
{
    public FeedbackEntity Create(FeedbackId id, FeedbackUserId userId, FeedbackTitle title, FeedbackText text, FeedbackType type,CategoryType category)
        => new(id, userId, title, text, type,category);
}