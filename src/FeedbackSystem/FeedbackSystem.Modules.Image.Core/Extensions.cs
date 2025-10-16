using FeedbackSystem.Modules.Image.Core.DAL;
using FeedbackSystem.Modules.Image.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Image.Core;

public static class Extensions
{
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
        services.AddDatabase();
        
        services.AddTransient<IAzureBlobStorageService, AzureBlobStorageService>();

        services.AddHostedService<MessagingBackgroundService>();

        return services;
    }

}