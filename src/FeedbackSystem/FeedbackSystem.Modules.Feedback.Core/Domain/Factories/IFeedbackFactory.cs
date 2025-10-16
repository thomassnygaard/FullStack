using FeedbackSystem.Modules.Feedback.Core.Domain.Entities;
using FeedbackSystem.Modules.Feedback.Core.Domain.ValueObjects;

namespace FeedbackSystem.Modules.Feedback.Core.Domain.Factories;

public interface IFeedbackFactory
{
    FeedbackEntity Create(
        FeedbackId id,
        FeedbackUserId userId,
        FeedbackTitle title,
        FeedbackText text ,
        FeedbackType type,
        CategoryType category
    );
}