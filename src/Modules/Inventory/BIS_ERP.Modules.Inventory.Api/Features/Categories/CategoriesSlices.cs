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

namespace BIS_ERP.Modules.Inventory.Api.Features.Categories;

public record CreateCategoryCommand(string Name, string Description, Guid? ParentCategoryId) : IRequest<Result<Guid>>;
public record GetCategoriesQuery() : IRequest<Result<List<Category>>>;

public class CategoryHandlers : 
    IRequestHandler<CreateCategoryCommand, Result<Guid>>,
    IRequestHandler<GetCategoriesQuery, Result<List<Category>>>
{
    private readonly InventoryDbContext _context;

    public CategoryHandlers(InventoryDbContext context)
    {
        _context = context;
    }

    public async Task<Result<Guid>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            ParentCategoryId = request.ParentCategoryId
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);
        return Result<Guid>.Success(category.Id);
    }

    public async Task<Result<List<Category>>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _context.Categories.ToListAsync(cancellationToken);
        return Result<List<Category>>.Success(categories);
    }
}

[ApiController]
[Route("api/inventory/categories")]
public class CategoriesController : ControllerBase
{
    private readonly IMediator _mediator;
    public CategoriesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<ActionResult<Result<Guid>>> Create(CreateCategoryCommand command) => await _mediator.Send(command);

    [HttpGet]
    public async Task<ActionResult<Result<List<Category>>>> GetAll() => Ok(await _mediator.Send(new GetCategoriesQuery()));
}
