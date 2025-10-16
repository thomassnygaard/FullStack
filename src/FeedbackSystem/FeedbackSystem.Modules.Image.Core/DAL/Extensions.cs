using FeedbackSystem.Modules.Image.Core.DAL.EF.Contexts;
using FeedbackSystem.Modules.Image.Core.DAL.Repositories;
using FeedbackSystem.Modules.Image.Core.Entities;
using FeedbackSystem.Modules.Image.Core.Services;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.Image.Core.DAL;
public static class Extensions
{
    public static IServiceCollection AddDatabase(this IServiceCollection services)
    {

        services.AddPostgres<ImageDbContext>();

        services.AddScoped<IImageReferenceRepository, ImageReferenceRepository>();
        
        return services;
    }

}