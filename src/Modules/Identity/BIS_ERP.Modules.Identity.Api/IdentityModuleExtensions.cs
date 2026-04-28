using BIS_ERP.Modules.Identity.Application.Interfaces;
using BIS_ERP.Modules.Identity.Domain;
using BIS_ERP.Modules.Identity.Infrastructure.Persistence;
using BIS_ERP.Modules.Identity.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using BIS_ERP.Shared.Application.Interfaces;
using BIS_ERP.Shared.Infrastructure.Persistence.Interceptors;
using BIS_ERP.Shared.Infrastructure.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace BIS_ERP.Modules.Identity.Api;

public static class IdentityModuleExtensions
{
    public static IServiceCollection AddIdentityModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<IdentityDbContext>((sp, options) =>
        {
            var interceptor = sp.GetRequiredService<AuditableEntityInterceptor>();
            options.UseNpgsql(connectionString, 
                npgsqlOptions => npgsqlOptions.MigrationsHistoryTable("__MyMigrationsHistory", "identity"))
                   .AddInterceptors(interceptor);
        });

        services.AddIdentity<AppUser, AppRole>(options =>
        {
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireNonAlphanumeric = true;
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<IdentityDbContext>()
        .AddDefaultTokenProviders();

        // Register application services, repositories, etc.
        services.AddScoped<IIdentityService, IdentityService>();

        // Register Permission-based Authorization
        services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();

        return services;
    }
}
