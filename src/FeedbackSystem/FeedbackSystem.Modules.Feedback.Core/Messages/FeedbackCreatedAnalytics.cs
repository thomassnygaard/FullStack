using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Feedback.Core.Messages;

public record FeedbackCreatedAnalytics(Guid FeedbackId, string Type, DateTime AtCreated) : IMessage;