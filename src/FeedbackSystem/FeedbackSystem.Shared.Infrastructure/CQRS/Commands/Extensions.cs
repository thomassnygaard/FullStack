using System.Reflection;
using FeedbackSystem.Shared.Abstractions.CQRS.Commands;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.CQRS.Commands;

public static class Extensions
{
    public static IServiceCollection AddCommands(this IServiceCollection services)
    {
        var assembly = Assembly.GetCallingAssembly();
        
        // Adds the dispatcher to project
        services.AddSingleton<ICommandDispatcher, CommandDispatcher>();
        
        // Automatic registration of all command handlers within application. (System.Reflection)
        services.Scan(s => s.FromAssemblies(assembly)
            .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<>)))
            .AsImplementedInterfaces()
            .WithScopedLifetime());
        
        return services;
    }
}