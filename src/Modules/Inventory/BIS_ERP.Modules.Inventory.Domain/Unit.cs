using BIS_ERP.Shared.Domain;
using System;

namespace BIS_ERP.Modules.Inventory.Domain;

public class Unit : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty; // e.g., Kilogram, Piece
    public string Abbreviation { get; set; } = string.Empty; // e.g., kg, pc
}
