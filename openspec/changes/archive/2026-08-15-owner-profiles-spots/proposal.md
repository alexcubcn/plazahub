## Why

El catálogo público (`public-catalog`) ya está implementado pero consume datos ficticios: `GET /api/v1/spots` no existe aún en el backend. Este change crea el dominio central de la plataforma — propietarios y plazas de parking — que alimenta el catálogo público, habilita la gestión administrativa y es prerrequisito directo de los changes #5 (venta), #7 (alquiler) y #9–10 (pagos/turnos).

## What Changes

- **Nueva entidad `PropietarioProfile`**: datos de perfil del propietario (nombre, teléfono, IBAN) vinculados a su `ApplicationUser`. Un propietario puede tener N plazas.
- **Nueva entidad `PlazaParking`**: plaza con características físicas completas (dimensiones, planta, número, tipos de vehículo aceptados, tipo de acceso), foto principal, estado operativo y configuración de delegación.
- **Nueva entidad `FotoPlaza`**: galería ordenada de fotos por plaza (hasta N fotos, campo `orden: int`).
- **Nueva entidad `PlanoParking`**: imagen del plano de cada planta del parking, con coordenadas opcionales del marcador de plaza (x/y en % de la imagen).
- **Nueva entidad `AnuncioVenta`** (stub): creado automáticamente al transicionar la plaza a `EN_VENTA`. El flujo completo de venta (ContactoInteresCompra, transferencia de titularidad) se implementa en Change #5.
- **API pública de spots** (`GET /api/v1/spots`, `GET /api/v1/spots/{id}`): endpoints anónimos que alimentan el catálogo Angular ya desplegado.
- **API de gestión de spots** (CRUD protegido por rol): para que ADMIN y PROPIETARIO gestionen sus plazas.
- **Seed de datos**: plazas de ejemplo en el parking `barcelona` para validar el catálogo visualmente.

## Capabilities

### New Capabilities

- `owner-profiles`: Entidad `PropietarioProfile`, endpoints de lectura y gestión por ADMIN. Asociación propietario → N plazas.
- `spot-management`: Entidad `PlazaParking` con todas sus relaciones (fotos, características, plano, delegación, AnuncioVenta stub). Estados, transiciones y reglas de negocio. Endpoints REST completos (público + protegido).

### Modified Capabilities

- `spot-listing-pages`: El endpoint `GET /api/v1/spots?estado=...` ahora existe y devuelve datos reales. El componente Angular debe conectarse al API en lugar de usar datos ficticios.
- `spot-detail-pages`: El endpoint `GET /api/v1/spots/{id}` ahora existe. Las páginas de detalle deben consumirlo.

## Impact

- **Backend**: 5 nuevas entidades EF Core + configuraciones Fluent API + migración + endpoints en nuevos controllers (`SpotsController`, `OwnersController`) + seeder actualizado.
- **Frontend Angular**: `SpotsService` conectado al API real; componentes de listado y detalle dejan de usar datos mock.
- **Base de datos**: nueva migración `AddOwnerProfilesAndSpots` con tablas `PropietarioProfiles`, `PlazasParkings`, `FotosPlaza`, `PlanosParkings`, `AnunciosVenta`.
- **Sin cambios de esquema** en entidades ya existentes (`Parking`, `ApplicationUser`, `ModuloParking`).
