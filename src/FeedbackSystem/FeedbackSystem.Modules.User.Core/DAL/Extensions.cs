using FeedbackSystem.Modules.User.Core.DAL.EF;
using FeedbackSystem.Modules.User.Core.Models;
using FeedbackSystem.Shared.Infrastructure.Postgres;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace FeedbackSystem.Modules.User.Core.DAL
{

    internal static class Extensions
    {
        public static IServiceCollection AddDatabase(this IServiceCollection services)
        {

            services.AddPostgres<AppUserDbContext>();
            services.AddIdentityCore<AppUser>(options =>
                {
                    options.SignIn.RequireConfirmedAccount = false;
                    options.User.RequireUniqueEmail = true;
                    options.Password.RequireDigit = false;
                    options.Password.RequiredLength = 6;
                    options.Password.RequireNonAlphanumeric = false;
                    options.Password.RequireUppercase = false;
                    options.Password.RequireLowercase = false;
                })
                .AddEntityFrameworkStores<AppUserDbContext>();

            return services;
        }
    }
}