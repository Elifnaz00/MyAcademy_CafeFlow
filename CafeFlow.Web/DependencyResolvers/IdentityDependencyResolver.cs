using CafeFlow.DataAccess.Context;
using CafeFlow.Entities.Concrete;
using Microsoft.AspNetCore.Identity;

namespace CafeFlow.Web.DependencyResolvers
{
    public static class IdentityDependencyResolver
    {
        public static IServiceCollection AddIdentityServices(
            this IServiceCollection services)
        {
            services.AddIdentity<AppUser, AppRole>(options =>
            {
                // Password Settings
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;

                // User Settings
                options.User.RequireUniqueEmail = true;

                // Lockout Settings
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(5);

                options.Lockout.AllowedForNewUsers = true;

                // SignIn Settings
                options.SignIn.RequireConfirmedEmail = false;
            })
            .AddEntityFrameworkStores<CafeFlowContext>()
            .AddDefaultTokenProviders();

            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.AccessDeniedPath = "/Account/AccessDenied";

                options.ExpireTimeSpan = TimeSpan.FromHours(8);
                options.SlidingExpiration = true;

                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy =
                    CookieSecurePolicy.Always;
            });

            return services;
        }
    }
}
