using BIS_ERP.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace BIS_ERP.Modules.Identity.Infrastructure.Persistence;

public class IdentityDbContext : IdentityDbContext<AppUser, AppRole, Guid>
{
    public IdentityDbContext(DbContextOptions<IdentityDbContext> options)
        : base(options)
    {
    }

    public DbSet<Company> Companies { get; set; }
    public DbSet<Branch> Branches { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        
        builder.HasDefaultSchema("identity");

        // Custom configurations for Identity tables if needed
        builder.Entity<AppUser>(entity =>
        {
            entity.ToTable("Users");
        });

        builder.Entity<AppRole>(entity =>
        {
            entity.ToTable("Roles");
        });
    }
}
