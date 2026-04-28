using BIS_ERP.Shared.Domain;
using System;
using System.Collections.Generic;

namespace BIS_ERP.Modules.POS.Domain;

public enum POSSessionStatus
{
    Open = 1,
    Closed = 2
}

public class POSSession : AuditableEntity<Guid>
{
    public string SessionNumber { get; set; } = string.Empty;
    public DateTime OpeningDate { get; set; }
    public DateTime? ClosingDate { get; set; }
    public POSSessionStatus Status { get; set; }
    public Guid UserId { get; set; } // The user who opened the session
    
    public decimal OpeningBalance { get; set; }
    public decimal TotalSales { get; set; }
    public decimal ClosingBalance { get; set; }
}

public class POSOrder : AuditableEntity<Guid>
{
    public string OrderNumber { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public Guid SessionId { get; set; }
    
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal NetAmount { get; set; }
    
    public ICollection<POSOrderItem> Items { get; set; } = new List<POSOrderItem>();
}

public class POSOrderItem : Entity<Guid>
{
    public Guid POSOrderId { get; set; }
    public POSOrder POSOrder { get; set; } = null!;
    
    public Guid ItemId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}
