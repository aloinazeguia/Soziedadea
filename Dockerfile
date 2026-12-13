# syntax=docker/dockerfile:1
# ============================================================
#  AppTpv — Zerbitzariaren irudia
#
#  Gaur egun SQLite erabiltzen du (/app/data/tpv.db bolumenean).
#  Etorkizunean PostgreSQL erabiltzeko, ikus docs/DOCKER_POSTGRES.md.
#
#  Eraiki:   docker build -t apptpv-zerbitzaria .
#  Exekutatu: docker run --rm -p 5001:5001 -v apptpv-data:/app/data apptpv-zerbitzaria
# ============================================================

# ---------- 1. etapa: konpilazioa ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Mendekotasunak lehenago berreskuratu, Docker cache-a aprobetxatzeko.
COPY AppTpv/ZerbitzariaTPV/ZerbitzariaTPV.csproj AppTpv/ZerbitzariaTPV/
RUN dotnet restore AppTpv/ZerbitzariaTPV/ZerbitzariaTPV.csproj

# Iturburu-kodea eta eskema kopiatu.
COPY AppTpv/ZerbitzariaTPV/ AppTpv/ZerbitzariaTPV/

RUN dotnet publish AppTpv/ZerbitzariaTPV/ZerbitzariaTPV.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false

# ---------- 2. etapa: exekuzioa ----------
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final
WORKDIR /app

ENV DOTNET_NOLOGO=1 \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_SKIP_FIRST_TIME_EXPERIENCE=1 \
    DOTNET_EnableDiagnostics=0

# Argitaratutako fitxategiak. Datuak/Eskema.sql barne dago.
COPY --from=build /app/publish ./

# SQLite fitxategiaren karpeta: bolumen baten bidez iraunarazten da.
RUN mkdir -p /app/data && chown -R app:app /app

# .NET 8+ irudiek "app" erabiltzaile ez-root-a daukate.
USER app

EXPOSE 5001
VOLUME ["/app/data"]

ENTRYPOINT ["dotnet", "ZerbitzariaTPV.dll"]
