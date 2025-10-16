namespace FeedbackSystem.Shared.Abstractions.CQRS.Commands;

// Used to group all command handlers for a module using CQRS.
public interface ICommandDispatcher
{
    Task DispatchAsync<TCommand>(TCommand command) where TCommand : class, ICommand;
}