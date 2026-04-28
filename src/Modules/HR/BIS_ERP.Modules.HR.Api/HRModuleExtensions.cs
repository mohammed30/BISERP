using BIS_ERP.Modules.HR.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BIS_ERP.Modules.HR.Api;

public static class HRModuleExtensions
{
    public static IServiceCollection AddHRModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<HRDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
