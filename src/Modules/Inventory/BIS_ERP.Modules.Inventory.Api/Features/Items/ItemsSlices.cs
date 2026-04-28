using BIS_ERP.Modules.Inventory.Domain;
using BIS_ERP.Modules.Inventory.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Inventory.Api.Features.Items;

public record CreateItemCommand(
    string Name, 
    string Code, 
    string Barcode, 
    string Description, 
    decimal PurchasePrice, 
    decimal SalePrice, 
    decimal MinStockLevel, 
    Guid CategoryId, 
    Guid UnitId) : IRequest<Result<Guid>>;

public record GetItemsQuery() : IRequest<Result<List<Item>>>;

public class ItemHandlers : 
    IRequestHandler<CreateItemCommand, Result<Guid>>,
    IRequestHandler<GetItemsQuery, Result<List<Item>>>
{
    private readonly InventoryDbContext _context;
    public ItemHandlers(InventoryDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateItemCommand request, CancellationToken cancellationToken)
    {
        var item = new Item
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            Barcode = request.Barcode,
            Description = request.Description,
            PurchasePrice = request.PurchasePrice,
            SalePrice = request.SalePrice,
            MinStockLevel = request.MinStockLevel,
            CategoryId = request.CategoryId,
            UnitId = request.UnitId
        };

        _context.Items.Add(item);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(item.Id);
    }

    public async Task<Result<List<Item>>> Handle(GetItemsQuery request, CancellationToken cancellationToken)
    {
        var items = await _context.Items
            .Include(x => x.Category)
            .Include(x => x.Unit)
            .ToListAsync(cancellationToken);
        return Result<List<Item>>.Success(items);
    }
}

[ApiController]
[Route("api/inventory/items")]
public class ItemsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ItemsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateItemCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<Item>>>> GetAll() => Ok(await _mediator.Send(new GetItemsQuery()));
}
