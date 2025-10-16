using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Comment.Core.Commands;

public record DeleteComment(Guid Id) : ICommand;