using FeedbackSystem.Modules.Analytics.Core.DAL;
using FeedbackSystem.Modules.Analytics.Core.DAL.EF;
using FeedbackSystem.Modules.Analytics.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Analytics.Core
{

    public static class Extensions
    {
        public static IServiceCollection AddCore(this IServiceCollection services)
        {

            services.AddDatabase();

            services.AddScoped<IAnalyticsService, AnalyticsService>();
            
            services.AddHostedService<MessagingBackgroundService>();

            return services;
        }

    }
}