#!/usr/bin/env bash
set -euo pipefail

SA_PASSWORD="${MSSQL_SA_PASSWORD:?MSSQL_SA_PASSWORD is required}"
DB_HOST="${DB_HOST:-sqlserver}"
DB_NAME="${DB_NAME:-RealEstateTests}"
SQLCMD="/opt/mssql-tools18/bin/sqlcmd"

echo "Waiting for SQL Server at ${DB_HOST}..."
for attempt in $(seq 1 60); do
  if "${SQLCMD}" -S "${DB_HOST}" -U sa -P "${SA_PASSWORD}" -C -Q "SELECT 1" >/dev/null 2>&1; then
    break
  fi
  if [[ "${attempt}" -eq 60 ]]; then
    echo "SQL Server did not become ready in time."
    exit 1
  fi
  sleep 2
done

existing="$("${SQLCMD}" -S "${DB_HOST}" -U sa -P "${SA_PASSWORD}" -C -h -1 -W -b -Q \
  "SET NOCOUNT ON; SELECT CASE WHEN DB_ID(N'${DB_NAME}') IS NULL THEN 0 ELSE 1 END;")"

if [[ "$(echo "${existing}" | tr -d '[:space:]')" == "1" ]]; then
  echo "Database ${DB_NAME} already exists; skipping schema and seed."
  exit 0
fi

echo "Creating database ${DB_NAME} from baseline schema..."
"${SQLCMD}" -S "${DB_HOST}" -U sa -P "${SA_PASSWORD}" -C -b \
  -i /scripts/000_baseline_schema.sql -v "DatabaseName=${DB_NAME}"

echo "Seeding demo data..."
"${SQLCMD}" -S "${DB_HOST}" -U sa -P "${SA_PASSWORD}" -C -d "${DB_NAME}" -b \
  -i /scripts/seed.sql -v "TestDatabase=${DB_NAME}"

echo "Database ${DB_NAME} is ready."
