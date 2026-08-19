using BuildingBlocks.Common;
using BuildingBlocks.Common.Caching;
using BuildingBlocks.Common.Resilience;
using Microsoft.EntityFrameworkCore;
using userservice.infrastructure.persistence;
// Load .env from solution root directory
EnvInitializer.LoadEnv();
var builder = WebApplication.CreateBuilder(args);

// Reads ConnectionStrings__UserDb from .env
var connectionString = builder.Configuration.GetConnectionString("UserDb");

builder.Services.AddDbContext<UserServiceDbContext>(options =>
    options.UseNpgsql(connectionString));
// 1. Add Redis Distributed Cache
builder.Services.AddCustomRedisCache(builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379");

// 2. Add HttpClient with Polly Resilience Policies
builder.Services.AddHttpClient("ExternalCatalogService")
    .AddPolicyHandler(PollyPolicies.GetRetryPolicy())
    .AddPolicyHandler(PollyPolicies.GetCircuitBreakerPolicy());

// 3. Register Controllers and Middleware
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();