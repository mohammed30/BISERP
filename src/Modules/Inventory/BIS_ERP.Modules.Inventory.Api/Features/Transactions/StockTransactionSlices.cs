using BIS_ERP.Modules.Inventory.Domain;
using BIS_ERP.Modules.Inventory.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Inventory.Api.Features.Transactions;

public record RecordTransactionCommand(
    Guid ItemId, 
    Guid WarehouseId, 
    decimal Quantity, 
    TransactionType Type, 
    string ReferenceNumber, 
    string Remarks) : IRequest<Result<Guid>>;

public class TransactionHandlers : IRequestHandler<RecordTransactionCommand, Result<Guid>>
{
    private readonly InventoryDbContext _context;
    public TransactionHandlers(InventoryDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(RecordTransactionCommand request, CancellationToken cancellationToken)
    {
        // 1. Create Transaction Record
        var transaction = new StockTransaction
        {
            Id = Guid.NewGuid(),
            ItemId = request.ItemId,
            WarehouseId = request.WarehouseId,
            Quantity = request.Quantity,
            Type = request.Type,
            ReferenceNumber = request.ReferenceNumber,
            TransactionDate = DateTime.UtcNow,
            Remarks = request.Remarks
        };

        // 2. Update Ledger (Get current balance)
        var lastLedgerEntry = await _context.StockLedgers
            .Where(x => x.ItemId == request.ItemId && x.WarehouseId == request.WarehouseId)
            .OrderByDescending(x => x.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);

        decimal currentBalance = lastLedgerEntry?.NewBalance ?? 0;
        decimal newBalance = currentBalance + request.Quantity;

        var ledgerEntry = new StockLedger
        {
            Id = Guid.NewGuid(),
            ItemId = request.ItemId,
            WarehouseId = request.WarehouseId,
            QuantityChange = request.Quantity,
            NewBalance = newBalance,
            CreatedAt = DateTime.UtcNow,
            Reference = request.ReferenceNumber
        };

        _context.StockTransactions.Add(transaction);
        _context.StockLedgers.Add(ledgerEntry);
        
        await _context.SaveChangesAsync(cancellationToken);
        
        return Result<Guid>.Success(transaction.Id);
    }
}

[ApiController]
[Route("api/inventory/transactions")]
public class TransactionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public TransactionsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Record(RecordTransactionCommand command) => await _mediator.Send(command);
}
