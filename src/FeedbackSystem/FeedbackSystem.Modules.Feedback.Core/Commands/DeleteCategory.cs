using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands
{
    public record DeleteCategory(Guid Id) : ICommand;

}