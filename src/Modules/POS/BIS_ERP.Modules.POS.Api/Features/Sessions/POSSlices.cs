using BIS_ERP.Modules.POS.Domain;
using BIS_ERP.Modules.POS.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BIS_ERP.Modules.Inventory.Api.Features.Transactions;
using BIS_ERP.Modules.Finance.Api.Features.JournalVouchers;

namespace BIS_ERP.Modules.POS.Api.Features.Sessions;

public record OpenSessionCommand(Guid UserId, decimal OpeningBalance) : IRequest<Result<Guid>>;
public record CloseSessionCommand(Guid SessionId, decimal ClosingBalance) : IRequest<Result<bool>>;

public class SessionHandlers : 
    IRequestHandler<OpenSessionCommand, Result<Guid>>,
    IRequestHandler<CloseSessionCommand, Result<bool>>
{
    private readonly POSDbContext _context;
    public SessionHandlers(POSDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(OpenSessionCommand request, CancellationToken cancellationToken)
    {
        var session = new POSSession
        {
            Id = Guid.NewGuid(),
            SessionNumber = $"POS-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
            OpeningDate = DateTime.UtcNow,
            Status = POSSessionStatus.Open,
            UserId = request.UserId,
            OpeningBalance = request.OpeningBalance
        };

        _context.Sessions.Add(session);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(session.Id);
    }

    public async Task<Result<bool>> Handle(CloseSessionCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.Sessions.FindAsync(request.SessionId);
        if (session == null) return Result<bool>.Failure("الجلسة غير موجودة");

        session.Status = POSSessionStatus.Closed;
        session.ClosingDate = DateTime.UtcNow;
        session.ClosingBalance = request.ClosingBalance;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}

[ApiController]
[Route("api/pos/sessions")]
public class SessionsController : ControllerBase
{
    private readonly IMediator _mediator;
    public SessionsController(IMediator mediator) => _mediator = mediator;

    [HttpPost("open")]
    public async Task<ActionResult<Result<Guid>>> Open(OpenSessionCommand command) => await _mediator.Send(command);

    [HttpPost("close")]
    public async Task<ActionResult<Result<bool>>> Close(CloseSessionCommand command) => await _mediator.Send(command);
}

// Order Slice
public record CreatePOSOrderItem(Guid ItemId, string ItemName, decimal Quantity, decimal UnitPrice, Guid WarehouseId);
public record CreatePOSOrderCommand(Guid SessionId, List<CreatePOSOrderItem> Items) : IRequest<Result<Guid>>;

public class OrderHandlers : IRequestHandler<CreatePOSOrderCommand, Result<Guid>>
{
    private readonly POSDbContext _context;
    private readonly IMediator _mediator;

    public OrderHandlers(POSDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<Result<Guid>> Handle(CreatePOSOrderCommand request, CancellationToken cancellationToken)
    {
        var session = await _context.Sessions.FindAsync(request.SessionId);
        if (session == null || session.Status != POSSessionStatus.Open) 
            return Result<Guid>.Failure("يجب فتح جلسة أولاً");

        decimal total = request.Items.Sum(x => x.Quantity * x.UnitPrice);
        decimal tax = total * 0.15m;
        decimal net = total + tax;

        var order = new POSOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = $"ORD-{DateTime.Now:HHmmss}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
            OrderDate = DateTime.UtcNow,
            SessionId = request.SessionId,
            TotalAmount = total,
            TaxAmount = tax,
            NetAmount = net,
            Items = request.Items.Select(x => new POSOrderItem
            {
                Id = Guid.NewGuid(),
                ItemId = x.ItemId,
                ItemName = x.ItemName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                LineTotal = x.Quantity * x.UnitPrice
            }).ToList()
        };

        _context.Orders.Add(order);
        session.TotalSales += net;
        await _context.SaveChangesAsync(cancellationToken);

        // Integration: Inventory
        foreach (var item in request.Items)
        {
            await _mediator.Send(new RecordTransactionCommand(
                item.ItemId,
                item.WarehouseId,
                -item.Quantity,
                Inventory.Domain.TransactionType.Sale,
                order.OrderNumber,
                $"POS Order: {order.OrderNumber}"
            ), cancellationToken);
        }

        // Integration: Finance (Cash Sales)
        var cashAccountId = Guid.Parse("00000000-0000-0000-0000-000000000020"); // Cash in POS
        var salesAccountId = Guid.Parse("00000000-0000-0000-0000-000000000001"); // Sales
        var vatAccountId = Guid.Parse("00000000-0000-0000-0000-000000000002");   // VAT

        var jvEntries = new List<CreateJVEntry>
        {
            new CreateJVEntry(cashAccountId, net, 0, $"POS Sale {order.OrderNumber}"),
            new CreateJVEntry(salesAccountId, 0, total, $"POS Sale {order.OrderNumber}"),
            new CreateJVEntry(vatAccountId, 0, tax, $"VAT POS {order.OrderNumber}")
        };

        await _mediator.Send(new CreateJVCommand(
            order.OrderDate,
            $"Automatic JV for POS Order {order.OrderNumber}",
            jvEntries
        ), cancellationToken);

        return Result<Guid>.Success(order.Id);
    }
}

[ApiController]
[Route("api/pos/orders")]
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    public OrdersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreatePOSOrderCommand command) => await _mediator.Send(command);
}
