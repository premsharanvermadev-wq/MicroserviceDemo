FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj files for cache optimization
COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["UserService/UserService.Domain/*.csproj", "UserService/UserService.Domain/"]
COPY ["UserService/UserService.Application/*.csproj", "UserService/UserService.Application/"]
COPY ["UserService/UserService.Infrastructure/*.csproj", "UserService/UserService.Infrastructure/"]
COPY ["UserService/UserService.API/*.csproj", "UserService/UserService.API/"]

# Restore dependencies
RUN dotnet restore "UserService/UserService.API/UserService.API.csproj"

# Copy all source files
COPY . .

# Build and Publish
WORKDIR "/src/UserService/UserService.API"
RUN dotnet publish "UserService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "UserService.API.dll"]
