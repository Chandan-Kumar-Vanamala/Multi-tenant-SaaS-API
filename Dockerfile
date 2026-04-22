# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY SaaSPlatform.sln ./
COPY src/SaaSPlatform.Domain/SaaSPlatform.Domain.csproj src/SaaSPlatform.Domain/
COPY src/SaaSPlatform.Application/SaaSPlatform.Application.csproj src/SaaSPlatform.Application/
COPY src/SaaSPlatform.Infrastructure/SaaSPlatform.Infrastructure.csproj src/SaaSPlatform.Infrastructure/
COPY src/SaaSPlatform.API/SaaSPlatform.API.csproj src/SaaSPlatform.API/
COPY tests/SaaSPlatform.Tests/SaaSPlatform.Tests.csproj tests/SaaSPlatform.Tests/

RUN dotnet restore SaaSPlatform.sln

# Copy everything else and build
COPY . .
RUN dotnet publish src/SaaSPlatform.API/SaaSPlatform.API.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "SaaSPlatform.API.dll"]
