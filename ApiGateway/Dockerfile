FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["ApiGateway/ApiGateway.API/*.csproj", "ApiGateway/ApiGateway.API/"]

RUN dotnet restore "ApiGateway/ApiGateway.API/ApiGateway.API.csproj"

COPY . .

WORKDIR "/src/ApiGateway/ApiGateway.API"
RUN dotnet publish "ApiGateway.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.API.dll"]
