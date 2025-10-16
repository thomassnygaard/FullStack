using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands
{

    public record UpdateFeedbackStatus(Guid Id,  string Status) : ICommand;

}
