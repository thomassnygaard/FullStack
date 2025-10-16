using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Feedback.Core.Messages;

public record TotalLikesMessage(Guid ReferenceId, int TotalLikes) : IMessage;
