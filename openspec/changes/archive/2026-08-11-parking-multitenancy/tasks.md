## 1. Dominio — Parking

- [x] 1.1 Crear entidad `Parking` en `PlazaHub.Domain.Parkings` heredando de `AuditableEntity`: `Id` (Guid), `Slug` (string), `DominioCustom` (string?), `Plan` (string: ESTANDAR|PREMIUM), `AdminId` (string, FK a ApplicationUser)
- [x] 1.2 Añadir `DbSet<Parking>` al `AppDbContext` con tabla `Parkings`
- [x] 1.3 Crear `ParkingConfiguration : IEntityTypeConfiguration<Parking>` con índice único en `Slug` (lowercase)
- [x] 1.4 Añadir FK real `ApplicationUser.ParkingId → Parking.Id` (nullable, `OnDelete: Restrict`) en `ApplicationUserConfiguration` (o crearla si no existe)
- [x] 1.5 Crear migración EF Core `AddParkingTenancy`

## 2. Backend — ParkingsController (SUPER_ADMIN)

- [x] 2.1 Crear DTOs `CreateParkingRequest`/`ParkingResponse` en `PlazaHub.Application.Contracts`
- [x] 2.2 Crear `ParkingsController` con `POST /api/v1/parkings` (requiere `SUPER_ADMIN`): validar `slug` único y formato (lowercase, alfanumérico y guiones), crear `Parking`, devolver HTTP 201
- [x] 2.3 Implementar `GET /api/v1/parkings` (requiere `SUPER_ADMIN`): listar todos los parkings sin filtrar por tenant
- [x] 2.4 Devolver HTTP 422 con mensaje en español si el `slug` ya existe

## 3. Resolución de tenant — middleware

- [x] 3.1 Crear interfaz `ICurrentParkingContext` (`ParkingId: Guid?`, `Slug: string?`) en `PlazaHub.Application.Contracts`
- [x] 3.2 Implementar `CurrentParkingContext` como servicio scoped en `PlazaHub.Infrastructure`
- [x] 3.3 Crear `TenantResolutionMiddleware`: extraer el primer label del header `Host` (ignorando `www`) como `slug`, buscar `Parking` correspondiente, poblar `ICurrentParkingContext`
- [x] 3.4 Excluir de la resolución obligatoria las rutas bajo `/api/v1/parkings` (operan a nivel `SUPER_ADMIN`, sin tenant)
- [x] 3.5 Implementar fallback de `Development`: si `Host` es `localhost` (con o sin puerto) o una IP, leer header opcional `X-Parking-Slug`; si no está presente, usar el parking sembrado con `slug: "barcelona"`
- [x] 3.6 Responder HTTP 404 si el tenant no se resuelve fuera de `Development` (Host desconocido)
- [x] 3.7 Registrar `TenantResolutionMiddleware` en `Program.cs` en el orden correcto (después de routing, antes de authorization)
- [x] 3.8 Añadir cache en memoria de corta duración (ej. 60s) para la búsqueda de `Parking` por `slug`, invalidada al crear/modificar un `Parking`

## 4. Backend — ModuloParking (feature flags premium)

- [x] 4.1 Crear entidad `ModuloParking` en `PlazaHub.Domain.Parkings`: `Id`, `ParkingId`, `Modulo` (string: FLEX|BARRERAS|REPORTING_AVANZADO), `Activo` (bool)
- [x] 4.2 Añadir `DbSet<ModuloParking>` con índice único compuesto `(ParkingId, Modulo)`
- [x] 4.3 Implementar `POST /api/v1/parkings/{parkingId}/modulos/{modulo}` (requiere `SUPER_ADMIN`): activa el módulo (crea o actualiza `Activo = true`)
- [x] 4.4 Implementar `DELETE /api/v1/parkings/{parkingId}/modulos/{modulo}` (requiere `SUPER_ADMIN`): desactiva el módulo (`Activo = false`)
- [x] 4.5 Crear `RequireModuloAttribute` (action filter) que lea `ICurrentParkingContext.ParkingId`, consulte `ModuloParking`, y devuelva HTTP 403 con mensaje en español si el módulo no está activo
- [x] 4.6 Incluir la nueva migración EF Core para `ModulosParking` (puede combinarse con la de la sección 1 si aún no se ha aplicado)

## 5. Backend — ConfiguracionTurnos

- [x] 5.1 Crear entidad `ConfiguracionTurnos` en `PlazaHub.Domain.Parkings`: `Id`, `ParkingId` (único), `NumTurnos` (int), `HorariosJson` (string)
- [x] 5.2 Añadir `DbSet<ConfiguracionTurnos>` con índice único en `ParkingId`
- [x] 5.3 Implementar `GET /api/v1/parkings/{parkingId}/configuracion-turnos` (requiere `ADMIN` o `SUPER_ADMIN`; `ADMIN` solo puede consultar su propio `parking_id` resuelto por el tenant, HTTP 403 si intenta otro)
- [x] 5.4 Implementar `PUT /api/v1/parkings/{parkingId}/configuracion-turnos` (misma regla de autorización) — crea o actualiza la configuración
- [x] 5.5 Devolver `data: null` con HTTP 200 si no existe configuración todavía para el parking
- [x] 5.6 Incluir la migración EF Core para `ConfiguracionesTurnos`

## 6. Seed y verificación local

- [x] 6.1 Sembrar el parking por defecto (`slug: "barcelona"`, `plan: "ESTANDAR"`) en `DatabaseSeeder`, de forma idempotente
- [x] 6.2 Aplicar la migración en local con `scripts/dev-up.sh` y confirmar que el seed y el arranque siguen funcionando sin cambios manuales
- [x] 6.3 Probar en Swagger: crear un segundo parking como `SUPER_ADMIN`, confirmar resolución de tenant vía header `X-Parking-Slug`, activar un módulo y confirmar que un endpoint protegido con `RequireModuloAttribute` responde 403 antes de activarlo y 200 después
