using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.CQRS.Commands;

internal sealed class CommandDispatcher : ICommandDispatcher
{
    private readonly IServiceProvider _serviceProvider;
    
    // Used for automatic running of commands
    public CommandDispatcher(IServiceProvider serviceProvider)
        => _serviceProvider = serviceProvider;

    
    public async Task DispatchAsync<TCommand>(TCommand command) where TCommand : class, ICommand
    {
        // Used for one command handler.
        using var scope = _serviceProvider.CreateScope();
        var handler = scope.ServiceProvider.GetRequiredService<ICommandHandler<TCommand>>();

        await handler.HandleAsync(command);
    }
}