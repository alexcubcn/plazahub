# Proposal: rename-to-parkinghub

## Why

El nombre "PlazaHub" no está disponible como marca registrable, por lo que la plataforma pasa a llamarse **ParkingHub**. El cambio debe realizarse ahora, antes de construir los tres portales restantes, para evitar proliferar el nombre antiguo en más código y UI.

## What Changes

- **Namespaces .NET**: `PlazaHub.*` → `ParkingHub.*` en los 5 proyectos de la solución (Api, Domain, Application, Infrastructure, SharedKernel).
- **Nombres de proyecto**: renombrar los `.csproj` y la solución `.sln` de `PlazaHub.*` a `ParkingHub.*`.
- **JWT issuer/audience**: `"plazahub"` / `"plazahub-clients"` → `"parkinghub"` / `"parkinghub-clients"` en `appsettings.json`.
- **Email seed**: `superadmin@plazahub.com` → `superadmin@parkinghub.com` en el seeder y en la documentación.
- **Frontend Angular**: nombre de la aplicación en `package.json` y `angular.json` (`plazahub-web` → `parkinghub-web`), clave de localStorage (`plazahub_access_token` → `parkinghub_access_token`), todas las cadenas de UI que muestran "PlazaHub" → "ParkingHub".
- **Docker Compose / scripts**: nombres de contenedores, variables de entorno y referencias al proyecto.
- **CLAUDE.md**: actualizar todas las referencias a PlazaHub.
- **CSS variables `--ph-*`**: **NO se renombran** — son abreviaciones internas sin impacto externo; cambiarlas rompería todos los estilos sin aportar valor visible.
- **Specs archivadas**: son registro histórico, no se reescriben.

## Capabilities

### New Capabilities

_(ninguna — este change no introduce nuevas capacidades funcionales)_

### Modified Capabilities

_(ninguna — es un rename puramente técnico; los requisitos de todas las specs existentes permanecen inalterados)_

## Impact

- **Backend**: todos los archivos `.cs`, `.csproj` y `.sln` que referencian el namespace `PlazaHub`.
- **Frontend**: `package.json`, `angular.json`, `auth.service.ts` (clave localStorage), y cualquier componente o plantilla que muestre la cadena "PlazaHub" en la UI.
- **Configuración**: `appsettings.json`, `appsettings.Development.json`, `docker-compose.yml`, scripts `dev-up.sh` / `dev-down.sh`.
- **Documentación**: `CLAUDE.md`.
- **Sin impacto en base de datos**: los nombres de tablas, columnas y migraciones existentes no cambian (EF Core los resuelve por configuración, no por namespace).
- **Sin impacto en API contract**: las rutas `/api/v1/...` no incluyen el nombre de la plataforma.
