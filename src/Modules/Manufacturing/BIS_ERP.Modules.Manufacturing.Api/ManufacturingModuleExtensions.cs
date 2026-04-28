using BIS_ERP.Modules.Manufacturing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BIS_ERP.Modules.Manufacturing.Api;

public static class ManufacturingModuleExtensions
{
    public static IServiceCollection AddManufacturingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<ManufacturingDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
