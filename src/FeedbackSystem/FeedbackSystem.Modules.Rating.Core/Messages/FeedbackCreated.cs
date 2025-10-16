using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Rating.Core.Messages;

public record FeedbackCreated(Guid FeedbackId, Guid UserId) : IMessage;