using BIS_ERP.Modules.Inventory.Api.Features.Categories;
using BIS_ERP.Modules.Inventory.Api.Features.Items;
using BIS_ERP.Modules.Inventory.Api.Features.Units;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Inventory.Api.Features.Seed;

public record SeedInventoryCommand() : IRequest<Result<bool>>;

public class InventorySeedHandlers : IRequestHandler<SeedInventoryCommand, Result<bool>>
{
    private readonly IMediator _mediator;
    public InventorySeedHandlers(IMediator mediator) => _mediator = mediator;

    public async Task<Result<bool>> Handle(SeedInventoryCommand request, CancellationToken cancellationToken)
    {
        // 1. Units
        var pcId = (await _mediator.Send(new CreateUnitCommand("حبة", "حبة"), cancellationToken)).Data;
        var boxId = (await _mediator.Send(new CreateUnitCommand("كرتون", "كرتون"), cancellationToken)).Data;
        var kgId = (await _mediator.Send(new CreateUnitCommand("كيلو جرام", "كجم"), cancellationToken)).Data;
        var literId = (await _mediator.Send(new CreateUnitCommand("لتر", "لتر"), cancellationToken)).Data;
        var meterId = (await _mediator.Send(new CreateUnitCommand("متر", "متر"), cancellationToken)).Data;
        var packId = (await _mediator.Send(new CreateUnitCommand("عبوة", "عبوة"), cancellationToken)).Data;
        var rollId = (await _mediator.Send(new CreateUnitCommand("رول", "رول"), cancellationToken)).Data;
        var setId = (await _mediator.Send(new CreateUnitCommand("طقم", "طقم"), cancellationToken)).Data;
        var bagId = (await _mediator.Send(new CreateUnitCommand("كيس", "كيس"), cancellationToken)).Data;
        var dozenId = (await _mediator.Send(new CreateUnitCommand("درزن", "درزن"), cancellationToken)).Data;

        // 2. Categories
        var electronicsId = (await _mediator.Send(new CreateCategoryCommand("إلكترونيات", "أجهزة إلكترونية", null), cancellationToken)).Data;
        var furnitureId = (await _mediator.Send(new CreateCategoryCommand("أثاث", "أثاث مكتبي ومنزلي", null), cancellationToken)).Data;
        var stationeryId = (await _mediator.Send(new CreateCategoryCommand("قرطاسية", "أدوات مكتبية", null), cancellationToken)).Data;
        var rawMaterialsId = (await _mediator.Send(new CreateCategoryCommand("مواد خام", "مواد أولية للإنتاج", null), cancellationToken)).Data;
        var finishedGoodsId = (await _mediator.Send(new CreateCategoryCommand("منتجات نهائية", "منتجات جاهزة للبيع", null), cancellationToken)).Data;

        // 3. Items
        await _mediator.Send(new CreateItemCommand("لابتوب ديل", "IT-001", "123456789", "لابتوب مواصفات عالية", 3000, 4500, 5, electronicsId, pcId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("طاولة مكتب", "FUR-001", "223456789", "طاولة خشبية كبيرة", 500, 800, 2, furnitureId, pcId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("ورق A4", "STA-001", "323456789", "ورق تصوير 80 جرام", 15, 25, 50, stationeryId, boxId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("أسمنت", "RAW-001", "423456789", "أسمنت بورتلاندي", 12, 18, 100, rawMaterialsId, bagId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("شاشة سامسونج", "IT-002", "523456789", "شاشة 27 بوصة", 800, 1200, 10, electronicsId, pcId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("كرسي دوار", "FUR-002", "623456789", "كرسي مريح للظهر", 250, 400, 15, furnitureId, pcId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("كابل شبكة", "IT-003", "723456789", "كابل Cat6 طول 300 متر", 400, 600, 5, electronicsId, rollId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("حبر طابعة", "STA-002", "823456789", "حبر أسود ليزر", 150, 250, 20, stationeryId, pcId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("زيت محركات", "RAW-002", "923456789", "زيت 10W-40", 80, 120, 30, rawMaterialsId, packId), cancellationToken);
        await _mediator.Send(new CreateItemCommand("منظف أرضيات", "STA-003", "023456789", "منظف مركز 5 لتر", 20, 35, 40, stationeryId, literId), cancellationToken);

        return Result<bool>.Success(true);
    }
}

[ApiController]
[Route("api/inventory/seed")]
public class InventorySeedController : ControllerBase
{
    private readonly IMediator _mediator;
    public InventorySeedController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<bool>>> Seed() => await _mediator.Send(new SeedInventoryCommand());
}
