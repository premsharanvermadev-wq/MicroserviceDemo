using BuildingBlocks.Common;
// Program entry point: configure builder, services, DbContext, middleware, and run.
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PaymentService.Infrastructure.Persistence.SqlServer;
using System;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);
EnvInitializer.LoadEnv();
// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<PaymentServiceDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PaymentService")));

// Build the app.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Minimal health endpoint that verifies DB connectivity (removed weather forecast related code).
app.MapGet("/health", async (PaymentServiceDbContext db) =>
{
    var canConnect = await db.Database.CanConnectAsync();
    return Results.Ok(new { DatabaseConnected = canConnect });
})
.WithName("Health")
.WithOpenApi();

app.Run();
