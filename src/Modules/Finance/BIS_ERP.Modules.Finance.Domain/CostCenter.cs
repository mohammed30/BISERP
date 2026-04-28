using BIS_ERP.Shared.Domain;
using System;
using System.Collections.Generic;

namespace BIS_ERP.Modules.Finance.Domain;

public class CostCenter : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public bool IsGroup { get; set; }
    
    public Guid? ParentCostCenterId { get; set; }
    public CostCenter? ParentCostCenter { get; set; }
    public ICollection<CostCenter> SubCenters { get; set; } = new List<CostCenter>();
}
