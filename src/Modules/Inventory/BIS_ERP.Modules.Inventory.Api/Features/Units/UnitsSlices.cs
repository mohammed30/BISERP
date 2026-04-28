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

namespace BIS_ERP.Modules.Inventory.Api.Features.Units;

public record CreateUnitCommand(string Name, string Abbreviation) : IRequest<Result<Guid>>;
public record GetUnitsQuery() : IRequest<Result<List<BIS_ERP.Modules.Inventory.Domain.Unit>>>;

public class UnitHandlers : 
    IRequestHandler<CreateUnitCommand, Result<Guid>>,
    IRequestHandler<GetUnitsQuery, Result<List<BIS_ERP.Modules.Inventory.Domain.Unit>>>
{
    private readonly InventoryDbContext _context;
    public UnitHandlers(InventoryDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateUnitCommand request, CancellationToken cancellationToken)
    {
        var unit = new BIS_ERP.Modules.Inventory.Domain.Unit { Id = Guid.NewGuid(), Name = request.Name, Abbreviation = request.Abbreviation };
        _context.Units.Add(unit);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(unit.Id);
    }

    public async Task<Result<List<BIS_ERP.Modules.Inventory.Domain.Unit>>> Handle(GetUnitsQuery request, CancellationToken cancellationToken)
    {
        var units = await _context.Units.ToListAsync(cancellationToken);
        return Result<List<BIS_ERP.Modules.Inventory.Domain.Unit>>.Success(units);
    }
}

[ApiController]
[Route("api/inventory/units")]
public class UnitsController : ControllerBase
{
    private readonly IMediator _mediator;
    public UnitsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateUnitCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<BIS_ERP.Modules.Inventory.Domain.Unit>>>> GetAll() => Ok(await _mediator.Send(new GetUnitsQuery()));
}
