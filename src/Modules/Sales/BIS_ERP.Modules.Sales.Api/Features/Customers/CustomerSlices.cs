using BIS_ERP.Modules.Sales.Domain;
using BIS_ERP.Modules.Sales.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Sales.Api.Features.Customers;

public record CreateCustomerCommand(string Name, string Code, string TaxNumber, string Email, string Phone) : IRequest<Result<Guid>>;
public record GetCustomersQuery() : IRequest<Result<List<Customer>>>;

public class CustomerHandlers : 
    IRequestHandler<CreateCustomerCommand, Result<Guid>>,
    IRequestHandler<GetCustomersQuery, Result<List<Customer>>>
{
    private readonly SalesDbContext _context;
    public CustomerHandlers(SalesDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
    {
        var customer = new Customer
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            TaxNumber = request.TaxNumber,
            Email = request.Email,
            Phone = request.Phone
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(customer.Id);
    }

    public async Task<Result<List<Customer>>> Handle(GetCustomersQuery request, CancellationToken cancellationToken)
    {
        var customers = await _context.Customers.ToListAsync(cancellationToken);
        return Result<List<Customer>>.Success(customers);
    }
}

[ApiController]
[Route("api/sales/customers")]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;
    public CustomersController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateCustomerCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<Customer>>>> GetAll() => await _mediator.Send(new GetCustomersQuery());
}
