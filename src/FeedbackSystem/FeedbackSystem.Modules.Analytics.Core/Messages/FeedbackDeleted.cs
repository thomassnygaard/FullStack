using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Analytics.Core.Messages;

public record FeedbackDeleted(Guid FeedbackId) : IMessage;