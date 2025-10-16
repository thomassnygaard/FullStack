using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Feedback.Core.Commands
{
    public record CreateFeedback(Guid Id, string Title, string Text, string Type, Guid? CategoryId) : ICommand;
    
    
}