using BIS_ERP.Modules.Purchasing.Domain;
using BIS_ERP.Modules.Purchasing.Infrastructure.Persistence;
using BIS_ERP.Shared.Application.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Purchasing.Api.Features.Vendors;

public record CreateVendorCommand(string Name, string Code, string TaxNumber, string Email, string Phone) : IRequest<Result<Guid>>;
public record GetVendorsQuery() : IRequest<Result<List<Vendor>>>;

public class VendorHandlers : 
    IRequestHandler<CreateVendorCommand, Result<Guid>>,
    IRequestHandler<GetVendorsQuery, Result<List<Vendor>>>
{
    private readonly PurchasingDbContext _context;
    public VendorHandlers(PurchasingDbContext context) => _context = context;

    public async Task<Result<Guid>> Handle(CreateVendorCommand request, CancellationToken cancellationToken)
    {
        var vendor = new Vendor
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Code = request.Code,
            TaxNumber = request.TaxNumber,
            Email = request.Email,
            Phone = request.Phone
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(vendor.Id);
    }

    public async Task<Result<List<Vendor>>> Handle(GetVendorsQuery request, CancellationToken cancellationToken)
    {
        var vendors = await _context.Vendors.ToListAsync(cancellationToken);
        return Result<List<Vendor>>.Success(vendors);
    }
}

[ApiController]
[Route("api/purchasing/vendors")]
public class VendorsController : ControllerBase
{
    private readonly IMediator _mediator;
    public VendorsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateVendorCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<Vendor>>>> GetAll() => await _mediator.Send(new GetVendorsQuery());
}
