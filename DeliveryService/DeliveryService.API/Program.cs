using BuildingBlocks.Common;
using DeliveryService.Infrastructure.Persistence.MySql;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

EnvInitializer.LoadEnv();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DeliveryDb");

builder.Services.AddDbContext<DeliveryServiceDBContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.Run();
