using BIS_ERP.Shared.Domain;
using System;
using System.Collections.Generic;

namespace BIS_ERP.Modules.Manufacturing.Domain;

public class BOM : AuditableEntity<Guid>
{
    public Guid FinishedGoodId { get; set; } // The product being produced
    public string Name { get; set; } = string.Empty;
    public decimal ProductionQuantity { get; set; } = 1; // Base quantity (e.g., 1 unit)
    
    public ICollection<BOMItem> Items { get; set; } = new List<BOMItem>();
}

public class BOMItem : Entity<Guid>
{
    public Guid BOMId { get; set; }
    public BOM BOM { get; set; } = null!;
    
    public Guid RawMaterialId { get; set; }
    public decimal Quantity { get; set; }
}

public enum WorkOrderStatus
{
    Draft = 1,
    InProgress = 2,
    Completed = 3,
    Cancelled = 4
}

public class WorkOrder : AuditableEntity<Guid>
{
    public string OrderNumber { get; set; } = string.Empty;
    public Guid BOMId { get; set; }
    public BOM BOM { get; set; } = null!;
    
    public decimal TargetQuantity { get; set; }
    public decimal ProducedQuantity { get; set; }
    
    public DateTime PlannedStartDate { get; set; }
    public DateTime? ActualEndDate { get; set; }
    
    public WorkOrderStatus Status { get; set; }
}
