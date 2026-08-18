FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY OrderService.Domain/*.csproj OrderService.Domain/
COPY OrderService.Application/*.csproj OrderService.Application/
COPY OrderService.Infrastructure/*.csproj OrderService.Infrastructure/
COPY OrderService.API/*.csproj OrderService.API/
RUN dotnet restore OrderService.API/OrderService.API.csproj -s https://api.nuget.org/v3/index.json
COPY . .
WORKDIR /src/OrderService.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "OrderService.API.dll"]
