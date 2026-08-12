## Why

Hasta ahora PlazaHub tiene autenticación y roles (Change 2), pero `ApplicationUser.ParkingId` es un `Guid?` suelto sin ninguna entidad `Parking` real detrás, y no existe ningún mecanismo que resuelva a qué parking pertenece cada request. Sin esto, es imposible aislar datos entre parkings (multi-tenancy real) ni que SUPER_ADMIN cree nuevos parkings o active módulos premium por parking — bloqueando todo el resto de la secuencia de changes, que asume `parking_id` como filtro de todas las entidades de negocio.

## What Changes

- Se crea la entidad `Parking` (raíz multi-tenant): `slug` (subdominio), `dominio_custom` (nullable), `plan` (ESTANDAR|PREMIUM), `admin_id`.
- `ApplicationUser.ParkingId` pasa a ser una FK real contra `Parking.Id` (antes era un `Guid?` sin referencia).
- Middleware .NET que resuelve el `parking_id` a partir del subdominio en el header `Host` de cada request y lo inyecta en el contexto — base para el filtrado multi-tenant que usarán todos los changes siguientes.
- `SUPER_ADMIN` puede crear parkings (`POST /api/v1/parkings`) y listarlos globalmente.
- Sistema de feature flags `ModuloParking` (`FLEX`, `BARRERAS`, `REPORTING_AVANZADO`) por parking, activable solo por `SUPER_ADMIN`, con guard reutilizable en endpoints de módulos premium.
- Entidad `ConfiguracionTurnos` (número de turnos y horarios por parking) — configuración base que `gestor-shifts` (Change 9) usará más adelante; en este change solo se persiste y se administra desde `ADMIN`, sin lógica operativa de turnos todavía.

## Capabilities

### New Capabilities
- `parking-tenancy`: entidad `Parking` como raíz multi-tenant, creación y listado por `SUPER_ADMIN`, relación con `ApplicationUser.ParkingId`.
- `tenant-resolution`: middleware que resuelve `parking_id` desde el subdominio del header `Host` e inyecta el tenant en el contexto de cada request.
- `premium-modules`: feature flags `ModuloParking` por parking, activación exclusiva de `SUPER_ADMIN`, guard de autorización para endpoints de módulos premium.
- `shift-configuration`: entidad `ConfiguracionTurnos` (num_turnos, horarios) por parking, administrable por `ADMIN`.

### Modified Capabilities
(ninguna — `ApplicationUser.ParkingId` ya se documentó como nullable en `role-based-access-control`; formalizar la FK contra `Parking` es un detalle de implementación, no cambia ningún requisito ni escenario existente)

## Impact

- **Backend**: nueva entidad `Parking` + migración EF Core, FK en `ApplicationUser`, nuevo middleware en el pipeline (`Program.cs`), nuevo `ParkingsController`, nueva entidad `ModuloParking` + guard de autorización, nueva entidad `ConfiguracionTurnos`.
- **Base de datos**: nueva tabla `Parkings`, `ModulosParking`, `ConfiguracionesTurnos`; FK nueva en `AspNetUsers.ParkingId`.
- **Sin impacto en Angular todavía**: el `featureGuard` de `angular-shell` sigue siendo un stub hasta Change 12 (FLEX), según ya está especificado — este change es puramente backend.
- **Sin impacto visual**: no hay pantallas nuevas; consistente con el análisis previo de que la primera UI real llega en Change 6 (`public-catalog`).
