using BIS_ERP.Modules.Manufacturing.Domain;
using BIS_ERP.Shared.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace BIS_ERP.Modules.Manufacturing.Infrastructure.Persistence;

public class ManufacturingDbContext : DbContext
{
    private readonly AuditableEntityInterceptor _auditableEntityInterceptor;

    public ManufacturingDbContext(
        DbContextOptions<ManufacturingDbContext> options,
        AuditableEntityInterceptor auditableEntityInterceptor)
        : base(options)
    {
        _auditableEntityInterceptor = auditableEntityInterceptor;
    }

    public DbSet<BOM> BOMs { get; set; }
    public DbSet<BOMItem> BOMItems { get; set; }
    public DbSet<WorkOrder> WorkOrders { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_auditableEntityInterceptor);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("mrp");
    }
}
