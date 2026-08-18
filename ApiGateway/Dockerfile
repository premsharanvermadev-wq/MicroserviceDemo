FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ApiGateway.API/*.csproj ApiGateway.API/
RUN dotnet restore ApiGateway.API/ApiGateway.API.csproj -s https://api.nuget.org/v3/index.json
COPY . .
WORKDIR /src/ApiGateway.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ApiGateway.API.dll"]
