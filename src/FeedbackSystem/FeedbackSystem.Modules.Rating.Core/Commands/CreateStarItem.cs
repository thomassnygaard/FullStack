using FeedbackSystem.Shared.Abstractions.CQRS.Commands;

namespace FeedbackSystem.Modules.Rating.Core.Commands
{

public record CreateStarItem(Guid ReferenceId, double Value) : ICommand;

}