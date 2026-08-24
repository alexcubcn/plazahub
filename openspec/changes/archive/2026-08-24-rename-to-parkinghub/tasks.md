# Tasks: rename-to-parkinghub

## 1. Backend — Namespaces y ficheros .NET

- [x] 1.1 Renombrar `PlazaHub.sln` → `ParkingHub.sln` y actualizar referencias internas
- [x] 1.2 Renombrar los 5 `.csproj` de `PlazaHub.*` a `ParkingHub.*` y actualizar `<ProjectReference>` entre proyectos
- [x] 1.3 Sustituir namespace `PlazaHub` → `ParkingHub` en todos los `.cs` de `src/`
- [x] 1.4 Actualizar `using PlazaHub.*` → `using ParkingHub.*` en todos los `.cs`
- [x] 1.5 Actualizar `appsettings.json` y `appsettings.Development.json`: JWT issuer/audience (`"plazahub"` → `"parkinghub"`, `"plazahub-clients"` → `"parkinghub-clients"`)
- [x] 1.6 Actualizar email del superadmin de seed en `DatabaseSeeder.cs`: `superadmin@plazahub.com` → `superadmin@parkinghub.com`

## 2. Frontend Angular

- [x] 2.1 Actualizar `name` en `plazahub-web/package.json`: `"plazahub-web"` → `"parkinghub-web"`
- [x] 2.2 Actualizar `angular.json`: nombre del proyecto, `outputPath` y referencias internas de `plazahub-web` → `parkinghub-web`
- [x] 2.3 Actualizar clave de localStorage en `auth.service.ts`: `plazahub_access_token` → `parkinghub_access_token`
- [x] 2.4 Sustituir todas las cadenas de UI "PlazaHub" → "ParkingHub" en plantillas y componentes Angular

## 3. Infraestructura y scripts

- [x] 3.1 Actualizar `docker-compose.yml`: nombres de contenedor/servicio y variables de entorno que referencien `plazahub`
- [x] 3.2 Actualizar `scripts/dev-up.sh` y `scripts/dev-down.sh`: referencias a `plazahub`
- [x] 3.3 Revisar cualquier otro fichero de configuración raíz (`.env.example`, etc.) con referencias a `plazahub`

## 4. Documentación

- [x] 4.1 Actualizar `CLAUDE.md`: todas las referencias a PlazaHub / plazahub → ParkingHub / parkinghub, incluyendo credenciales de seed

## 5. Verificación

- [x] 5.1 `dotnet build` sin errores
- [x] 5.2 Verificar con `grep -r "PlazaHub\|plazahub" src/ plazahub-web/src/ --include="*.cs" --include="*.ts" --include="*.html"` que no queda ninguna ocurrencia
- [x] 5.3 Levantar entorno dev (`./scripts/dev-up.sh`) y verificar en browser que la UI muestra "ParkingHub" y el login funciona con `superadmin@parkinghub.com`
