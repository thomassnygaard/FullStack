using FeedbackSystem.Modules.Comment.Core.Domain.Events;
using FeedbackSystem.Modules.Comment.Core.Domain.ValueObjects;
using FeedbackSystem.Shared.Abstractions.Domain;

namespace FeedbackSystem.Modules.Comment.Core.Domain.Entities;

public class CommentEntity : AggregateRoot<CommentId>
{
    public CommentId Id { get; private set; }
    public CommentUserId UserId { get; private set; }
    
    public CommentReferenceId ReferenceId { get; private set; }
    private CommentText _text { get;  set; }
    
    public DateTime AtCreated { get;  set; }
    public DateTime AtEdited { get; set; }

    public CommentEntity(CommentId id, CommentUserId userId, CommentReferenceId referenceId,CommentText text)
    {
        Id = id;
        UserId = userId;
        ReferenceId = referenceId;
        _text = text;
        
        AtCreated = DateTime.UtcNow;
        AtEdited = DateTime.UtcNow;
    }
}