#!/usr/bin/env bash
# Levanta el stack local completo (Postgres, API .NET, Angular) y verifica que responde.
# Uso:
#   scripts/dev-up.sh          -> levanta todo y lo deja corriendo para pruebas manuales
#   scripts/dev-up.sh --once   -> levanta, verifica, y para todo al final (modo CI/smoke test)
set -uo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DEV_DIR="$ROOT_DIR/.dev"
LOG_DIR="$DEV_DIR/logs"
API_PORT=5001
WEB_PORT=4200
API_URL="http://localhost:$API_PORT"
WEB_URL="http://localhost:$WEB_PORT"
ONCE=false
[ "${1:-}" = "--once" ] && ONCE=true

mkdir -p "$LOG_DIR"
export PATH="$PATH:$HOME/.dotnet/tools"

fail() { echo "FAIL: $1"; exit 1; }

is_alive() {
  local pidfile="$1"
  [ -f "$pidfile" ] && kill -0 "$(cat "$pidfile")" 2>/dev/null
}

wait_for_http() {
  local url="$1" timeout="$2" waited=0
  while ! curl -s -o /dev/null "$url"; do
    sleep 1
    waited=$((waited + 1))
    [ "$waited" -ge "$timeout" ] && return 1
  done
  return 0
}

echo "== 1/5 Postgres (docker compose) =="
cd "$ROOT_DIR" && docker compose up -d || fail "docker compose up falló"
waited=0
until [ "$(docker inspect --format='{{.State.Health.Status}}' parkinghub_postgres 2>/dev/null)" = "healthy" ]; do
  sleep 1
  waited=$((waited + 1))
  [ "$waited" -ge 30 ] && fail "Postgres no llegó a healthy en 30s"
done
echo "Postgres healthy."

echo "== 2/5 Migraciones EF Core =="
dotnet ef database update \
  --project "$ROOT_DIR/src/ParkingHub.Infrastructure" \
  --startup-project "$ROOT_DIR/src/ParkingHub.Api" \
  >> "$LOG_DIR/ef-migrations.log" 2>&1 || fail "dotnet ef database update falló (ver $LOG_DIR/ef-migrations.log)"
echo "Migraciones aplicadas."

echo "== 3/5 API .NET =="
if is_alive "$DEV_DIR/api.pid"; then
  echo "API ya corriendo (PID $(cat "$DEV_DIR/api.pid"))."
else
  cd "$ROOT_DIR" && nohup dotnet run --project src/ParkingHub.Api > "$LOG_DIR/api.log" 2>&1 &
  echo $! > "$DEV_DIR/api.pid"
fi
wait_for_http "$API_URL/swagger/index.html" 40 || fail "API no respondió en $API_URL tras 40s (ver $LOG_DIR/api.log)"
echo "API arriba en $API_URL"

echo "== 4/5 Angular =="
if [ ! -d "$ROOT_DIR/plazahub-web/node_modules" ]; then
  echo "node_modules ausente, instalando dependencias..."
  (cd "$ROOT_DIR/plazahub-web" && npm install >> "$LOG_DIR/npm-install.log" 2>&1) || fail "npm install falló (ver $LOG_DIR/npm-install.log)"
fi
if is_alive "$DEV_DIR/ng.pid"; then
  echo "Angular ya corriendo (PID $(cat "$DEV_DIR/ng.pid"))."
else
  cd "$ROOT_DIR/plazahub-web"
  nohup npx ng serve > "$LOG_DIR/ng.log" 2>&1 &
  cd "$ROOT_DIR"
  # npx delega a un proceso hijo (ng real); capturamos el PID que escucha el puerto una vez arriba.
fi
wait_for_http "$WEB_URL/" 60 || fail "Angular no respondió en $WEB_URL tras 60s (ver $LOG_DIR/ng.log)"
lsof -ti:$WEB_PORT | head -1 > "$DEV_DIR/ng.pid" 2>/dev/null
echo "Angular arriba en $WEB_URL"

echo "== 5/5 Smoke tests =="
SUPERADMIN_EMAIL="${SUPERADMIN_EMAIL:-superadmin@parkinghub.com}"
SUPERADMIN_PASSWORD="${SUPERADMIN_PASSWORD:-SuperAdmin123!}"
SWAGGER_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$API_URL/swagger/index.html")
LOGIN_CODE=$(curl -s -o /dev/null -w "%{http_code}" -X POST "$API_URL/api/v1/auth/login" \
  -H "Content-Type: application/json" \
  -d "{\"email\":\"$SUPERADMIN_EMAIL\",\"password\":\"$SUPERADMIN_PASSWORD\"}")
WEB_CODE=$(curl -s -o /dev/null -w "%{http_code}" "$WEB_URL/auth/login")

echo "  Swagger:     HTTP $SWAGGER_CODE"
echo "  Login API:   HTTP $LOGIN_CODE"
echo "  Angular:     HTTP $WEB_CODE"

STATUS_OK=true
[ "$SWAGGER_CODE" = "200" ] || STATUS_OK=false
[ "$LOGIN_CODE" = "200" ] || STATUS_OK=false
[ "$WEB_CODE" = "200" ] || STATUS_OK=false

if [ "$STATUS_OK" = true ]; then
  echo ""
  echo "Stack levantado correctamente."
else
  echo ""
  echo "Alguna verificación falló. Revisa los logs en $LOG_DIR/"
fi

if [ "$ONCE" = true ]; then
  echo "Modo --once: parando servicios..."
  "$ROOT_DIR/scripts/dev-down.sh"
  [ "$STATUS_OK" = true ] || exit 1
else
  echo "Servicios corriendo para pruebas manuales:"
  echo "  API:     $API_URL (swagger: $API_URL/swagger)"
  echo "  Angular: $WEB_URL"
  echo "  Logs:    $LOG_DIR/"
  echo "  Parar:   scripts/dev-down.sh"
fi
