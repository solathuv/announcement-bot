FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/AnnouncementBot.Domain/AnnouncementBot.Domain.csproj src/AnnouncementBot.Domain/
COPY src/AnnouncementBot.Application/AnnouncementBot.Application.csproj src/AnnouncementBot.Application/
COPY src/AnnouncementBot.Infrastructure/AnnouncementBot.Infrastructure.csproj src/AnnouncementBot.Infrastructure/
COPY src/AnnouncementBot.Presentation/AnnouncementBot.Presentation.csproj src/AnnouncementBot.Presentation/
RUN dotnet restore src/AnnouncementBot.Presentation/AnnouncementBot.Presentation.csproj

COPY src/ src/
RUN dotnet publish src/AnnouncementBot.Presentation/AnnouncementBot.Presentation.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    -p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "AnnouncementBot.Presentation.dll"]

# Мигратор дополнительно умеет выполнять SQL-скрипт роли приложения через psql
FROM runtime AS migrator
USER root
RUN apt-get update \
    && apt-get install -y --no-install-recommends postgresql-client \
    && rm -rf /var/lib/apt/lists/*
COPY db/ /db/
COPY src/migrate.sh /usr/local/bin/migrate.sh
RUN chmod +x /usr/local/bin/migrate.sh
USER app
ENTRYPOINT ["/usr/local/bin/migrate.sh"]
