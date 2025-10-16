using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.Notification.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]

namespace FeedbackSystem.Modules.Notification.Api
{

    internal static class NotificationModule
    {
        public static IServiceCollection AddNotificationModule(this IServiceCollection services)
        {
            services.AddCore();

            return services;
        }

        public static IApplicationBuilder UseNotificationModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}
