using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Comment.Core.Messages;

public record CommentDeleted(Guid Id) : IMessage;