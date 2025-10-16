using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Notification.Core.Messages;

public record FeedbackDeleted(Guid FeedbackId) : IMessage;