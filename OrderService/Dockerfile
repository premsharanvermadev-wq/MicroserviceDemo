FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files for cache optimization
COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["OrderService/OrderService.Domain/*.csproj", "OrderService/OrderService.Domain/"]
COPY ["OrderService/OrderService.Application/*.csproj", "OrderService/OrderService.Application/"]
COPY ["OrderService/OrderService.Infrastructure/*.csproj", "OrderService/OrderService.Infrastructure/"]
COPY ["OrderService/OrderService.API/*.csproj", "OrderService/OrderService.API/"]

# Restore dependencies
RUN dotnet restore "OrderService/OrderService.API/OrderService.API.csproj"

# Copy all source files
COPY . .

# Build and Publish
WORKDIR "/src/OrderService/OrderService.API"
RUN dotnet publish "OrderService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrderService.API.dll"]
