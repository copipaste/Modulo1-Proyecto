# ─────────────────────────────────────────────────────────────────
# ETAPA 1: Build
# Usa el SDK completo solo para compilar y publicar
# ─────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copiar el archivo de proyecto y restaurar dependencias (cacheado por Docker)
COPY ["API-diplomado.csproj", "./"]
RUN dotnet restore "API-diplomado.csproj"

# Copiar el resto del código fuente
COPY . .

# Publicar en modo Release
RUN dotnet publish "API-diplomado.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore

# ─────────────────────────────────────────────────────────────────
# ETAPA 2: Runtime
# Imagen mínima, solo contiene lo necesario para ejecutar la API
# ─────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Puerto en el que escucha ASP.NET Core dentro del contenedor
EXPOSE 8080

# Copiar los artefactos publicados desde la etapa de build
COPY --from=build /app/publish .

# Comando de inicio de la aplicación
ENTRYPOINT ["dotnet", "API-diplomado.dll"]
