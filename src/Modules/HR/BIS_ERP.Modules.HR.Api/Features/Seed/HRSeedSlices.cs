using BIS_ERP.Modules.HR.Api.Features.Employees;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.HR.Api.Features.Seed;

public record SeedHRCommand() : IRequest<Result<bool>>;

public class HRSeedHandlers : IRequestHandler<SeedHRCommand, Result<bool>>
{
    private readonly IMediator _mediator;
    public HRSeedHandlers(IMediator mediator) => _mediator = mediator;

    public async Task<Result<bool>> Handle(SeedHRCommand request, CancellationToken cancellationToken)
    {
        // 1. Departments
        var itDept = (await _mediator.Send(new CreateDepartmentCommand("تقنية المعلومات", "IT"), cancellationToken)).Data;
        var hrDept = (await _mediator.Send(new CreateDepartmentCommand("الموارد البشرية", "HR"), cancellationToken)).Data;
        var financeDept = (await _mediator.Send(new CreateDepartmentCommand("المالية", "FIN"), cancellationToken)).Data;
        var salesDept = (await _mediator.Send(new CreateDepartmentCommand("المبيعات", "SALES"), cancellationToken)).Data;
        var operationsDept = (await _mediator.Send(new CreateDepartmentCommand("العمليات", "OPS"), cancellationToken)).Data;

        // 2. Job Titles
        var mgrJob = (await _mediator.Send(new CreateJobTitleCommand("مدير"), cancellationToken)).Data;
        var devJob = (await _mediator.Send(new CreateJobTitleCommand("مطور برمجيات"), cancellationToken)).Data;
        var accJob = (await _mediator.Send(new CreateJobTitleCommand("محاسب"), cancellationToken)).Data;
        var specJob = (await _mediator.Send(new CreateJobTitleCommand("أخصائي"), cancellationToken)).Data;
        var engJob = (await _mediator.Send(new CreateJobTitleCommand("مهندس"), cancellationToken)).Data;

        // 3. Employees
        await _mediator.Send(new CreateEmployeeCommand("محمد", "أحمد", "EMP001", "1000000001", new DateTime(1990, 1, 1), DateTime.Now.AddYears(-5), itDept, mgrJob, "0500000001", "mohammed@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("سارة", "علي", "EMP002", "1000000002", new DateTime(1992, 5, 10), DateTime.Now.AddYears(-3), hrDept, specJob, "0500000002", "sara@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("خالد", "محمود", "EMP003", "1000000003", new DateTime(1985, 3, 20), DateTime.Now.AddYears(-10), financeDept, mgrJob, "0500000003", "khaled@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("فاطمة", "سعيد", "EMP004", "1000000004", new DateTime(1995, 8, 15), DateTime.Now.AddYears(-2), salesDept, specJob, "0500000004", "fatima@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("عبدالله", "عمر", "EMP005", "1000000005", new DateTime(1988, 12, 5), DateTime.Now.AddYears(-7), itDept, devJob, "0500000005", "abdullah@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("ليلى", "يوسف", "EMP006", "1000000006", new DateTime(1993, 7, 22), DateTime.Now.AddYears(-4), hrDept, mgrJob, "0500000006", "layla@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("فهد", "منصور", "EMP007", "1000000007", new DateTime(1991, 2, 28), DateTime.Now.AddYears(-6), financeDept, accJob, "0500000007", "fahad@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("نورة", "حمد", "EMP008", "1000000008", new DateTime(1996, 11, 30), DateTime.Now.AddYears(-1), operationsDept, engJob, "0500000008", "noura@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("ياسر", "إبراهيم", "EMP009", "1000000009", new DateTime(1987, 6, 14), DateTime.Now.AddYears(-8), salesDept, mgrJob, "0500000009", "yasser@example.com"), cancellationToken);
        await _mediator.Send(new CreateEmployeeCommand("ريم", "صالح", "EMP010", "1000000010", new DateTime(1994, 9, 19), DateTime.Now.AddYears(-2), itDept, devJob, "0500000010", "reem@example.com"), cancellationToken);

        return Result<bool>.Success(true);
    }
}

[ApiController]
[Route("api/hr/seed")]
public class HRSeedController : ControllerBase
{
    private readonly IMediator _mediator;
    public HRSeedController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<bool>>> Seed() => await _mediator.Send(new SeedHRCommand());
}
