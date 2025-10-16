using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands
{

    public record CreateStar(Guid ReferenceId) : ICommand;


}