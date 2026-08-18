FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY InventoryService.Domain/*.csproj InventoryService.Domain/
COPY InventoryService.Application/*.csproj InventoryService.Application/
COPY InventoryService.Infrastructure/*.csproj InventoryService.Infrastructure/
COPY InventoryService.API/*.csproj InventoryService.API/
RUN dotnet restore InventoryService.API/InventoryService.API.csproj -s https://api.nuget.org/v3/index.json
COPY . .
WORKDIR /src/InventoryService.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "InventoryService.API.dll"]
