using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.Finance.Domain;

public class FiscalPeriod : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty; // e.g., FY-2026
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public bool IsClosed { get; set; }
}
