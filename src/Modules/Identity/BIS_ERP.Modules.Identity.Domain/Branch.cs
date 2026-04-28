using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.Identity.Domain;

public class Branch : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    
    public Guid CompanyId { get; set; }
    public Company Company { get; set; } = null!;
}
