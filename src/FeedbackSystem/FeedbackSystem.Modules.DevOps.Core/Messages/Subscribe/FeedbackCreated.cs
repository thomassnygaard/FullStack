using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.DevOps.Core.Messages.Subscribe;

public record FeedbackCreated(Guid FeedbackId, Guid UserId) : IMessage;