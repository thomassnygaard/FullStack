using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.DevOps.Core.Messages.Subscribe;

    public record FeedbackStatusUpdated(Guid FeedbackId, Guid UserId, Guid FeedbackUserId, string Status) : IMessage;