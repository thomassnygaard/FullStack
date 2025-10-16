

using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands
{
    public record CreateFeedbackUpdate( Guid ReferenceId, string Title, string Text) : ICommand;

}