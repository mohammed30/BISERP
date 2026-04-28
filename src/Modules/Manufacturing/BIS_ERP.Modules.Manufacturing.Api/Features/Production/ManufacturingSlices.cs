using BIS_ERP.Modules.Manufacturing.Domain;
using BIS_ERP.Modules.Manufacturing.Infrastructure.Persistence;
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

namespace BIS_ERP.Modules.Manufacturing.Api.Features.Production;

public record CreateBOMItem(Guid RawMaterialId, decimal Quantity);
public record CreateBOMCommand(Guid FinishedGoodId, string Name, decimal ProductionQuantity, List<CreateBOMItem> Items) : IRequest<Result<Guid>>;

public class BOMHandlers : IRequestHandler<CreateBOMCommand, Result<Guid>>
{
    private readonly ManufacturingDbContext _context;
    public BOMHandlers(ManufacturingDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateBOMCommand request, CancellationToken cancellationToken)
    {
        var bom = new BOM
        {
            Id = Guid.NewGuid(),
            FinishedGoodId = request.FinishedGoodId,
            Name = request.Name,
            ProductionQuantity = request.ProductionQuantity,
            Items = request.Items.Select(x => new BOMItem
            {
                Id = Guid.NewGuid(),
                RawMaterialId = x.RawMaterialId,
                Quantity = x.Quantity
            }).ToList()
        };

        _context.BOMs.Add(bom);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(bom.Id);
    }
}

// Work Order Execution
public record CreateWorkOrderCommand(Guid BOMId, decimal TargetQuantity, DateTime PlannedStartDate) : IRequest<Result<Guid>>;
public record ExecuteWorkOrderCommand(Guid WorkOrderId, Guid WarehouseId) : IRequest<Result<bool>>;

public class WorkOrderHandlers : 
    IRequestHandler<CreateWorkOrderCommand, Result<Guid>>,
    IRequestHandler<ExecuteWorkOrderCommand, Result<bool>>
{
    private readonly ManufacturingDbContext _context;
    private readonly IMediator _mediator;

    public WorkOrderHandlers(ManufacturingDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    public async Task<Result<Guid>> Handle(CreateWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var wo = new WorkOrder
        {
            Id = Guid.NewGuid(),
            OrderNumber = $"WO-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
            BOMId = request.BOMId,
            TargetQuantity = request.TargetQuantity,
            PlannedStartDate = request.PlannedStartDate,
            Status = WorkOrderStatus.Draft
        };

        _context.WorkOrders.Add(wo);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(wo.Id);
    }

    public async Task<Result<bool>> Handle(ExecuteWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var wo = await _context.WorkOrders.Include(x => x.BOM).ThenInclude(x => x.Items).FirstOrDefaultAsync(x => x.Id == request.WorkOrderId);
        if (wo == null) return Result<bool>.Failure("أمر التشغيل غير موجود");

        // 1. Consume Raw Materials (Inventory)
        foreach (var item in wo.BOM.Items)
        {
            await _mediator.Send(new RecordTransactionCommand(
                item.RawMaterialId,
                request.WarehouseId,
                -(item.Quantity * (wo.TargetQuantity / wo.BOM.ProductionQuantity)),
                Inventory.Domain.TransactionType.Adjustment, // Or define ProductionConsumption
                wo.OrderNumber,
                $"Raw Material Consumption for {wo.OrderNumber}"
            ), cancellationToken);
        }

        // 2. Add Finished Good (Inventory)
        await _mediator.Send(new RecordTransactionCommand(
            wo.BOM.FinishedGoodId,
            request.WarehouseId,
            wo.TargetQuantity,
            Inventory.Domain.TransactionType.Adjustment, // Or define ProductionOutput
            wo.OrderNumber,
            $"Production Output for {wo.OrderNumber}"
        ), cancellationToken);

        // 3. Finance (WIP to Finished Goods JV)
        // ... Logic for Costing ...

        wo.Status = WorkOrderStatus.Completed;
        wo.ActualEndDate = DateTime.UtcNow;
        wo.ProducedQuantity = wo.TargetQuantity;

        await _context.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}

[ApiController]
[Route("api/manufacturing/production")]
public class ProductionController : ControllerBase
{
    private readonly IMediator _mediator;
    public ProductionController(IMediator mediator) => _mediator = mediator;

    [HttpPost("bom")]
    public async Task<ActionResult<Result<Guid>>> CreateBOM(CreateBOMCommand command) => await _mediator.Send(command);

    [HttpPost("workorder")]
    public async Task<ActionResult<Result<Guid>>> CreateWorkOrder(CreateWorkOrderCommand command) => await _mediator.Send(command);

    [HttpPost("workorder/execute")]
    public async Task<ActionResult<Result<bool>>> Execute(ExecuteWorkOrderCommand command) => await _mediator.Send(command);
}
