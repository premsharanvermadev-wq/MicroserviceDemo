FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files for cache optimization
COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["ProductService/ProductService.Domain/*.csproj", "ProductService/ProductService.Domain/"]
COPY ["ProductService/ProductService.Application/*.csproj", "ProductService/ProductService.Application/"]
COPY ["ProductService/ProductService.Infrastructure/*.csproj", "ProductService/ProductService.Infrastructure/"]
COPY ["ProductService/ProductService.API/*.csproj", "ProductService/ProductService.API/"]

# Restore dependencies
RUN dotnet restore "ProductService/ProductService.API/ProductService.API.csproj"

# Copy all source files
COPY . .

# Build and Publish
WORKDIR "/src/ProductService/ProductService.API"
RUN dotnet publish "ProductService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProductService.API.dll"]
