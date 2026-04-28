using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.Inventory.Domain;

public class Item : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Barcode { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal MinStockLevel { get; set; }
    
    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    
    public Guid UnitId { get; set; }
    public Unit Unit { get; set; } = null!;
    
    public bool IsActive { get; set; } = true;
}
