using System;

namespace BIS_ERP.Shared.Domain;

public interface IAuditable
{
    Guid CreatedBy { get; set; }
    DateTime CreatedAt { get; set; }
    Guid? LastModifiedBy { get; set; }
    DateTime? LastModifiedAt { get; set; }
}
