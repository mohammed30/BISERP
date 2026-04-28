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

namespace BIS_ERP.Modules.Finance.Api.Features.Reports;

public record AccountReportItem(string Code, string Name, decimal Balance, decimal Debit, decimal Credit, AccountType Type);

public record TrialBalanceQuery() : IRequest<Result<List<AccountReportItem>>>;
public record IncomeStatementQuery() : IRequest<Result<List<AccountReportItem>>>;
public record BalanceSheetQuery() : IRequest<Result<List<AccountReportItem>>>;

public class ReportHandlers : 
    IRequestHandler<TrialBalanceQuery, Result<List<AccountReportItem>>>,
    IRequestHandler<IncomeStatementQuery, Result<List<AccountReportItem>>>,
    IRequestHandler<BalanceSheetQuery, Result<List<AccountReportItem>>>
{
    private readonly FinanceDbContext _context;
    public ReportHandlers(FinanceDbContext context) => _context = context;

    public async Task<Result<List<AccountReportItem>>> Handle(TrialBalanceQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.Accounts
            .OrderBy(a => a.Code)
            .ToListAsync(cancellationToken);

        var result = accounts.Select(a => new AccountReportItem(
            a.Code, 
            a.Name, 
            a.Balance,
            a.Balance > 0 ? (a.Type == AccountType.Asset || a.Type == AccountType.Expense ? a.Balance : 0) : (a.Type != AccountType.Asset && a.Type != AccountType.Expense ? -a.Balance : 0),
            a.Balance < 0 ? (a.Type == AccountType.Asset || a.Type == AccountType.Expense ? -a.Balance : 0) : (a.Type != AccountType.Asset && a.Type != AccountType.Expense ? a.Balance : 0),
            a.Type
        )).ToList();

        return Result<List<AccountReportItem>>.Success(result);
    }

    public async Task<Result<List<AccountReportItem>>> Handle(IncomeStatementQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.Accounts
            .Where(a => a.Type == AccountType.Income || a.Type == AccountType.Expense)
            .OrderBy(a => a.Code)
            .ToListAsync(cancellationToken);

        var result = accounts.Select(a => new AccountReportItem(a.Code, a.Name, a.Balance, 0, 0, a.Type)).ToList();
        return Result<List<AccountReportItem>>.Success(result);
    }

    public async Task<Result<List<AccountReportItem>>> Handle(BalanceSheetQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.Accounts
            .Where(a => a.Type == AccountType.Asset || a.Type == AccountType.Liability || a.Type == AccountType.Equity)
            .OrderBy(a => a.Code)
            .ToListAsync(cancellationToken);

        var result = accounts.Select(a => new AccountReportItem(a.Code, a.Name, a.Balance, 0, 0, a.Type)).ToList();
        return Result<List<AccountReportItem>>.Success(result);
    }
}

[ApiController]
[Route("api/finance/reports")]
public class ReportsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ReportsController(IMediator mediator) => _mediator = mediator;

    [HttpGet("trial-balance")]
    public async Task<ActionResult<Result<List<AccountReportItem>>>> GetTrialBalance() => Ok(await _mediator.Send(new TrialBalanceQuery()));

    [HttpGet("income-statement")]
    public async Task<ActionResult<Result<List<AccountReportItem>>>> GetIncomeStatement() => Ok(await _mediator.Send(new IncomeStatementQuery()));

    [HttpGet("balance-sheet")]
    public async Task<ActionResult<Result<List<AccountReportItem>>>> GetBalanceSheet() => Ok(await _mediator.Send(new BalanceSheetQuery()));
}
