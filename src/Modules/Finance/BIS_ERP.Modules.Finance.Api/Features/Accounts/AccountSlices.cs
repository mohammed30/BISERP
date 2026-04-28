using BIS_ERP.Modules.Finance.Domain;
using BIS_ERP.Modules.Finance.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Finance.Api.Features.Accounts;

public record CreateAccountCommand(
    string Name, 
    string Description, 
    AccountType Type, 
    bool IsGroup, 
    Guid? ParentAccountId,
    string? Code = null) : IRequest<Result<Guid>>;

public record GetAccountsQuery() : IRequest<Result<List<Account>>>;

public class AccountHandlers : 
    IRequestHandler<CreateAccountCommand, Result<Guid>>,
    IRequestHandler<GetAccountsQuery, Result<List<Account>>>
{
    private readonly FinanceDbContext _context;
    public AccountHandlers(FinanceDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        string finalCode = request.Code ?? string.Empty;

        if (string.IsNullOrEmpty(finalCode))
        {
            if (request.ParentAccountId == null)
            {
                // Top level: 1, 2, 3, 4, 5
                var lastTop = await _context.Accounts
                    .Where(a => a.ParentAccountId == null && a.Type == request.Type)
                    .OrderByDescending(a => a.Code)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastTop == null)
                {
                    finalCode = ((int)request.Type).ToString().PadRight(4, '0'); // e.g., 1000
                }
                else
                {
                    if (int.TryParse(lastTop.Code, out int lastCodeInt))
                        finalCode = (lastCodeInt + 1000).ToString();
                    else
                        finalCode = ((int)request.Type).ToString().PadRight(4, '0');
                }
            }
            else
            {
                var parent = await _context.Accounts.FindAsync(request.ParentAccountId);
                if (parent == null) return Result<Guid>.Failure("الحساب الأب غير موجود");

                var lastChild = await _context.Accounts
                    .Where(a => a.ParentAccountId == request.ParentAccountId)
                    .OrderByDescending(a => a.Code)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastChild == null)
                {
                    finalCode = parent.Code + "01";
                }
                else
                {
                    if (long.TryParse(lastChild.Code, out long lastCodeLong))
                        finalCode = (lastCodeLong + 1).ToString();
                    else
                        finalCode = parent.Code + "01";
                }
            }
        }

        var account = new Account
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = finalCode,
            Description = request.Description,
            Type = request.Type,
            IsGroup = request.IsGroup,
            ParentAccountId = request.ParentAccountId
        };

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(account.Id);
    }

    public async Task<Result<List<Account>>> Handle(GetAccountsQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _context.Accounts
            .OrderBy(a => a.Code)
            .ToListAsync(cancellationToken);
        return Result<List<Account>>.Success(accounts);
    }
}

    [ApiController]
[Route("api/finance/accounts")]
public class AccountsController : ControllerBase
{
    private readonly IMediator _mediator;
    public AccountsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateAccountCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<Account>>>> GetAll() => Ok(await _mediator.Send(new GetAccountsQuery()));
}
