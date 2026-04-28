using System;

namespace BIS_ERP.Shared.Domain;

public abstract class Entity<TId>
{
    public TId Id { get; set; } = default!;

    protected Entity() { }

    protected Entity(TId id)
    {
        Id = id;
    }
}

public abstract class AuditableEntity<TId> : Entity<TId>, IAuditable
{
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? LastModifiedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
}
