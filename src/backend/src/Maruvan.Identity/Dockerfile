FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
RUN addgroup --system --gid 1001 appgroup && \
    adduser --system --uid 1001 --ingroup appgroup appuser

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files for layer caching
COPY ["src/Maruvan.Identity/Maruvan.Identity.csproj", "src/Maruvan.Identity/"]
COPY ["src/Maruvan.SharedKernel/Maruvan.SharedKernel.csproj", "src/Maruvan.SharedKernel/"]

RUN dotnet restore "src/Maruvan.Identity/Maruvan.Identity.csproj"

# Copy all source
COPY src/ src/
WORKDIR "/src/src/Maruvan.Identity"
RUN dotnet build "Maruvan.Identity.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Maruvan.Identity.csproj" -c Release -o /app/publish \
    /p:UseAppHost=false \
    /p:PublishReadyToRun=true

FROM base AS final
WORKDIR /app

# Security: run as non-root
USER appuser

COPY --from=publish /app/publish .

HEALTHCHECK --interval=30s --timeout=5s --start-period=10s --retries=3 \
    CMD curl -f http://localhost:8080/health/live || exit 1

ENTRYPOINT ["dotnet", "Maruvan.Identity.dll"]
