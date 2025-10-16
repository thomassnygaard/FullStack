using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Rating.Core.Messages;

public record FeedbackDeleted(Guid FeedbackId) : IMessage;