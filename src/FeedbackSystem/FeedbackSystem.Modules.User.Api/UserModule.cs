using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.User.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]
namespace FeedbackSystem.Modules.User.Api
{

    internal static class UserModule
    {
        public static IServiceCollection AddUserModule(this IServiceCollection services)
        {
            services.AddCore();
            
            return services;
        }

        public static IApplicationBuilder UseUserModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}