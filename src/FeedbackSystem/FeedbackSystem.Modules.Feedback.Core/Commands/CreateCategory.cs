using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands

{
    public record CreateCategory(Guid Id, string Value) : ICommand;

}