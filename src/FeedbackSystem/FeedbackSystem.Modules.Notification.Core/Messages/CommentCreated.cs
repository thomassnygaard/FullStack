using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Notification.Core.Messages;

public record CommentCreated(Guid UserId, Guid ReferenceId, Guid ReferenceUserId, string Text) : IMessage;