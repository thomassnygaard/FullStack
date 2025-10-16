using FeedbackSystem.Modules.Notification.Core.DAL;
using FeedbackSystem.Modules.Notification.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Notification.Core
{

    public static class Extensions
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {
            services.AddDatabase();

            services.AddScoped <INotificationService, NotificationService> ();

            services.AddHostedService <MessagingBackgroundService>();
            return services;
        }

    }
}