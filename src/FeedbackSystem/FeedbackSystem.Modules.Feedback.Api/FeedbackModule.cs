
using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.Feedback.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]
namespace FeedbackSystem.Modules.Feedback.Api
{
    internal static class FeedbackModule
    {
        public static IServiceCollection AddFeedbackModule(this IServiceCollection services)
        {
            services.AddCore();
            
            return services;
        }

        public static IApplicationBuilder UseFeedbackModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}