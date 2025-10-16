using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands
{

    public record DeleteFeedback(Guid Id) : ICommand;
}