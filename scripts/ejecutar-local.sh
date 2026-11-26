#!/usr/bin/env bash
# Inicia ByteFix.Api, ClientesApi y GatewayApi con la misma configuración local.
set -euo pipefail

RAIZ="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$RAIZ"

if [[ ! -f .env ]]; then
  echo "Copia .env.example como .env y define las variables requeridas."
  exit 1
fi

set -a
# shellcheck disable=SC1091
. ./.env
set +a

: "${MSSQL_SA_PASSWORD:?Falta MSSQL_SA_PASSWORD en .env}"
: "${Jwt__Clave:?Falta Jwt__Clave en .env}"

export ConnectionStrings__ByteFixDB="Server=localhost,1433;Database=ByteFixDB;User Id=sa;Password=${MSSQL_SA_PASSWORD};TrustServerCertificate=True;Encrypt=False"

dotnet run --project ByteFix.Api --urls http://localhost:5068 &
pid_bytefix=$!
dotnet run --project ClientesApi --urls http://localhost:5101 &
pid_clientes=$!
dotnet run --project GatewayApi --urls http://localhost:5100 &
pid_gateway=$!

detener() {
  kill "$pid_bytefix" "$pid_clientes" "$pid_gateway" 2>/dev/null || true
}
trap detener EXIT INT TERM

wait
