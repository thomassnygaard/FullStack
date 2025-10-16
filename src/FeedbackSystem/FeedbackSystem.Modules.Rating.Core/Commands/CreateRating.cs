using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands
{

    public record CreateRating(Guid ReferenceId) : ICommand;
}