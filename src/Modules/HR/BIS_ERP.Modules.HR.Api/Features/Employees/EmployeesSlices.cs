using BIS_ERP.Modules.HR.Domain;
using BIS_ERP.Modules.HR.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.HR.Api.Features.Employees;

public record CreateEmployeeCommand(
    string FirstName, 
    string LastName, 
    string EmployeeCode, 
    string NationalId, 
    DateTime DateOfBirth, 
    DateTime HireDate, 
    Guid DepartmentId, 
    Guid JobTitleId, 
    string Phone, 
    string Email) : IRequest<Result<Guid>>;

public record CreateDepartmentCommand(string Name, string Code) : IRequest<Result<Guid>>;
public record CreateJobTitleCommand(string Title) : IRequest<Result<Guid>>;

public record GetEmployeesQuery() : IRequest<Result<List<Employee>>>;

public class EmployeeHandlers : 
    IRequestHandler<CreateEmployeeCommand, Result<Guid>>,
    IRequestHandler<CreateDepartmentCommand, Result<Guid>>,
    IRequestHandler<CreateJobTitleCommand, Result<Guid>>,
    IRequestHandler<GetEmployeesQuery, Result<List<Employee>>>
{
    private readonly HRDbContext _context;
    public EmployeeHandlers(HRDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = new Employee
        {
            Id = Guid.NewGuid(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            EmployeeCode = request.EmployeeCode,
            NationalId = request.NationalId,
            DateOfBirth = request.DateOfBirth,
            HireDate = request.HireDate,
            DepartmentId = request.DepartmentId,
            JobTitleId = request.JobTitleId,
            Phone = request.Phone,
            Email = request.Email
        };

        _context.Employees.Add(employee);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(employee.Id);
    }

    public async Task<Result<Guid>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
    {
        var dept = new Department { Id = Guid.NewGuid(), Name = request.Name, Code = request.Code };
        _context.Departments.Add(dept);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(dept.Id);
    }

    public async Task<Result<Guid>> Handle(CreateJobTitleCommand request, CancellationToken cancellationToken)
    {
        var job = new JobTitle { Id = Guid.NewGuid(), Title = request.Title };
        _context.JobTitles.Add(job);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(job.Id);
    }

    public async Task<Result<List<Employee>>> Handle(GetEmployeesQuery request, CancellationToken cancellationToken)
    {
        var employees = await _context.Employees.ToListAsync(cancellationToken);
        return Result<List<Employee>>.Success(employees);
    }
}

[ApiController]
[Route("api/hr/employees")]
public class EmployeesController : ControllerBase
{
    private readonly IMediator _mediator;
    public EmployeesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateEmployeeCommand command) => await _mediator.Send(command);

    [HttpPost("departments")]
    public async Task<ActionResult<Result<Guid>>> CreateDepartment(CreateDepartmentCommand command) => await _mediator.Send(command);

    [HttpPost("job-titles")]
    public async Task<ActionResult<Result<Guid>>> CreateJobTitle(CreateJobTitleCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<Employee>>>> GetAll() => Ok(await _mediator.Send(new GetEmployeesQuery()));
}
