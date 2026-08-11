---
name: dev-up
description: Levanta el stack local completo de PlazaHub (Postgres, API .NET, Angular) y verifica que responde. Usa cuando el usuario quiera probar el proyecto en local, hacer una prueba de arranque, o verificar que todo levanta tras cambios.
---

Ejecuta `scripts/dev-up.sh` desde la raíz del repo y reporta el resultado.

## Pasos

1. Ejecuta:
   ```bash
   ./scripts/dev-up.sh
   ```
   Si el usuario pide explícitamente un modo "solo verificar" o "smoke test" que no deje nada corriendo, usa en su lugar:
   ```bash
   ./scripts/dev-up.sh --once
   ```

2. El script hace, en orden: `docker compose up -d` (Postgres) → espera healthy → `dotnet ef database update` → arranca la API .NET en background (puerto 5001) → `npm install` si falta `node_modules` → arranca `ng serve` en background (puerto 4200) → smoke tests con `curl` (swagger, login con el superadmin de seed, página de login de Angular).

3. Lee la salida del script tal cual y repórtala al usuario de forma resumida: qué pasos fueron bien, cuál falló (si alguno), y qué log revisar (`.dev/logs/`). No inventes resultados — si el script falla, cita el mensaje `FAIL:` que imprime y el path del log indicado.

4. Si todo va bien y no se usó `--once`, recuerda al usuario que los servicios quedan corriendo para pruebas manuales en `http://localhost:4200` (Angular) y `http://localhost:5001/swagger` (API), y que para pararlos existe `/dev-down` (o `scripts/dev-down.sh`).

## Notas

- Las credenciales del superadmin de seed son `superadmin@plazahub.com` / `SuperAdmin123!` (configurables vía env vars `SUPERADMIN_EMAIL` / `SUPERADMIN_PASSWORD` si el seed cambia).
- El script es idempotente: si detecta que API o Angular ya están corriendo (vía `.dev/*.pid`), no los vuelve a lanzar, solo verifica que respondan.
- No hace falta pedir confirmación para ejecutar este script — es una operación local, reversible y sin efectos fuera de la máquina del usuario.
