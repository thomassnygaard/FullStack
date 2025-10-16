using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.Analytics.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]
namespace FeedbackSystem.Modules.Analytics.Api
{
    internal static class AnalyticsModule
    {
        public static IServiceCollection AddAnalyticsModule(this IServiceCollection services)
        {
            services.AddCore();

            return services;
        }

        public static IApplicationBuilder UseAnalyticsModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}