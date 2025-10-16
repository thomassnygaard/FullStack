using FeedbackSystem.Shared.Abstractions.DevOps;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.DevOps;

public static class Extensions
{
    public static IServiceCollection AddDevOpsOptions(this IServiceCollection services)
    {
        var options = services.GetOptions<DevOpsOptions>("azuredevops");
        services.AddSingleton(options);

        return services;
    }
}