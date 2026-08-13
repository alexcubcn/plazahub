## Why

Con el tenant resuelto y los módulos premium en su sitio (Change 3), el siguiente bloque indispensable es el catálogo de plazas: sin propietarios ni plazas no hay nada que alquilar, vender ni gestionar. Este change establece las entidades centrales del dominio de plazas y los perfiles de propietario, sobre los que construirán todos los changes de alquiler, venta y portales.

## What Changes

- Se introduce `PropietarioProfile`: datos del propietario (persona física o jurídica) vinculados a su `ApplicationUser` y al parking.
- Se introduce `PlazaParking`: entidad central del dominio con estados (`DISPONIBLE | EN_VENTA | ALQUILADA | USO_PROPIO | OCUPADA_FLEX | MANTENIMIENTO`), flags de comportamiento (`flex_habilitada`, `delegada_a_gestor`) y FK al propietario.
- Se introduce `CaracteristicasPlaza`: dimensiones, tipos de vehículo aceptados, tipo de acceso, planta, número de plaza, indicaciones de ubicación (editable solo por ADMIN/GESTOR) y coordenadas del marcador sobre el plano.
- Se introduce `FotoPlaza`: galería de fotos por plaza con campo `orden` para ordenación.
- Se introduce `PlanoParking`: imagen del plano de planta del parking, subida solo por ADMIN; se muestra junto a las indicaciones en el detalle de plaza.
- Se introduce `AnuncioVenta`: creado cuando una plaza pasa a estado `EN_VENTA`. Incluye `precio_venta` (nullable), `visibilidad_precio` (`PUBLICO | CONSULTAR`), `descripcion_venta` y estado (`ACTIVO | VENDIDA | CANCELADA`).
- Se exponen endpoints REST para gestión de propietarios, plazas, fotos, planos y anuncios de venta. La delegación al gestor (`delegada_a_gestor`) es revocable por plaza.
- El ADMIN puede crear propietarios e invitarlos a registrarse (reusa el sistema de `InvitacionRegistro` del Change 2).
- Las indicaciones de ubicación de una plaza (`indicaciones_ubicacion`, `indicaciones_actualizadas_por_id`) son editables solo por ADMIN y GESTOR; el PROPIETARIO no puede modificarlas.

## Capabilities

### New Capabilities

- `owner-profiles`: Gestión de perfiles de propietario — datos de contacto, vínculo con `ApplicationUser`, N plazas por propietario.
- `parking-spots`: Entidad `PlazaParking` con estados, flags de comportamiento (`flex_habilitada`, `delegada_a_gestor`), `CaracteristicasPlaza`, galería de fotos (`FotoPlaza`) y planos de planta (`PlanoParking`).
- `spot-sale-listing`: `AnuncioVenta` asociado a una plaza en estado `EN_VENTA`; precio, visibilidad y ciclo de vida del anuncio.

### Modified Capabilities

_(ninguna — no cambia ningún requisito de specs existentes)_

## Impact

- **Dominio**: nuevas entidades en `PlazaHub.Domain.Spots` (`PlazaParking`, `PropietarioProfile`, `CaracteristicasPlaza`, `FotoPlaza`, `PlanoParking`, `AnuncioVenta`).
- **Base de datos**: migración EF Core con tablas `Propietarios`, `PlazasParking`, `CaracteristicasPlaza`, `FotosPlaza`, `PlanosParking`, `AnunciosVenta`.
- **API**: nuevos controllers en `PlazaHub.Api.Controllers` para propietarios, plazas, fotos, planos y anuncios; todos filtrados por `ICurrentParkingContext.ParkingId`.
- **Invitaciones**: el ADMIN usa el flujo de `InvitacionRegistro` (Change 2) al crear un propietario sin cuenta previa.
- **Autorización**: ADMIN gestiona todo; PROPIETARIO accede y edita sus plazas (excepto indicaciones); GESTOR puede editar indicaciones y cambiar estados de plazas delegadas.
- **Almacenamiento de fotos y planos**: MVP — URLs absolutas almacenadas directamente en BD (sin storage service); la subida real de ficheros queda fuera del MVP.
