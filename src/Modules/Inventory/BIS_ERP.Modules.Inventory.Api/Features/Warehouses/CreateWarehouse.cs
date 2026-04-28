using BIS_ERP.Modules.Inventory.Domain;
using BIS_ERP.Modules.Inventory.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Inventory.Api.Features.Warehouses;

// 1. Command
public record CreateWarehouseCommand(string Name, string Code, string Location, Guid BranchId) : IRequest<Result<Guid>>;

// 2. Handler
public class CreateWarehouseHandler : IRequestHandler<CreateWarehouseCommand, Result<Guid>>
{
    private readonly InventoryDbContext _context;

    public CreateWarehouseHandler(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            Location = request.Location,
            BranchId = request.BranchId
        };

        _context.Warehouses.Add(warehouse);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<Guid>.Success(warehouse.Id);
    }
}

// 3. Controller (Part of the Slice)
[ApiController]
[Route("api/inventory/warehouses")]
public class WarehousesController : ControllerBase
{
    private readonly IMediator _mediator;

    public WarehousesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateWarehouseCommand command)
    {
        return await _mediator.Send(command);
    }

    [HttpGet]
    public async Task<ActionResult<Result<List<Warehouse>>>> GetAll()
    {
        var warehouses = await _mediator.Send(new GetWarehousesQuery());
        return Ok(warehouses);
    }
}

// 4. Get Query
public record GetWarehousesQuery() : IRequest<Result<List<Warehouse>>>;

public class GetWarehousesHandler : IRequestHandler<GetWarehousesQuery, Result<List<Warehouse>>>
{
    private readonly InventoryDbContext _context;

    public GetWarehousesHandler(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<Warehouse>>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
    {
        var warehouses = await _context.Warehouses.ToListAsync<Warehouse>(cancellationToken);
        return Result<List<Warehouse>>.Success(warehouses);
    }
}
