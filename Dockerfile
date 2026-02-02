# AtendeFlux - API .NET 8.0 | Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["AtendeFlux.sln", "AtendeFlux.sln"]
COPY ["src/AtendeFlux.API/AtendeFlux.API.csproj", "src/AtendeFlux.API/AtendeFlux.API.csproj"]
COPY ["src/AtendeFlux.Application/AtendeFlux.Application.csproj", "src/AtendeFlux.Application/AtendeFlux.Application.csproj"]
COPY ["src/AtendeFlux.Domain/AtendeFlux.Domain.csproj", "src/AtendeFlux.Domain/AtendeFlux.Domain.csproj"]
COPY ["src/AtendeFlux.Infrastructure/AtendeFlux.Infrastructure.csproj", "src/AtendeFlux.Infrastructure/AtendeFlux.Infrastructure.csproj"]

RUN dotnet restore "src/AtendeFlux.API/AtendeFlux.API.csproj"

COPY src/ src/
WORKDIR /src/src/AtendeFlux.API
RUN dotnet publish AtendeFlux.API.csproj -c Release -o /app/publish --no-restore

# AtendeFlux - API .NET 8.0 | Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends \
    curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=build /app/publish .

# Connection strings e Redis são injetados via env no docker-compose (ambiente Docker).
# Em execução local, appsettings.json usa localhost.
EXPOSE 8080
EXPOSE 8081

ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production

ENTRYPOINT ["dotnet", "AtendeFlux.API.dll"]
