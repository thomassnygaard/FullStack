using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Analytics.Core.Messages;

public record FeedbackCreatedAnalytics(Guid FeedbackId, string Type, DateTime AtCreated) : IMessage;