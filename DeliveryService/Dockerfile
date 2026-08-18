FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY DeliveryService.Domain/*.csproj DeliveryService.Domain/
COPY DeliveryService.Application/*.csproj DeliveryService.Application/
COPY DeliveryService.Infrastructure/*.csproj DeliveryService.Infrastructure/
COPY DeliveryService.API/*.csproj DeliveryService.API/
RUN dotnet restore DeliveryService.API/DeliveryService.API.csproj -s https://api.nuget.org/v3/index.json
COPY . .
WORKDIR /src/DeliveryService.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DeliveryService.API.dll"]
