using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Feedback.Core.Messages;


public record FeedbackCompletedAnalytics(Guid FeedbackId, DateTime AtCompleted) : IMessage;