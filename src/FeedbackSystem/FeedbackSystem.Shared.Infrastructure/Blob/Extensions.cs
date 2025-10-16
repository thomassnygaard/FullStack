using FeedbackSystem.Shared.Abstractions.Blob;
using FeedbackSystem.Shared.Abstractions.DevOps;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Shared.Infrastructure.Blob;

public static class Extensions
{
    /// <summary>
    /// Adds blob options.
    /// </summary>
    public static IServiceCollection AddAzureBlobOptions(this IServiceCollection services)
    {
        var options = services.GetOptions<AzureBlobOptions>("azureblob");
        services.AddSingleton(options);

        return services;
    }
}