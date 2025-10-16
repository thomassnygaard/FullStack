using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.Rating.Core.Messages;

public record TotalLikesMessage(Guid ReferenceId, int TotalLikes) : IMessage;
