using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Feedback.Core.Messages;

    public record FeedbackStatusUpdated(Guid FeedbackId, Guid UserId, Guid FeedbackUserId, string Status) : IMessage;