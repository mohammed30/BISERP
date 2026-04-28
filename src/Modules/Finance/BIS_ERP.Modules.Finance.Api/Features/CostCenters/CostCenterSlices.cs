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

namespace BIS_ERP.Modules.Finance.Api.Features.CostCenters;

public record CreateCostCenterCommand(
    string Name, 
    string Description, 
    bool IsGroup, 
    Guid? ParentCostCenterId,
    string? Code = null) : IRequest<Result<Guid>>;

public record GetCostCentersQuery() : IRequest<Result<List<CostCenter>>>;

public class CostCenterHandlers : 
    IRequestHandler<CreateCostCenterCommand, Result<Guid>>,
    IRequestHandler<GetCostCentersQuery, Result<List<CostCenter>>>
{
    private readonly FinanceDbContext _context;
    public CostCenterHandlers(FinanceDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateCostCenterCommand request, CancellationToken cancellationToken)
    {
        string finalCode = request.Code ?? string.Empty;

        if (string.IsNullOrEmpty(finalCode))
        {
            if (request.ParentCostCenterId == null)
            {
                var lastTop = await _context.CostCenters
                    .Where(c => c.ParentCostCenterId == null)
                    .OrderByDescending(c => c.Code)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastTop == null)
                    finalCode = "CC-01";
                else
                {
                    var lastSerial = int.Parse(lastTop.Code.Split('-').Last());
                    finalCode = "CC-" + (lastSerial + 1).ToString().PadLeft(2, '0');
                }
            }
            else
            {
                var parent = await _context.CostCenters.FindAsync(request.ParentCostCenterId);
                if (parent == null) return Result<Guid>.Failure("مركز التكلفة الأب غير موجود");

                var lastChild = await _context.CostCenters
                    .Where(c => c.ParentCostCenterId == request.ParentCostCenterId)
                    .OrderByDescending(c => c.Code)
                    .FirstOrDefaultAsync(cancellationToken);

                if (lastChild == null)
                    finalCode = parent.Code + "-01";
                else
                {
                    var lastSerial = int.Parse(lastChild.Code.Split('-').Last());
                    finalCode = parent.Code + "-" + (lastSerial + 1).ToString().PadLeft(2, '0');
                }
            }
        }

        var cc = new CostCenter
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = finalCode,
            Description = request.Description,
            IsGroup = request.IsGroup,
            ParentCostCenterId = request.ParentCostCenterId
        };

        _context.CostCenters.Add(cc);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(cc.Id);
    }

    public async Task<Result<List<CostCenter>>> Handle(GetCostCentersQuery request, CancellationToken cancellationToken)
    {
        var centers = await _context.CostCenters
            .OrderBy(c => c.Code)
            .ToListAsync(cancellationToken);
        return Result<List<CostCenter>>.Success(centers);
    }
}

[ApiController]
[Route("api/finance/cost-centers")]
public class CostCentersController : ControllerBase
{
    private readonly IMediator _mediator;
    public CostCentersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateCostCenterCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<CostCenter>>>> GetAll() => Ok(await _mediator.Send(new GetCostCentersQuery()));
}
