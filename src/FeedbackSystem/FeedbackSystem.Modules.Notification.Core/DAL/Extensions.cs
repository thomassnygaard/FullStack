using FeedbackSystem.Modules.Notification.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Notification.Core.DAL.Repositories;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Notification.Core.DAL;

public static class Extensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {
        services.AddPostgres<NotificationDbContext>();

        services.AddScoped<INotificationRepository, NotificationRepository>();
        
        return services;
    }
}