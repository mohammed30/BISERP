using BIS_ERP.Modules.Purchasing.Domain;
using BIS_ERP.Modules.Purchasing.Infrastructure.Persistence;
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

namespace BIS_ERP.Modules.Purchasing.Api.Features.Invoices;

public record CreatePurchaseInvoiceItem(Guid ItemId, string ItemName, decimal Quantity, decimal UnitPrice, Guid WarehouseId);
public record CreatePurchaseInvoiceCommand(
    Guid VendorId, 
    DateTime Date, 
    List<CreatePurchaseInvoiceItem> Items,
    decimal TaxRate = 0.15m) : IRequest<Result<Guid>>;

public class PurchaseInvoiceHandlers : IRequestHandler<CreatePurchaseInvoiceCommand, Result<Guid>>
{
    private readonly PurchasingDbContext _context;
    private readonly IMediator _mediator;

    public PurchaseInvoiceHandlers(PurchasingDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<Result<Guid>> Handle(CreatePurchaseInvoiceCommand request, CancellationToken cancellationToken)
    {
        decimal totalAmount = request.Items.Sum(x => x.Quantity * x.UnitPrice);
        decimal taxAmount = totalAmount * request.TaxRate;
        decimal netAmount = totalAmount + taxAmount;

        var invoice = new PurchaseInvoice
        {
            Id = Guid.NewGuid(),
            InvoiceNumber = $"PINV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
            InvoiceDate = request.Date,
            VendorId = request.VendorId,
            TotalAmount = totalAmount,
            TaxAmount = taxAmount,
            NetAmount = netAmount,
            Items = request.Items.Select(x => new PurchaseInvoiceItem
            {
                Id = Guid.NewGuid(),
                ItemId = x.ItemId,
                ItemName = x.ItemName,
                Quantity = x.Quantity,
                UnitPrice = x.UnitPrice,
                TotalLineAmount = x.Quantity * x.UnitPrice
            }).ToList()
        };

        _context.PurchaseInvoices.Add(invoice);
        await _context.SaveChangesAsync(cancellationToken);

        // 2. Integration: Update Inventory (Stock Addition)
        foreach (var item in request.Items)
        {
            await _mediator.Send(new RecordTransactionCommand(
                item.ItemId,
                item.WarehouseId,
                item.Quantity, // Positive for purchase
                Inventory.Domain.TransactionType.Purchase,
                invoice.InvoiceNumber,
                $"Purchase Invoice: {invoice.InvoiceNumber}"
            ), cancellationToken);
        }

        // 3. Integration: Create Journal Voucher in Finance
        var purchaseAccountId = Guid.Parse("00000000-0000-0000-0000-000000000010"); // Placeholder
        var vatInputAccountId = Guid.Parse("00000000-0000-0000-0000-000000000011"); // Placeholder
        var apAccountId = Guid.Parse("00000000-0000-0000-0000-000000000012");      // Accounts Payable

        var jvEntries = new List<CreateJVEntry>
        {
            new CreateJVEntry(purchaseAccountId, totalAmount, 0, $"Invoice {invoice.InvoiceNumber}"), // Debit Purchases
            new CreateJVEntry(vatInputAccountId, taxAmount, 0, $"VAT for {invoice.InvoiceNumber}"), // Debit VAT Input
            new CreateJVEntry(apAccountId, 0, netAmount, $"Invoice {invoice.InvoiceNumber}") // Credit AP
        };

        await _mediator.Send(new CreateJVCommand(
            invoice.InvoiceDate,
            $"Automatic JV for Purchase Invoice {invoice.InvoiceNumber}",
            jvEntries
        ), cancellationToken);

        return Result<Guid>.Success(invoice.Id);
    }
}

[ApiController]
[Route("api/purchasing/invoices")]
public class PurchaseInvoicesController : ControllerBase
{
    private readonly IMediator _mediator;
    public PurchaseInvoicesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreatePurchaseInvoiceCommand command) => await _mediator.Send(command);
}
