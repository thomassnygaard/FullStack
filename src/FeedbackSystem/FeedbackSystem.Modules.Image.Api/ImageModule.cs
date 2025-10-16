using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.Image.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]

namespace FeedbackSystem.Modules.Image.Api
{
    internal static class ImageModule
    {
        public static IServiceCollection AddImageModule(this IServiceCollection services)
        {
            services.AddCore();
            
            return services;
        }

        public static IApplicationBuilder UseImageModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}