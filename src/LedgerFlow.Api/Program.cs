using LedgerFlow.Api.Endpoints;
using LedgerFlow.Application.Orders;
using LedgerFlow.Application.Wallets;
using LedgerFlow.Infrastructure;
using LedgerFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<CreateOrderCommandHandler>();
builder.Services.AddScoped<PayOrderCommandHandler>();
builder.Services.AddScoped<GetOrderQueryHandler>();
builder.Services.AddScoped<CreditWalletCommandHandler>();
builder.Services.AddScoped<GetWalletQueryHandler>();
builder.Services.AddScoped<GetAuditLogQueryHandler>();

builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "LedgerFlow.Api", time = DateTime.UtcNow }));

app.MapOrderEndpoints();
app.MapWalletEndpoints();
app.MapAuditEndpoints();

app.Run();
