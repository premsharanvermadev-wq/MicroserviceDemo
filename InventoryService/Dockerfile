FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files for cache optimization
COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["InventoryService/InventoryService.Domain/*.csproj", "InventoryService/InventoryService.Domain/"]
COPY ["InventoryService/InventoryService.Application/*.csproj", "InventoryService/InventoryService.Application/"]
COPY ["InventoryService/InventoryService.Infrastructure/*.csproj", "InventoryService/InventoryService.Infrastructure/"]
COPY ["InventoryService/InventoryService.API/*.csproj", "InventoryService/InventoryService.API/"]

# Restore dependencies
RUN dotnet restore "InventoryService/InventoryService.API/InventoryService.API.csproj"

# Copy all source files
COPY . .

# Build and Publish
WORKDIR "/src/InventoryService/InventoryService.API"
RUN dotnet publish "InventoryService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "InventoryService.API.dll"]
