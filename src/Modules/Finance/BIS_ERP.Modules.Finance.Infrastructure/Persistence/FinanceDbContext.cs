using BIS_ERP.Modules.Finance.Domain;
using BIS_ERP.Shared.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace BIS_ERP.Modules.Finance.Infrastructure.Persistence;

public class FinanceDbContext : DbContext
{
    private readonly AuditableEntityInterceptor _auditableEntityInterceptor;

    public FinanceDbContext(
        DbContextOptions<FinanceDbContext> options,
        AuditableEntityInterceptor auditableEntityInterceptor)
        : base(options)
    {
        _auditableEntityInterceptor = auditableEntityInterceptor;
    }

    public DbSet<Account> Accounts { get; set; }
    public DbSet<CostCenter> CostCenters { get; set; }
    public DbSet<FiscalPeriod> FiscalPeriods { get; set; }
    public DbSet<JournalVoucher> JournalVouchers { get; set; }
    public DbSet<JournalVoucherEntry> JournalVoucherEntries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_auditableEntityInterceptor);
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("finance");
        
        // Ensure Parent/Child relation for Account
        builder.Entity<Account>()
            .HasOne(a => a.ParentAccount)
            .WithMany(a => a.SubAccounts)
            .HasForeignKey(a => a.ParentAccountId);

        builder.Entity<CostCenter>()
            .HasOne(a => a.ParentCostCenter)
            .WithMany(a => a.SubCenters)
            .HasForeignKey(a => a.ParentCostCenterId);
    }
}
