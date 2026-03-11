#!/bin/bash
# Attende che SQL Server sia pronto, poi esegue lo script di inizializzazione

set -e

echo "Attesa avvio SQL Server..."
for i in {1..30}; do
  if /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -No -Q "SELECT 1" &>/dev/null; then
    echo "SQL Server pronto."
    break
  fi
  echo "  Tentativo $i/30..."
  sleep 2
done

echo "Esecuzione script schema..."
/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -No -i /scripts/001_InitialSchema.sql

echo "Inizializzazione database completata."
