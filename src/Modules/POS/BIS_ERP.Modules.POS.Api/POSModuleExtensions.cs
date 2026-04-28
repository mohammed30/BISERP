using BIS_ERP.Modules.POS.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BIS_ERP.Modules.POS.Api;

public static class POSModuleExtensions
{
    public static IServiceCollection AddPOSModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<POSDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
