#!/bin/sh
set -eu

: "${DB_APP_PASSWORD:?DB_APP_PASSWORD is required}"
: "${DB_USER:?DB_USER is required}"
: "${DB_NAME:?DB_NAME is required}"

# Npgsql принимает SslMode в PascalCase, libpq/psql — только в нижнем регистре
PGSSLMODE=$(printf '%s' "${PGSSLMODE:-prefer}" | tr '[:upper:]' '[:lower:]')
case "$PGSSLMODE" in
    verifyca) PGSSLMODE=verify-ca ;;
    verifyfull) PGSSLMODE=verify-full ;;
esac
export PGSSLMODE

# Идемпотентно создаёт/обновляет роль приложения и выдаёт ей DML-права
psql -v ON_ERROR_STOP=1 -f /db/init/01-app-role.sql

exec dotnet AnnouncementBot.Presentation.dll --migrate
