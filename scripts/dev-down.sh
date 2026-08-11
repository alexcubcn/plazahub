#!/usr/bin/env bash
# Para el stack local levantado por dev-up.sh (API, Angular, Postgres).
set -uo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DEV_DIR="$ROOT_DIR/.dev"

stop_pidfile() {
  local pidfile="$1" name="$2"
  if [ -f "$pidfile" ]; then
    local pid
    pid="$(cat "$pidfile")"
    if kill -0 "$pid" 2>/dev/null; then
      kill "$pid" 2>/dev/null
      echo "$name detenido (PID $pid)."
    fi
    rm -f "$pidfile"
  fi
}

stop_pidfile "$DEV_DIR/api.pid" "API .NET"
stop_pidfile "$DEV_DIR/ng.pid" "Angular"

# Red de seguridad por si algún PID quedó desincronizado del puerto real.
lsof -ti:5001 2>/dev/null | xargs -r kill 2>/dev/null
lsof -ti:4200 2>/dev/null | xargs -r kill 2>/dev/null

cd "$ROOT_DIR" && docker compose down 2>&1

echo "Stack parado. Datos de Postgres conservados en el volumen (usa 'docker compose down -v' para borrarlos)."
