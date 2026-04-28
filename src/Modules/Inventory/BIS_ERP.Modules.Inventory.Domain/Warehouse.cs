using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.Inventory.Domain;

public class Warehouse : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public Guid BranchId { get; set; } // Linked to a branch
}
