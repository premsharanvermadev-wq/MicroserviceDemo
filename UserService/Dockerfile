FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# 1. Copy project files for restore
COPY BuildingBlocks/BuildingBlocks.Common/*.csproj BuildingBlocks/BuildingBlocks.Common/
COPY UserService/UserService.Domain/*.csproj UserService/UserService.Domain/
COPY UserService/UserService.Application/*.csproj UserService/UserService.Application/
COPY UserService/UserService.Infrastructure/*.csproj UserService/UserService.Infrastructure/
COPY UserService/UserService.API/*.csproj UserService/UserService.API/

# 2. Restore packages
RUN dotnet restore UserService/UserService.API/UserService.API.csproj -s https://api.nuget.org/v3/index.json

# 3. Copy full source code
COPY BuildingBlocks/ BuildingBlocks/
COPY UserService/ UserService/

# 4. Build and Publish
WORKDIR /src/UserService/UserService.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UserService.API.dll"]