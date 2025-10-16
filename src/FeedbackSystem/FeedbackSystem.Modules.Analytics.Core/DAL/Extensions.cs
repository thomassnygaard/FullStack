using FeedbackSystem.Modules.Analytics.Core.DAL.EF.Context;
using FeedbackSystem.Modules.Analytics.Core.DAL.Repositories;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Analytics.Core.DAL
{

    internal static class Extensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            services.AddPostgres<AnalyticsDbContext>();
            services.AddScoped<IAnalyticsRepository, AnalyticsRepository>();
            return services;
        }
    }
}