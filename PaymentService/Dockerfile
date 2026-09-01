FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files for cache optimization
COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["PaymentService/PaymentService.Domain/*.csproj", "PaymentService/PaymentService.Domain/"]
COPY ["PaymentService/PaymentService.Application/*.csproj", "PaymentService/PaymentService.Application/"]
COPY ["PaymentService/PaymentService.Infrastructure/*.csproj", "PaymentService/PaymentService.Infrastructure/"]
COPY ["PaymentService/PaymentService.API/*.csproj", "PaymentService/PaymentService.API/"]

# Restore dependencies
RUN dotnet restore "PaymentService/PaymentService.API/PaymentService.API.csproj"

# Copy all source files
COPY . .

# Build and Publish
WORKDIR "/src/PaymentService/PaymentService.API"
RUN dotnet publish "PaymentService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PaymentService.API.dll"]
