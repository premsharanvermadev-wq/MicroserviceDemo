using NotificationService.Infrastructure.SharedDependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Register Infrastructure Services & MassTransit
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

app.MapControllers();

app.Run();