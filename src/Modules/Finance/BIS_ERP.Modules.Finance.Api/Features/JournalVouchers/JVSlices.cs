using BIS_ERP.Modules.Finance.Domain;
using BIS_ERP.Modules.Finance.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Finance.Api.Features.JournalVouchers;

public record CreateJVEntry(Guid AccountId, decimal Debit, decimal Credit, string Memo);

public record CreateJVCommand(
    DateTime VoucherDate, 
    string Description, 
    List<CreateJVEntry> Entries) : IRequest<Result<Guid>>;

public record GetJVsQuery() : IRequest<Result<List<JournalVoucher>>>;

public class JVHandlers : 
    IRequestHandler<CreateJVCommand, Result<Guid>>,
    IRequestHandler<GetJVsQuery, Result<List<JournalVoucher>>>
{
    private readonly FinanceDbContext _context;
    public JVHandlers(FinanceDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateJVCommand request, CancellationToken cancellationToken)
    {
        // 1. Validation: Balance
        var totalDebit = request.Entries.Sum(e => e.Debit);
        var totalCredit = request.Entries.Sum(e => e.Credit);

        if (totalDebit != totalCredit)
            return Result<Guid>.Failure("القيد غير متوازن: مجموع المدين يجب أن يساوي مجموع الدائن");

        if (totalDebit == 0)
            return Result<Guid>.Failure("لا يمكن حفظ قيد بمبلغ صفر");

        // 2. Generate Voucher Number
        var lastVoucher = await _context.JournalVouchers
            .OrderByDescending(v => v.VoucherNumber)
            .FirstOrDefaultAsync(cancellationToken);
            
        string nextNumber = "JV-" + DateTime.Now.ToString("yyyyMM") + "-0001";
        if (lastVoucher != null && lastVoucher.VoucherNumber.StartsWith("JV-" + DateTime.Now.ToString("yyyyMM")))
        {
            var lastSerial = int.Parse(lastVoucher.VoucherNumber.Split('-').Last());
            nextNumber = "JV-" + DateTime.Now.ToString("yyyyMM") + "-" + (lastSerial + 1).ToString().PadLeft(4, '0');
        }

        var jv = new JournalVoucher
        {
            Id = Guid.NewGuid(),
            VoucherNumber = nextNumber,
            VoucherDate = request.VoucherDate,
            Description = request.Description,
            Status = JournalVoucherStatus.Posted, // Auto-post for now in MVP
            TotalDebit = totalDebit,
            TotalCredit = totalCredit,
            Entries = request.Entries.Select(e => new JournalVoucherEntry
            {
                Id = Guid.NewGuid(),
                AccountId = e.AccountId,
                Debit = e.Debit,
                Credit = e.Credit,
                Memo = e.Memo
            }).ToList()
        };

        // 3. Update Account Balances
        foreach (var entry in jv.Entries)
        {
            var account = await _context.Accounts.FindAsync(entry.AccountId);
            if (account != null)
            {
                // Simple logic: Assets/Expenses increase with Debit, Liabilities/Equity/Income increase with Credit
                if (account.Type == AccountType.Asset || account.Type == AccountType.Expense)
                    account.Balance += (entry.Debit - entry.Credit);
                else
                    account.Balance += (entry.Credit - entry.Debit);
            }
        }

        _context.JournalVouchers.Add(jv);
        await _context.SaveChangesAsync(cancellationToken);
        
        return Result<Guid>.Success(jv.Id);
    }

    public async Task<Result<List<JournalVoucher>>> Handle(GetJVsQuery request, CancellationToken cancellationToken)
    {
        var jvs = await _context.JournalVouchers
            .Include(v => v.Entries)
            .ThenInclude(e => e.Account)
            .OrderByDescending(v => v.VoucherDate)
            .ToListAsync(cancellationToken);
            
        return Result<List<JournalVoucher>>.Success(jvs);
    }
}

[ApiController]
[Route("api/finance/jv")]
public class JVController : ControllerBase
{
    private readonly IMediator _mediator;
    public JVController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateJVCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<JournalVoucher>>>> GetAll() => Ok(await _mediator.Send(new GetJVsQuery()));
}
