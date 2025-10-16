using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Factories;

public interface ICommentFactory
{
    CommentEntity Create(
        CommentId id,
        CommentUserId userId,
        CommentReferenceId referenceId,
        CommentText text
    );
}