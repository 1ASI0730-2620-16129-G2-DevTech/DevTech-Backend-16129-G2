using Cortex.Mediator.DependencyInjection;
using DevTech.CustomerManagement.Application.CommandServices;
using DevTech.CustomerManagement.Application.Internal.CommandServices;
using DevTech.CustomerManagement.Application.Internal.QueryServices;
using DevTech.CustomerManagement.Application.QueryServices;
using DevTech.CustomerManagement.Domain.Repositories;
using DevTech.CustomerManagement.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using DevTech.LaundryOperations.Application.CommandServices;
using DevTech.LaundryOperations.Application.Internal.CommandServices;
using DevTech.LaundryOperations.Domain.Repositories;
using DevTech.LaundryOperations.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using DevTech.Shared.Domain.Repositories;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Interceptors;
using DevTech.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

using CustomerSeed = DevTech.CustomerManagement.Infrastructure.Persistence.EntityFrameworkCore.Configuration.DevelopmentSeed;
using LaundrySeed = DevTech.LaundryOperations.Infrastructure.Persistence.EntityFrameworkCore.Configuration.DevelopmentSeed;

var builder = WebApplication.CreateBuilder(args);

// Web API
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Shared
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Connection string 'DefaultConnection' was not found.");

builder.Services.AddCortexMediator([typeof(Program)]);
builder.Services.AddScoped<DispatchDomainEventsInterceptor>();

builder.Services.AddDbContext<AppDbContext>((provider, options) =>
    options.UseMySQL(connectionString)
        .AddInterceptors(provider.GetRequiredService<DispatchDomainEventsInterceptor>()));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Laundry Operations
builder.Services.AddScoped<ILaundryOrderRepository, LaundryOrderRepository>();
builder.Services.AddScoped<ILaundryResourceRepository, LaundryResourceRepository>();
builder.Services.AddScoped<IWashingCycleRepository, WashingCycleRepository>();

builder.Services.AddScoped<ILaundryOrderCommandService, LaundryOrderCommandService>();
builder.Services.AddScoped<ILaundryResourceCommandService, LaundryResourceCommandService>();

// Customer Management
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerCommandService, CustomerCommandService>();
builder.Services.AddScoped<ICustomerQueryService, CustomerQueryService>();

var app = builder.Build();

// Apply migrations and load development data
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await context.Database.MigrateAsync();

    if (app.Environment.IsDevelopment() && args.Contains("--init-db"))
    {
        await LaundrySeed.InitializeAsync(context);
        await CustomerSeed.InitializeAsync(context);
    }
}

// HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();