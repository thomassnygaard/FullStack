using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands
{

    public record UpdateTotalLikes(Guid ReferenceId, int TotalLikes) : ICommand;
}