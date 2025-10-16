using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Analytics.Core.Messages;


public record FeedbackCompletedAnalytics(Guid FeedbackId, DateTime AtCompleted) : IMessage;