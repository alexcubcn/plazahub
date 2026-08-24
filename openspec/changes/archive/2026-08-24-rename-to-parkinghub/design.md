# Design: rename-to-parkinghub

## Context

La solución tiene 5 proyectos .NET con namespace raíz `PlazaHub.*`, un frontend Angular en `plazahub-web/`, y referencias al nombre en configuración, scripts y UI. El rename es un refactor de alcance horizontal que toca todos los proyectos pero no cambia ningún comportamiento.

Estado actual:
- Namespaces: `PlazaHub.Api`, `PlazaHub.Domain`, `PlazaHub.Application`, `PlazaHub.Infrastructure`, `PlazaHub.SharedKernel`
- Solución: `PlazaHub.sln` con 5 `.csproj`
- Frontend: directorio `plazahub-web/`, `name: "plazahub-web"` en `package.json`
- localStorage key: `plazahub_access_token`
- JWT: issuer `"plazahub"`, audience `"plazahub-clients"`
- Seed superadmin: `superadmin@plazahub.com`

## Goals / Non-Goals

**Goals:**
- Reemplazar todas las ocurrencias de `PlazaHub` / `plazahub` por `ParkingHub` / `parkinghub` en código, configuración, scripts y UI.
- Mantener la solución compilando y todos los tests en verde tras el rename.
- Mantener CLAUDE.md actualizado para que futuras sesiones arranquen con el nombre correcto.

**Non-Goals:**
- Renombrar variables CSS `--ph-*` (abreviación interna, sin impacto visible).
- Renombrar nombres de tablas de base de datos ni migraciones existentes (EF Core los gestiona por anotaciones, no por namespace).
- Reescribir specs archivadas (son registro histórico).
- Cambiar rutas de API `/api/v1/...` (no contienen el nombre de la plataforma).
- Renombrar el directorio físico `plazahub-web/` en el sistema de ficheros (evita invalidar `.gitignore`, scripts y referencias internas; solo se actualiza el `name` en `package.json`/`angular.json`).

## Decisions

### 1. Rename en batch con `sed` recursivo, verificado con `grep`
**Decisión**: usar `sed -i` recursivo sobre los directorios `src/` y `plazahub-web/src/` para sustituir `PlazaHub` → `ParkingHub` y `plazahub` → `parkinghub` en el contenido de los ficheros, luego renombrar los ficheros y directorios que incluyan el nombre.

**Alternativa considerada**: rename manual fichero a fichero — descartado por el volumen (>100 ficheros afectados) y el riesgo de omisiones.

**Rationale**: `sed` con expresión regular case-sensitive garantiza consistencia. La verificación posterior con `grep -r "PlazaHub\|plazahub"` confirma que no queda ninguna ocurrencia.

### 2. No renombrar el directorio `plazahub-web/`
**Decisión**: mantener el directorio físico como `plazahub-web/` y solo actualizar la clave `name` en `package.json` y el `projectType`/`root` en `angular.json`.

**Rationale**: renombrar el directorio requeriría actualizar `CLAUDE.md`, los scripts `dev-up.sh`/`dev-down.sh`, el `docker-compose.yml` y cualquier ruta hardcodeada. El valor funcional es nulo (el directorio es opaco para el usuario final) y el riesgo de rotura es alto.

### 3. Actualizar el email del superadmin de seed
**Decisión**: cambiar `superadmin@plazahub.com` → `superadmin@parkinghub.com` en el seeder. La base de datos de dev se recrea con `dotnet ef database update` (el seeder es idempotente).

**Rationale**: mantener coherencia entre la marca y las credenciales documentadas. No afecta producción (aún no hay entorno productivo).

### 4. Actualizar CLAUDE.md en último lugar
**Decisión**: actualizar CLAUDE.md después de confirmar que el proyecto compila, para que las credenciales y comandos documentados sean consistentes con el estado final.

## Risks / Trade-offs

- **Riesgo: `sed` modifica un fichero que no debería** → Mitigación: ejecutar primero en modo dry-run (`grep -r`) para listar ficheros afectados antes de aplicar el cambio; revisar el diff completo antes de commitear.
- **Riesgo: namespace en una migración genera error de compilación** → Mitigación: las migraciones tienen `namespace PlazaHub.Infrastructure.Persistence.Migrations` — este namespace debe renombrarse junto con el resto; EF Core no depende del namespace para aplicar migraciones (usa el snapshot).
- **Riesgo: localStorage key cambia → sesiones activas de dev quedan inválidas** → No es un riesgo real; el entorno de dev es local y las sesiones se pueden renovar con login.
- **Riesgo: docker-compose usa el nombre como prefijo de contenedores** → Mitigación: actualizar `container_name` explícito si existe, o dejar que Compose lo derive del directorio (sin impacto funcional).

## Migration Plan

1. Compilar antes del rename para tener baseline limpio.
2. Aplicar rename de contenido en `src/` (namespaces, references, strings).
3. Renombrar ficheros `.csproj` y la solución `.sln`.
4. Actualizar `docker-compose.yml`, scripts y `appsettings.json`.
5. Actualizar frontend: `package.json`, `angular.json`, `auth.service.ts` (localStorage key), componentes con string "PlazaHub".
6. Actualizar `CLAUDE.md`.
7. Compilar solución: `dotnet build`.
8. Reiniciar entorno dev (`./scripts/dev-up.sh`) y verificar en browser.

**Rollback**: `git checkout .` — el rename es reversible al 100% antes del commit.

## Open Questions

_(ninguna — el scope está completamente definido)_
