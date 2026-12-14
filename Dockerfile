# Imagen base de ejecución .NET 8 ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080

# Imagen SDK para compilar y publicar
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["EcoRAEE-UAC.csproj", "."]
RUN dotnet restore "./EcoRAEE-UAC.csproj"
COPY . .
RUN dotnet build "./EcoRAEE-UAC.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./EcoRAEE-UAC.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Imagen final compatible con el puerto dinámico ($PORT) de Render / Railway / Cloud
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080} dotnet EcoRAEE-UAC.dll"]
