using BIS_ERP.Shared.Domain;
using Microsoft.AspNetCore.Identity;
using System;

namespace BIS_ERP.Modules.Identity.Domain;

public class AppUser : IdentityUser<Guid>, IAuditable
{
    public string FullName { get; set; } = string.Empty;
    public Guid? CurrentBranchId { get; set; }
    public bool IsActive { get; set; } = true;

    // IAuditable implementation
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
}
