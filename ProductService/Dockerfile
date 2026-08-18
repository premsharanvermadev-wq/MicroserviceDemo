FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ProductService.Domain/*.csproj ProductService.Domain/
COPY ProductService.Application/*.csproj ProductService.Application/
COPY ProductService.Infrastructure/*.csproj ProductService.Infrastructure/
COPY ProductService.API/*.csproj ProductService.API/
RUN dotnet restore ProductService.API/ProductService.API.csproj -s https://api.nuget.org/v3/index.json
COPY . .
WORKDIR /src/ProductService.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ProductService.API.dll"]
