FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY PaymentService.Domain/*.csproj PaymentService.Domain/
COPY PaymentService.Application/*.csproj PaymentService.Application/
COPY PaymentService.Infrastructure/*.csproj PaymentService.Infrastructure/
COPY PaymentService.API/*.csproj PaymentService.API/
RUN dotnet restore PaymentService.API/PaymentService.API.csproj -s https://api.nuget.org/v3/index.json
COPY . .
WORKDIR /src/PaymentService.API
RUN dotnet build -c Release -o /app/build
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "PaymentService.API.dll"]
