using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Feedback.Core.Messages;

public record FeedbackDeleted(Guid FeedbackId) : IMessage;