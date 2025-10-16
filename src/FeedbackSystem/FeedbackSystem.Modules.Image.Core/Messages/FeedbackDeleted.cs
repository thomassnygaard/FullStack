using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Image.Core.Messages;

public record FeedbackDeleted(Guid FeedbackId) : IMessage;