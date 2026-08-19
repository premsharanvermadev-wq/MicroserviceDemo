using BuildingBlocks.Common;
using BuildingBlocks.Common.Caching;
using BuildingBlocks.Common.Resilience;
using UserService.Application;
using UserService.Application.ServiceDependencyInjection;
using UserService.Infrastructure.RepositoryDependencyInjection;

EnvInitializer.LoadEnv();
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.Services.AddCustomRedisCache(builder.Configuration.GetConnectionString("Redis") ?? "localhost:6379");

builder.Services.AddHttpClient("ExternalCatalogService")
    .AddPolicyHandler(PollyPolicies.GetRetryPolicy())
    .AddPolicyHandler(PollyPolicies.GetCircuitBreakerPolicy());

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();