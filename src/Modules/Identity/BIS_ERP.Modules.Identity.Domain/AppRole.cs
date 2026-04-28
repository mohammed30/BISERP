using BIS_ERP.Shared.Domain;
using Microsoft.AspNetCore.Identity;
using System;

namespace BIS_ERP.Modules.Identity.Domain;

public class AppRole : IdentityRole<Guid>, IAuditable
{
    public string Description { get; set; } = string.Empty;

    // IAuditable implementation
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
}
