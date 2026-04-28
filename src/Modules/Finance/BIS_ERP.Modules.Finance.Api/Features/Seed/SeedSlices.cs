using BIS_ERP.Modules.Finance.Domain;
using BIS_ERP.Modules.Finance.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BIS_ERP.Modules.Finance.Api.Features.Accounts;
using BIS_ERP.Modules.Finance.Api.Features.CostCenters;

namespace BIS_ERP.Modules.Finance.Api.Features.Seed;

public record SeedCOACommand() : IRequest<Result<bool>>;

public class SeedHandlers : IRequestHandler<SeedCOACommand, Result<bool>>
{
    private readonly IMediator _mediator;
    public SeedHandlers(IMediator mediator) => _mediator = mediator;

    public async Task<Result<bool>> Handle(SeedCOACommand request, CancellationToken cancellationToken)
    {
        // 1. Assets (1000)
        var assetsId = (await _mediator.Send(new CreateAccountCommand("الأصول", "حساب الأصول الرئيسي", AccountType.Asset, true, null), cancellationToken)).Data;
        
        // 1100. Current Assets
        var currentAssetsId = (await _mediator.Send(new CreateAccountCommand("الأصول المتداولة", "الأصول المتداولة", AccountType.Asset, true, assetsId), cancellationToken)).Data;
        
        // 110001. Cash
        await _mediator.Send(new CreateAccountCommand("الصندوق", "نقدية بالصندوق", AccountType.Asset, false, currentAssetsId), cancellationToken);
        // 110002. Banks
        await _mediator.Send(new CreateAccountCommand("البنوك", "نقدية بالبنوك", AccountType.Asset, false, currentAssetsId), cancellationToken);

        // 2. Liabilities (2000)
        var liabilitiesId = (await _mediator.Send(new CreateAccountCommand("الخصوم", "حساب الخصوم الرئيسي", AccountType.Liability, true, null), cancellationToken)).Data;
        
        // 3. Equity (3000)
        var equityId = (await _mediator.Send(new CreateAccountCommand("حقوق الملكية", "حساب حقوق الملكية", AccountType.Equity, true, null), cancellationToken)).Data;
        
        // 4. Income (4000)
        var incomeId = (await _mediator.Send(new CreateAccountCommand("الإيرادات", "حساب الإيرادات", AccountType.Income, true, null), cancellationToken)).Data;
        await _mediator.Send(new CreateAccountCommand("مبيعات المنتجات", "إيرادات بيع المنتجات", AccountType.Income, false, incomeId), cancellationToken);

        // 5. Expenses (5000)
        var expensesId = (await _mediator.Send(new CreateAccountCommand("المصروفات", "حساب المصروفات", AccountType.Expense, true, null), cancellationToken)).Data;
        await _mediator.Send(new CreateAccountCommand("الرواتب والأجور", "مصاريف الرواتب", AccountType.Expense, false, expensesId), cancellationToken);

        // 6. Cost Centers
        var adminCC = (await _mediator.Send(new CreateCostCenterCommand("الإدارة العامة", "قسم الإدارة", true, null), cancellationToken)).Data;
        await _mediator.Send(new CreateCostCenterCommand("قسم التقنية", "تكنولوجيا المعلومات", false, adminCC), cancellationToken);
        await _mediator.Send(new CreateCostCenterCommand("قسم الموارد البشرية", "شؤون الموظفين", false, adminCC), cancellationToken);

        var salesCC = (await _mediator.Send(new CreateCostCenterCommand("إدارة المبيعات", "المبيعات والتسويق", true, null), cancellationToken)).Data;
        await _mediator.Send(new CreateCostCenterCommand("مبيعات جدة", "فرع جدة", false, salesCC), cancellationToken);
        await _mediator.Send(new CreateCostCenterCommand("مبيعات الرياض", "فرع الرياض", false, salesCC), cancellationToken);

        return Result<bool>.Success(true);
    }
}

[ApiController]
[Route("api/finance/seed")]
public class SeedController : ControllerBase
{
    private readonly IMediator _mediator;
    public SeedController(IMediator mediator) => _mediator = mediator;

    [HttpPost("coa")]
    public async Task<ActionResult<Result<bool>>> Seed() => await _mediator.Send(new SeedCOACommand());
}
