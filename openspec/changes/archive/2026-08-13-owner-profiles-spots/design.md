## Context

Con el Change 3 en producción, el sistema puede resolver tenants y activar módulos premium, pero no tiene ningún dato de dominio: no existen propietarios, plazas ni anuncios. Este change introduce el núcleo del modelo de negocio: las plazas de parking y sus propietarios, que son el objeto central de todos los changes de alquiler, venta, flex y comunidad.

Restricciones heredadas de changes anteriores:
- Multi-tenancy ya está implementado: `ICurrentParkingContext` inyecta el `ParkingId` en cada request.
- El sistema de usuarios (`ApplicationUser`) y roles ya existe; el flujo de invitaciones (`InvitacionRegistro`) ya funciona.
- `delegada_a_gestor` por plaza ya fue diseñado conceptualmente en el Change 2 (gestor-delegation), pero la entidad `PlazaParking` que lo almacena se crea aquí.

## Goals / Non-Goals

**Goals:**

- Modelar `PropietarioProfile`, `PlazaParking`, `CaracteristicasPlaza`, `FotoPlaza`, `PlanoParking` y `AnuncioVenta` con sus relaciones, constraints y reglas de negocio.
- Exponer una API REST completa (CRUD + transiciones de estado) bajo `/api/v1/` para que los portales admin y propietario puedan operar sobre estos datos.
- Garantizar que todas las queries filtran por `parking_id` (multi-tenancy).
- Implementar las reglas de autorización por rol en cada endpoint (quién puede leer, crear, editar, cambiar estado).
- Sentar la base de datos (migración) sobre la que construirán Changes 5–8.

**Non-Goals:**

- Subida real de ficheros binarios (fotos, planos): MVP almacena URLs absolutas; el storage service queda fuera del alcance.
- Frontend Angular: portales de propietario y admin se construirán en Changes 15/18.
- Flujo de alquiler (SolicitudAlquiler, ContratoAlquiler): Changes 7–8.
- Flujo de venta (ContactoInteresCompra, transferencia de titularidad): Change 5.
- Módulo Flex (SesionParking): Change 12.

## Decisions

### D1 — Namespace del dominio: `PlazaHub.Domain.Spots`

El dominio de plazas y propietarios crece en paralelo al de parking (Change 3). Separar en `PlazaHub.Domain.Spots` evita que `PlazaHub.Domain.Parkings` acumule todas las entidades y mantiene el monolito modular con fronteras claras.

Alternativa descartada: meter todo en `PlazaHub.Domain.Parkings`. Problema: ese namespace ya contiene `Parking`, `ModuloParking` y `ConfiguracionTurnos`; añadir 6 entidades más lo convierte en un cajón de sastre.

### D2 — `PropietarioProfile` vs usar `ApplicationUser` directamente

Se usa una entidad separada `PropietarioProfile` con FK a `ApplicationUser` (nullable). Esto permite que el ADMIN cree el perfil del propietario antes de que el propietario se haya registrado (invitación pendiente), y que los datos de negocio (NIF, IBAN, dirección) no contaminen `ApplicationUser`.

La FK `UserId` es nullable: `NULL` mientras la invitación está pendiente; se rellena cuando el propietario activa su cuenta.

### D3 — `CaracteristicasPlaza` como entidad 1:1 vs columnas en `PlazaParking`

Se modela como entidad separada con relación 1:1 requerida (owned entity en EF Core configurada como tabla propia). Las características son opcionales en su conjunto pero cuando existen tienen su propio ciclo de edición (solo ADMIN/GESTOR pueden editar indicaciones de ubicación). Separar simplifica las validaciones de autorización por campo y mantiene `PlazaParking` ligera.

### D4 — Estados de plaza: enum string vs tabla de lookup

Se usa un enum en C# serializado como `string` en PostgreSQL (columna `varchar`). Consistente con el patrón ya establecido en `ModuloParking.Modulo` (Change 3). Estados válidos: `DISPONIBLE | EN_VENTA | ALQUILADA | USO_PROPIO | OCUPADA_FLEX | MANTENIMIENTO`.

Transiciones válidas controladas en la capa de aplicación (no constraint de BD):
- `EN_VENTA` ↔ `DISPONIBLE` (anuncio activo/cancelado)
- `DISPONIBLE` → `ALQUILADA` (contrato activado, Change 8)
- `ALQUILADA` → `DISPONIBLE` (contrato finalizado)
- `DISPONIBLE | ALQUILADA` → `MANTENIMIENTO` (admin)
- `MANTENIMIENTO` → `DISPONIBLE`
- `DISPONIBLE | ALQUILADA` → `OCUPADA_FLEX` (sesión flex activa, Change 12)
- `DISPONIBLE` → `USO_PROPIO` (propietario)
- `USO_PROPIO` → `DISPONIBLE`

### D5 — `AnuncioVenta`: entidad separada, no campos en `PlazaParking`

`AnuncioVenta` tiene su propio ciclo de vida (`ACTIVO | VENDIDA | CANCELADA`) y campos específicos. Modelarlo como entidad separada con FK a `PlazaParking` permite historial de anuncios pasados y simplifica las queries del catálogo público (Change 6).

Constraint: solo puede existir un `AnuncioVenta` con estado `ACTIVO` por plaza. Se garantiza con unique index parcial en PostgreSQL: `WHERE estado = 'ACTIVO'`.

### D6 — `FotoPlaza`: campo `orden` para galería

Las fotos se ordenan por el campo `orden` (int). El PROPIETARIO y el ADMIN pueden reordenar. MVP: la reordenación se hace enviando el array completo de `{id, orden}` en un PUT endpoint (no drag-and-drop con PATCH parcial por simplicidad).

### D7 — `PlanoParking` y coordenadas del marcador

`PlanoParking` es una imagen por planta del parking, gestionada por ADMIN. Las coordenadas del marcador (`plano_coordenada_x`, `plano_coordenada_y` como `decimal?` en %) se almacenan en `CaracteristicasPlaza`. Angular superpone el marcador con CSS absoluto sobre la imagen cuando las coordenadas están definidas.

MVP: ADMIN/GESTOR introducen las coordenadas como valores numéricos (porcentaje). El frontend de panel admin las puede capturar mediante click sobre el plano en una iteración futura (Changes 17/18).

### D8 — Autorización por campo en indicaciones de ubicación

En lugar de un sistema de permisos por campo complejo, se verifica el rol en el controller/endpoint de actualización de `CaracteristicasPlaza`. El endpoint `PUT /api/v1/spots/{spotId}/caracteristicas` acepta el campo `indicaciones_ubicacion` solo si el caller es `ADMIN` o `GESTOR`. Si el caller es `PROPIETARIO`, el campo se ignora silenciosamente (no error 403; se actualiza el resto).

### D9 — Invitación de propietario sin cuenta previa

El endpoint `POST /api/v1/propietarios` (ADMIN) puede recibir un `email` sin que exista un `ApplicationUser` previo. El flujo es:
1. Se crea `PropietarioProfile` con `UserId = null`.
2. Se crea una `InvitacionRegistro` con rol `PROPIETARIO` (reutilizando Change 2).
3. Se envía el email de invitación vía SendGrid.
4. Cuando el propietario activa su cuenta, el handler de activación vincula `PropietarioProfile.UserId`.

Si el ADMIN proporciona un email que ya tiene `ApplicationUser`, se vincula directamente sin enviar invitación.

## Risks / Trade-offs

- **URLs de fotos sin validación de dominio** → Riesgo de que se almacenen URLs arbitrarias. Mitigación: validar formato URL en el DTO (anotación `[Url]`). No se valida accesibilidad de la URL en MVP.
- **Migración con múltiples tablas nuevas** → Una sola migración grande puede ser difícil de rollbackear. Mitigación: la migración es aditiva (solo crea tablas y columnas nuevas), sin eliminar nada existente. Rollback = `dotnet ef database update <migration-anterior>`.
- **`PropietarioProfile.UserId = null` mientras invitación pendiente** → Queries que joinen con `ApplicationUser` necesitan `LEFT JOIN`. Mitigación: documentado en specs; los endpoints que requieren usuario activo validan `UserId != null` explícitamente.
- **Estado `EN_VENTA` mutuamente exclusivo con `DISPONIBLE`** → Un bug podría dejar la plaza en `EN_VENTA` con contrato activo. Mitigación: la transición a `ALQUILADA` (Change 8) verificará que no existe `AnuncioVenta` activo, o lo cancelará automáticamente (decisión a confirmar en Change 8).

## Migration Plan

1. `dotnet ef migrations add AddOwnerProfilesAndSpots` — genera la migración (tablas: `Propietarios`, `PlazasParking`, `CaracteristicasPlaza`, `FotosPlaza`, `PlanosParking`, `AnunciosVenta`).
2. El `DatabaseSeeder` extiende el parking "barcelona" sembrando 1 propietario de prueba con 2 plazas en estados distintos.
3. La migración se aplica automáticamente al arrancar la API en Development (patrón ya establecido en Changes 1–3).
4. No hay datos a migrar (base de datos de desarrollo, sin producción todavía).

## Open Questions

- _(ninguna bloqueante — todas las decisiones relevantes están tomadas en las secciones anteriores)_
