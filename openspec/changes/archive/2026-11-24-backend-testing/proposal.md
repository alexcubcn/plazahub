## Why

El proyecto lleva 19 changes implementados sin ninguna cobertura de tests automatizados, lo que hace que el enum refactor, el rebrand y el despliegue al MVP tengan un riesgo de regresión no controlado. Añadir tests unitarios de dominio y tests de integración de endpoints antes de esas operaciones garantiza que los invariantes de negocio críticos (máquinas de estado de pagos, validaciones de turno, flujo de recuperación de contraseña) quedan documentados y protegidos.

## What Changes

- Crear proyecto xUnit `ParkingHub.Tests.Unit` con tests unitarios de lógica de dominio:
  - Máquina de estados `PagoAlquiler` (EFECTIVO, BIZUM_PROPIETARIO, BIZUM_PARKING)
  - Apertura y cierre de `Turno`, validaciones de `CierreTurno`
  - `PasswordResetToken`: IsValid, IsExpired, IsUsed
  - `VisitaGarita`: validaciones de fecha pasada y límite de antelación
  - `Incidencia`: creación, prioridad, asignación de estados
- Crear proyecto xUnit `ParkingHub.Tests.Integration` con tests de integración por endpoints:
  - Auth: login, forgot-password, reset-password, change-password
  - Turnos: apertura, cierre, listado con filtros por rol
  - Pagos: creación, transiciones de estado por rol y método
  - Garita: días de disponibilidad, visitas de inquilino
  - Incidencias: creación por rol, listado filtrado
- Configurar `WebApplicationFactory<Program>` con base de datos PostgreSQL de test (`plazahub_test`) y seed de datos mínimo reutilizable por todos los tests de integración

## Capabilities

### New Capabilities
- `backend-unit-tests`: Tests unitarios de las entidades de dominio y sus reglas de negocio
- `backend-integration-tests`: Tests de integración de endpoints HTTP con WebApplicationFactory y base de datos real

### Modified Capabilities
(ninguna — los tests no modifican comportamiento existente)

## Impact

- Nuevos proyectos .NET: `src/ParkingHub.Tests.Unit` y `src/ParkingHub.Tests.Integration`
- Nuevas dependencias NuGet: `xunit`, `FluentAssertions`, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.PostgreSql` (o base de datos `plazahub_test` creada a mano)
- El script `dev-up.sh` puede necesitar crear la base de datos `plazahub_test` si Testcontainers no se usa
- No hay cambios en código de producción ni en la API pública
