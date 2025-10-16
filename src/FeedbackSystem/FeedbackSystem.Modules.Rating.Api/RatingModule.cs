using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.Rating.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]

namespace FeedbackSystem.Modules.Rating.Api
{

    internal static class RatingModule
    {
        public static IServiceCollection AddRatingModule(this IServiceCollection services)
        {
            services.AddCore();

            return services;
        }

        public static IApplicationBuilder UseRatingModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}