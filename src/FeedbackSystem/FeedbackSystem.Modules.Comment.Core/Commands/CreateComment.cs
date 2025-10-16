using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Comment.Core.Commands
{
    public record CreateComment(Guid ReferenceId, Guid ReferenceUserId, string Text) : ICommand;
        
}
