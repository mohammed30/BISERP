using BIS_ERP.Shared.Domain;
using System;
using System.Collections.Generic;

namespace BIS_ERP.Modules.Inventory.Domain;

public class Category : AuditableEntity<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public Guid? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }
    public ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
