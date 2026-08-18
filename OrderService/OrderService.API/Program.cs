using BuildingBlocks.Common;
using OrderService.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
EnvInitializer.LoadEnv();
// Register controllers & OpenAPI / Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Infrastructure (SQL EF Core DbContext)
builder.Services.AddInfrastructureServices(builder.Configuration);

// Build the application
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Map controller routes
app.MapControllers();

app.Run();
