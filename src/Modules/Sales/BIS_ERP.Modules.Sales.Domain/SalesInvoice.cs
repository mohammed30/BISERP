using BIS_ERP.Shared.Domain;
using System;
using System.Collections.Generic;

namespace BIS_ERP.Modules.Sales.Domain;

public class SalesInvoice : AuditableEntity<Guid>
{
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; }
    
    public Guid CustomerId { get; set; }
    // public Customer Customer { get; set; } = null!;
    
    public decimal TotalAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal NetAmount { get; set; }
    
    public ICollection<SalesInvoiceItem> Items { get; set; } = new List<SalesInvoiceItem>();
}

public class SalesInvoiceItem : Entity<Guid>
{
    public Guid SalesInvoiceId { get; set; }
    public SalesInvoice SalesInvoice { get; set; } = null!;
    
    public Guid ItemId { get; set; } // Reference to Inventory Item
    public string ItemName { get; set; } = string.Empty;
    
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalLineAmount { get; set; }
}
