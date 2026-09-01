FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files for cache optimization
COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["DeliveryService/DeliveryService.Domain/*.csproj", "DeliveryService/DeliveryService.Domain/"]
COPY ["DeliveryService/DeliveryService.Application/*.csproj", "DeliveryService/DeliveryService.Application/"]
COPY ["DeliveryService/DeliveryService.Infrastructure/*.csproj", "DeliveryService/DeliveryService.Infrastructure/"]
COPY ["DeliveryService/DeliveryService.API/*.csproj", "DeliveryService/DeliveryService.API/"]

# Restore dependencies
RUN dotnet restore "DeliveryService/DeliveryService.API/DeliveryService.API.csproj"

# Copy all source files
COPY . .

# Build and Publish
WORKDIR "/src/DeliveryService/DeliveryService.API"
RUN dotnet publish "DeliveryService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DeliveryService.API.dll"]
