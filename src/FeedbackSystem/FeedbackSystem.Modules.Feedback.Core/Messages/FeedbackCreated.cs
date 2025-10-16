using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Feedback.Core.Messages;

public record FeedbackCreated(Guid FeedbackId, Guid UserId) : IMessage;