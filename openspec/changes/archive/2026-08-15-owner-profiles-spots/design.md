## Context

El catálogo público de Angular está desplegado y funcional pero consume datos ficticios — `GET /api/v1/spots` no existe. Este change añade el dominio central de plazas y propietarios. Las entidades son complejas (múltiples relaciones, estados con reglas, flags independientes) y sirven de base para 8 changes posteriores (venta, alquiler, pagos, flex, portales). Las decisiones de modelado aquí son difíciles de cambiar después.

El proyecto sigue la arquitectura de modular monolith: dominio → infraestructura (EF Core) → API. No hay servicios de aplicación separados (CQRS/MediatR) en este cambio — se usa el patrón actual del proyecto (controllers → DbContext directamente, como en el resto de la API).

## Goals / Non-Goals

**Goals:**
- Entidades `PropietarioProfile`, `PlazaParking`, `FotoPlaza`, `PlanoParking`, `AnuncioVenta` en el dominio y base de datos.
- API pública `GET /api/v1/spots` y `GET /api/v1/spots/{id}` funcional para el catálogo Angular.
- API de gestión (CRUD protegido) para ADMIN y PROPIETARIO.
- Seed de datos realistas para el parking `barcelona` (mínimo 10 plazas con distintos estados).
- Componente Angular `SpotsService` conectado al API real.

**Non-Goals:**
- Flujo de ContactoInteresCompra (Change #5).
- SolicitudAlquiler / ContratoAlquiler (Changes #7, #8).
- Gestión de pagos (Changes #9, #10).
- ConfiguracionFlexPlaza / HorarioFlex (Change #12).
- Carga de ficheros de imagen — las URLs de fotos y planos se reciben como string; el storage (S3/Cloudflare R2) es fuera de scope.
- Portales Angular completos — solo se implementan los endpoints backend + el SpotsService del frontend. Los componentes de administración de plazas en el portal admin se harán en Change #18.

## Decisions

### D1: `tipos_vehiculo_aceptados` como `jsonb` en PostgreSQL

`PlazaParking.tipos_vehiculo_aceptados` es una selección múltiple de flags (`MOTO`, `PEQUEÑO`, `MEDIANO`, `GRANDE`, `FURGONETA`). Opciones consideradas:
- **Flags de bits (int)**: compacto pero difícil de leer en SQL y sin soporte nativo de serialización con enum flags en EF Core.
- **Array de strings en jsonb** ← elegida: mismo patrón que `Parking.Plantas` ya en producción. Requiere `JsonSerializer` value converter. Legible en SQL (`@> '["MOTO"]'::jsonb`).
- Tabla de relación many-to-many: sobreingeniería para un dominio estático sin necesidad de consultas relacionales complejas.

### D2: `AnuncioVenta` creado automáticamente en la transición de estado

Cuando una plaza pasa a `EN_VENTA`, el sistema crea el `AnuncioVenta` en el mismo request (misma transacción EF Core). Alternativa considerada: creación explícita por el cliente (dos llamadas). Rechazada porque la invariante "plaza EN_VENTA ↔ AnuncioVenta ACTIVO existente" debe mantenerse siempre, no depender del cliente.

Al volver a `DISPONIBLE`, el `AnuncioVenta` activo pasa a `CANCELADA` (también en la misma transacción).

### D3: Fotos como URLs, no como binarios

Las fotos y planos se almacenan como URLs (`varchar`). El proceso de upload (Cloudflare R2, S3, etc.) queda fuera del scope del MVP. El cliente sube la imagen a su proveedor de storage externo y envía la URL resultante. Esto desacopla el storage del API y simplifica la implementación actual.

### D4: Autorización por ownership en PROPIETARIO

Un `PROPIETARIO` solo puede leer y modificar plazas donde `PropietarioProfile.UserId = currentUserId`. Se implementa como filtro en los queries EF Core, no como policy separada, para mantener la consistencia con el patrón actual del proyecto (`ICurrentParkingContext` ya inyecta el `parking_id`; se añade `ICurrentUserContext` para el `userId`).

### D5: `indicaciones_ubicacion` solo editable por ADMIN y GESTOR

El campo se recibe en el DTO de actualización pero el controller ignora el valor si el rol es `PROPIETARIO`. Se decide ignorar silenciosamente (no devolver error) para simplicidad — el propietario puede enviar el campo y simplemente no tendrá efecto.

### D6: Seed de datos en `DatabaseSeeder`

Se añaden 10–15 plazas con distintos estados, características y fotos (URLs de placeholder) al seeder del parking `barcelona`. Esto permite validar el catálogo Angular sin necesidad de inserción manual.

## Risks / Trade-offs

- **Migración en base de datos existente**: la migración añade tablas nuevas, sin modificar las existentes. Bajo riesgo. Rollback: eliminar las tablas nuevas.
- **Seed de datos vs datos de producción**: el seeder es idempotente (comprueba si ya existen datos antes de insertar). Si en el futuro hay datos reales en producción, el seeder no los sobreescribe.
- **Coordenadas de plano en porcentaje**: la precisión de `decimal(5,2)` (0.00–100.00) es suficiente para la UI Angular (marcador CSS `left: X%; top: Y%`). Si en el futuro se quieren coordenadas absolutas en píxeles, requiere migración de datos.
- **Sin paginación en `GET /api/v1/spots`**: el catálogo muestra todas las plazas que devuelve el endpoint. Para el parking de Barcelona (350 plazas máx.) es aceptable en MVP. Se añadirá paginación cursor-based cuando sea necesario.

## Migration Plan

1. `dotnet ef migrations add AddOwnerProfilesAndSpots` — genera la migración EF Core.
2. `dotnet ef database update` — aplica en local y en producción (Coolify ejecuta migraciones en startup).
3. El seeder comprueba `PlazasParkings.Any()` antes de insertar — idempotente.
4. Rollback: `dotnet ef database update <migration-anterior>` — elimina las tablas nuevas sin afectar las existentes.

## Open Questions

- ¿El PROPIETARIO puede subir fotos directamente desde su portal o solo el ADMIN? → Asumimos que sí (ambos pueden), ya que la spec lo indica. Se revisará en Change #15 (owner-portal).
- ¿Las coordenadas del plano las define el ADMIN desde un panel visual o enviando los valores directamente? → En este change se implementa solo el endpoint (`PATCH /api/v1/spots/{id}/plano-coordenadas`). El panel visual con click-to-mark queda para Change #18 (admin-portal).
