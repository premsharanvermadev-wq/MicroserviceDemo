FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY ["BuildingBlocks/BuildingBlocks.Common/*.csproj", "BuildingBlocks/BuildingBlocks.Common/"]
COPY ["NotificationService/NotificationService.Domain/*.csproj", "NotificationService/NotificationService.Domain/"]
COPY ["NotificationService/NotificationService.Application/*.csproj", "NotificationService/NotificationService.Application/"]
COPY ["NotificationService/NotificationService.Infrastructure/*.csproj", "NotificationService/NotificationService.Infrastructure/"]
COPY ["NotificationService/NotificationService.API/*.csproj", "NotificationService/NotificationService.API/"]

RUN dotnet restore "NotificationService/NotificationService.API/NotificationService.API.csproj"

COPY . .

WORKDIR "/src/NotificationService/NotificationService.API"
RUN dotnet publish "NotificationService.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NotificationService.API.dll"]
