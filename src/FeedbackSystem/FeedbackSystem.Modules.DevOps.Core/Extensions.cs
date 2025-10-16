
using FeedbackSystem.Modules.DevOps.Core.Services;
using Microsoft.Extensions.DependencyInjection;


namespace FeedbackSystem.Modules.DevOps.Core
{

    public static class Extensions
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddSingleton<DevOpsService>();
            
            services.AddHostedService<MessagingBackgroundService>();
            
            return services;
        }

    }
}