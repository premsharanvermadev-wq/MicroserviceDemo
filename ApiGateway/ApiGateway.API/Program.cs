using BuildingBlocks.Common;

var builder = WebApplication.CreateBuilder(args);
EnvInitializer.LoadEnv();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 1. Add YARP services reading from appsettings.json
builder.Services.AddReverseProxy()
    .LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 2. Map YARP endpoints
app.MapReverseProxy();

app.Run();