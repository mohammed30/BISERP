using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.Inventory.Domain;

public enum TransactionType
{
    Purchase = 1,
    Sale = 2,
    Adjustment = 3,
    Transfer = 4,
    Return = 5
}

public class StockTransaction : AuditableEntity<Guid>
{
    public Guid ItemId { get; set; }
    public Item Item { get; set; } = null!;
    
    public Guid WarehouseId { get; set; }
    public Warehouse Warehouse { get; set; } = null!;
    
    public decimal Quantity { get; set; } // Positive for addition, negative for deduction
    public TransactionType Type { get; set; }
    public string ReferenceNumber { get; set; } = string.Empty; // e.g., Invoice No, PO No
    public DateTime TransactionDate { get; set; }
    public string Remarks { get; set; } = string.Empty;
}

public class StockLedger : Entity<Guid>
{
    public Guid ItemId { get; set; }
    public Guid WarehouseId { get; set; }
    public decimal QuantityChange { get; set; }
    public decimal NewBalance { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Reference { get; set; } = string.Empty;
}
