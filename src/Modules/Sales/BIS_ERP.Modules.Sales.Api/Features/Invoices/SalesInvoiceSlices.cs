using BIS_ERP.Modules.Sales.Domain;
using BIS_ERP.Modules.Sales.Infrastructure.Persistence;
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

namespace BIS_ERP.Modules.Sales.Api.Features.Invoices;

public record CreateSalesInvoiceItem(Guid ItemId, string ItemName, decimal Quantity, decimal UnitPrice, Guid WarehouseId);
public record CreateSalesInvoiceCommand(
    Guid CustomerId, 
    DateTime Date, 
    List<CreateSalesInvoiceItem> Items,
    decimal TaxRate = 0.15m) : IRequest<Result<Guid>>;

public class SalesInvoiceHandlers : IRequestHandler<CreateSalesInvoiceCommand, Result<Guid>>
{
    private readonly SalesDbContext _context;
    private readonly IMediator _mediator;

    public SalesInvoiceHandlers(SalesDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<Result<Guid>> Handle(CreateSalesInvoiceCommand request, CancellationToken cancellationToken)
    {
        // 1. Calculate Totals
        decimal totalAmount = request.Items.Sum(x => x.Quantity * x.UnitPrice);
        decimal taxAmount = totalAmount * request.TaxRate;
        decimal netAmount = totalAmount + taxAmount;

        var invoice = new SalesInvoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = $"SINV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
            InvoiceDate = request.Date,
            CustomerId = request.CustomerId,
            TotalAmount = totalAmount,
            TaxAmount = taxAmount,
            NetAmount = netAmount,
            Items = request.Items.Select(x => new SalesInvoiceItem
            {
                Id = Guid.NewGuid(),
                ItemId = x.ItemId,
                ItemName = x.ItemName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TotalLineAmount = x.Quantity * x.UnitPrice
            }).ToList()
        };

        _context.SalesInvoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);

        // 2. Integration: Update Inventory (Stock Deduction)
        foreach (var item in request.Items)
        {
            await _mediator.Send(new RecordTransactionCommand(
                item.ItemId,
                item.WarehouseId,
                -item.Quantity, // Negative for sale
                Inventory.Domain.TransactionType.Sale,
                invoice.InvoiceNumber,
                $"Sales Invoice: {invoice.InvoiceNumber}"
            ), cancellationToken);
        }

        // 3. Integration: Create Journal Voucher in Finance
        // In a real app, these AccountIds would come from configuration/settings
        var salesAccountId = Guid.Parse("00000000-0000-0000-0000-000000000001"); // Placeholder
        var vatAccountId = Guid.Parse("00000000-0000-0000-0000-000000000002");   // Placeholder
        var arAccountId = Guid.Parse("00000000-0000-0000-0000-000000000003");    // Accounts Receivable

        var jvEntries = new List<CreateJVEntry>
        {
            new CreateJVEntry(arAccountId, netAmount, 0, $"Invoice {invoice.InvoiceNumber}"), // Debit AR
            new CreateJVEntry(salesAccountId, 0, totalAmount, $"Invoice {invoice.InvoiceNumber}"), // Credit Sales
            new CreateJVEntry(vatAccountId, 0, taxAmount, $"VAT for {invoice.InvoiceNumber}") // Credit VAT
        };

        await _mediator.Send(new CreateJVCommand(
            invoice.InvoiceDate,
            $"Automatic JV for Sales Invoice {invoice.InvoiceNumber}",
            jvEntries
        ), cancellationToken);

        return Result<Guid>.Success(invoice.Id);
    }
}

[ApiController]
[Route("api/sales/invoices")]
public class SalesInvoicesController : ControllerBase
{
    private readonly IMediator _mediator;
    public SalesInvoicesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateSalesInvoiceCommand command) => await _mediator.Send(command);
}
