using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Comment.Core.Commands;

public record DeleteManyComments(Guid ReferenceId) : ICommand;