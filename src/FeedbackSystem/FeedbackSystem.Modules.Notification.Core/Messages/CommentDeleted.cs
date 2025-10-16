using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Notification.Core.Messages;

public record CommentDeleted(Guid Id) : IMessage;