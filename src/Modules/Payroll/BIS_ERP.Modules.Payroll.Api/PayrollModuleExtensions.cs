using BIS_ERP.Modules.Payroll.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BIS_ERP.Modules.Payroll.Api;

public static class PayrollModuleExtensions
{
    public static IServiceCollection AddPayrollModule(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        services.AddDbContext<PayrollDbContext>(options => options.UseNpgsql(connectionString));
        return services;
    }
}
