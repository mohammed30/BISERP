using BIS_ERP.Modules.Identity.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Identity.Infrastructure.Persistence;

public static class DbInitializer
{
    public static async Task SeedAsync(IdentityDbContext context, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
    {
        // Apply migrations
        await context.Database.MigrateAsync();

        // Seed Roles
        string[] roleNames = { "Admin", "Manager", "User", "Accountant", "InventoryManager" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new AppRole { Name = roleName, Description = $"{roleName} role" });
            }
        }

        // Seed Company
        var company = await context.Companies.FirstOrDefaultAsync();
        if (company == null)
        {
            company = new Company
            {
                Name = "BIS ERP Solutions",
                TaxNumber = "123456789",
                Address = "Main Street, HQ",
                Email = "info@biserp.com"
            };
            context.Companies.Add(company);
            await context.SaveChangesAsync();
        }

        // Seed Branch
        var branch = await context.Branches.FirstOrDefaultAsync();
        if (branch == null)
        {
            branch = new Branch
            {
                Name = "Main Branch",
                Code = "MB01",
                Address = "HQ Building",
                CompanyId = company.Id
            };
            context.Branches.Add(branch);
            await context.SaveChangesAsync();
        }

        // Seed Admin User
        var adminEmail = "admin@biserp.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new AppUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                EmailConfirmed = true,
                IsActive = true,
                CurrentBranchId = branch.Id
            };

            var result = await userManager.CreateAsync(adminUser, "Admin@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
        else if (adminUser.CurrentBranchId == null)
        {
            adminUser.CurrentBranchId = branch.Id;
            await userManager.UpdateAsync(adminUser);
        }
    }
}
