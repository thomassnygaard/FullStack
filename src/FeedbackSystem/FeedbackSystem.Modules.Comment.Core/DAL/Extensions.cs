using FeedbackSystem.Modules.Comment.Core.DAL.EF;
using FeedbackSystem.Modules.Comment.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Comment.Core.DAL.Repositories;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Comment.Core.DAL;

internal static class Extensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
        {
            services.AddPostgres<CommentWriteDbContext>();
            services.AddPostgres<CommentReadDbContext>();
            services.AddScoped<ICommentRepository, CommentRepository>();
            return services;
        }

}