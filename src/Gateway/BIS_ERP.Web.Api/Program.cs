using BIS_ERP.Modules.Identity.Api;
using BIS_ERP.Modules.Inventory.Api;
using BIS_ERP.Modules.Finance.Api;
using BIS_ERP.Modules.Sales.Api;
using BIS_ERP.Modules.Purchasing.Api;
using BIS_ERP.Modules.HR.Api;
using BIS_ERP.Modules.Payroll.Api;
using BIS_ERP.Modules.POS.Api;
using BIS_ERP.Modules.Manufacturing.Api;
using Serilog;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers()
    .AddApplicationPart(typeof(IdentityModuleExtensions).Assembly)
    .AddApplicationPart(typeof(InventoryModuleExtensions).Assembly)
    .AddApplicationPart(typeof(FinanceModuleExtensions).Assembly)
    .AddApplicationPart(typeof(SalesModuleExtensions).Assembly)
    .AddApplicationPart(typeof(PurchasingModuleExtensions).Assembly)
    .AddApplicationPart(typeof(HRModuleExtensions).Assembly)
    .AddApplicationPart(typeof(PayrollModuleExtensions).Assembly)
    .AddApplicationPart(typeof(POSModuleExtensions).Assembly)
    .AddApplicationPart(typeof(ManufacturingModuleExtensions).Assembly)
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(InventoryModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(FinanceModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(SalesModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(PurchasingModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(HRModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(PayrollModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(POSModuleExtensions).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(ManufacturingModuleExtensions).Assembly);
});

// Register Modules
builder.Services.AddIdentityModule(builder.Configuration);
builder.Services.AddInventoryModule(builder.Configuration);
builder.Services.AddFinanceModule(builder.Configuration);
builder.Services.AddSalesModule(builder.Configuration);
builder.Services.AddPurchasingModule(builder.Configuration);
builder.Services.AddHRModule(builder.Configuration);
builder.Services.AddPayrollModule(builder.Configuration);
builder.Services.AddPOSModule(builder.Configuration);
builder.Services.AddManufacturingModule(builder.Configuration);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    // Configure rate limiting policies
});

var app = builder.Build();

app.UseCors("AllowAngular");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<BIS_ERP.Shared.Infrastructure.Middleware.ExceptionMiddleware>();

app.Use(async (context, next) =>
{
    context.Response.Headers.Append("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Append("X-Frame-Options", "DENY");
    context.Response.Headers.Append("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Append("Referrer-Policy", "strict-origin-when-cross-origin");
    await next();
});

app.UseHttpsRedirection();

app.UseSerilogRequestLogging();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<BIS_ERP.Modules.Identity.Infrastructure.Persistence.IdentityDbContext>();
        var userManager = services.GetRequiredService<UserManager<BIS_ERP.Modules.Identity.Domain.AppUser>>();
        var roleManager = services.GetRequiredService<RoleManager<BIS_ERP.Modules.Identity.Domain.AppRole>>();
        await BIS_ERP.Modules.Identity.Infrastructure.Persistence.DbInitializer.SeedAsync(context, userManager, roleManager);
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while seeding the database.");
    }
}

app.Run();
