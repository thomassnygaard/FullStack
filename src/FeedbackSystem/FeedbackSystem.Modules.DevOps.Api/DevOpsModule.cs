using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.DevOps.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]
namespace FeedbackSystem.Modules.DevOps.Api
{
    internal static class DevOpsModule
    {
        public static IServiceCollection AddDevOpsModule(this IServiceCollection services)
        {
            services.AddCore();

            return services;
        }

        public static IApplicationBuilder UseDevOpsModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}