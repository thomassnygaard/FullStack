using FeedbackSystem.Shared.Abstractions.MessageBroker;

namespace FeedbackSystem.Modules.DevOps.Core.Messages.Subscribe;

public record FeedbackPublished(Guid Id, string Title, string Text, string Category, string Type, string Status ) : IMessage;