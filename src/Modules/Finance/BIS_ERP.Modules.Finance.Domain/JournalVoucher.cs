using BIS_ERP.Shared.Domain;
using System;
using System.Collections.Generic;

namespace BIS_ERP.Modules.Finance.Domain;

public enum JournalVoucherStatus
{
    Draft = 1,
    Posted = 2,
    Cancelled = 3
}

public class JournalVoucher : AuditableEntity<Guid>
{
    public string VoucherNumber { get; set; } = string.Empty;
    public DateTime VoucherDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public JournalVoucherStatus Status { get; set; } = JournalVoucherStatus.Draft;
    
    public ICollection<JournalVoucherEntry> Entries { get; set; } = new List<JournalVoucherEntry>();
    
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
}

public class JournalVoucherEntry : Entity<Guid>
{
    public Guid JournalVoucherId { get; set; }
    public JournalVoucher JournalVoucher { get; set; } = null!;
    
    public Guid AccountId { get; set; }
    public Account Account { get; set; } = null!;
    
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Memo { get; set; } = string.Empty;
}
