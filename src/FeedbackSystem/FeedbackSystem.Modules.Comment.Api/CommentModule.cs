using System.Runtime.CompilerServices;
using FeedbackSystem.Modules.Comment.Core;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

[assembly:InternalsVisibleTo("FeedbackSystem.Api")]
namespace FeedbackSystem.Modules.Comment.Api
{
    internal static class CommentModule
    {
        public static IServiceCollection AddCommentModule(this IServiceCollection services)
        {
            services.AddCore();

            return services;
        }

        public static IApplicationBuilder UseCommentModule(this IApplicationBuilder app)
        {
            return app;
        }
    }
}