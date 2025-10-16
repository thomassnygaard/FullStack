using FeedbackSystem.Modules.Comment.Core.Domain.Entities;
using FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Factories;

public class CommentFactory : ICommentFactory
{
    public CommentEntity Create(CommentId id, CommentUserId userId, CommentReferenceId referenceId, CommentText title)
        => new(id, userId,referenceId, title);
}