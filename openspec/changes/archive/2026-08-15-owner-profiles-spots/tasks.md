## 1. Dominio — Entidades y enumeraciones

- [x] 1.1 Crear enum `EstadoPlaza` (`DISPONIBLE`, `EN_VENTA`, `ALQUILADA`, `USO_PROPIO`, `OCUPADA_FLEX`, `MANTENIMIENTO`) en `PlazaHub.Domain/Spots/`
- [x] 1.2 Crear enum `TipoVehiculo` (`MOTO`, `PEQUEÑO`, `MEDIANO`, `GRANDE`, `FURGONETA`) y `TipoAcceso` (`INTERIOR`, `EXTERIOR`) en `PlazaHub.Domain/Spots/`
- [x] 1.3 Crear entidad `PropietarioProfile` con campos: `Id`, `UserId` (FK ApplicationUser), `ParkingId` (FK Parking), `Telefono`, `IBAN`, `NotasInternas`
- [x] 1.4 Crear entidad `PlazaParking` con todos los campos de características físicas, `Estado`, `FlexHabilitada`, `DelegadaAGestor`, `PropietarioId` (FK nullable), `ParkingId`
- [x] 1.5 Crear entidad `FotoPlaza` con `PlazaId`, `Url`, `Orden`, `EsPrincipal`
- [x] 1.6 Crear entidad `PlanoParking` con `ParkingId`, `Planta`, `UrlImagen`, `SubidoPorId`
- [x] 1.7 Añadir campos `PlanoCoordenadasX` y `PlanoCoordenadasY` (decimal nullable) a `PlazaParking`
- [x] 1.8 Crear entidad `AnuncioVenta` con `PlazaId`, `PrecioVenta` (decimal nullable), `VisibilidadPrecio` (`PUBLICO|CONSULTAR`), `DescripcionVenta`, `Estado` (`ACTIVO|VENDIDA|CANCELADA`)

## 2. Infraestructura — EF Core configuraciones y migración

- [x] 2.1 Crear `PropietarioProfileConfiguration` con relaciones, restricciones de unicidad (`UserId` único por `ParkingId`) y valor por defecto de campos
- [x] 2.2 Crear `PlazaParkingConfiguration` con value converter para `TiposVehiculoAceptados` (jsonb), relaciones con `PropietarioProfile`, `FotoPlaza`, `PlanoParking` y `AnuncioVenta`
- [x] 2.3 Crear `FotoPlazaConfiguration` con FK a `PlazaParking`, índice en `(PlazaId, Orden)`
- [x] 2.4 Crear `PlanosParkingConfiguration` con FK a `Parking`, índice único en `(ParkingId, Planta)`
- [x] 2.5 Crear `AnuncioVentaConfiguration` con FK a `PlazaParking`, índice único parcial para un solo `AnuncioVenta` ACTIVO por plaza
- [x] 2.6 Registrar las nuevas entidades en `AppDbContext` y aplicar configuraciones en `OnModelCreating`
- [x] 2.7 Generar migración EF Core: `dotnet ef migrations add AddOwnerProfilesAndSpots`
- [x] 2.8 Verificar que la migración generada es correcta (sin columnas duplicadas, tipos correctos)

## 3. Infraestructura — Seed de datos

- [x] 3.1 Añadir en `DatabaseSeeder` 2–3 `PropietarioProfile` vinculados al parking `barcelona` (crear usuarios con rol `PROPIETARIO` si no existen)
- [x] 3.2 Añadir 12 `PlazasParkings` con distintos estados (`DISPONIBLE`, `EN_VENTA`, `ALQUILADA`, `USO_PROPIO`, `MANTENIMIENTO`), plantas (-2, -1, 0) y tipos de vehículo variados
- [x] 3.3 Añadir `FotoPlaza` con URLs de placeholder (ej. `https://placehold.co/800x600`) para 6 de las plazas
- [x] 3.4 Añadir 3 `PlanoParking` (uno por planta: -2, -1, 0) con URLs de placeholder
- [x] 3.5 Añadir `AnuncioVenta` ACTIVO para las plazas seeded en estado `EN_VENTA` (con y sin precio público)
- [x] 3.6 Verificar que el seeder es idempotente (no duplica datos en ejecuciones posteriores)

## 4. API — Contracts (DTOs)

- [x] 4.1 Añadir `SpotCatalogoResponse` a `SpotDtos.cs` (DTO público aplanado con características y anuncio inline)
- [x] 4.2 Crear `OwnerDtos.cs` con: `OwnerListItemResponse`, `OwnerDetailResponse`, `CreateOwnerRequest`
- [x] 4.3 Crear `FotoPlazaDtos.cs` con `AddFotoRequest`, `FotoResponse`
- [x] 4.4 Crear `AnuncioVentaDtos.cs` con `UpdateAnuncioVentaRequest`, `AnuncioVentaResponse`

## 5. API — SpotsController (endpoints públicos y de gestión)

- [x] 5.1 Añadir `GET /api/v1/spots/catalogo` (AllowAnonymous): filtros por `estado`, `planta`, `tipoVehiculo`; proyecta a `SpotCatalogoResponse`
- [x] 5.2 Hacer `GET /api/v1/spots/{id}` AllowAnonymous devolviendo `SpotCatalogoResponse` con fotos y anuncio
- [x] 5.3 Añadir `POST /api/v1/spots` (ADMIN): crea plaza en estado `DISPONIBLE`
- [x] 5.4 Añadir `PUT /api/v1/spots/{id}/caracteristicas` (ADMIN, PROPIETARIO): actualiza características; ignorar `IndicacionesUbicacion` si el rol es `PROPIETARIO`
- [x] 5.5 Añadir `PATCH /api/v1/spots/{id}/estado` (ADMIN, PROPIETARIO): transición de estado con reglas de negocio (validar transiciones inválidas, crear/cancelar `AnuncioVenta` automáticamente)
- [x] 5.6 Añadir `PATCH /api/v1/spots/{id}/owner` (ADMIN): asigna o reasigna propietario
- [x] 5.7 Añadir `PATCH /api/v1/spots/{id}/delegacion` (ADMIN, PROPIETARIO): activa/desactiva `DelegadaAGestor`; verificar que el propietario es dueño de la plaza
- [x] 5.8 Añadir `PATCH /api/v1/spots/{id}/plano-coordenadas` (ADMIN, GESTOR): actualiza coordenadas del marcador en el plano

## 6. API — Fotos y planos

- [x] 6.1 Añadir `POST /api/v1/spots/{id}/fotos` (ADMIN, PROPIETARIO): añade foto; si `EsPrincipal = true` desactiva la anterior principal
- [x] 6.2 Añadir `DELETE /api/v1/spots/{id}/fotos/{fotoId}` (ADMIN, PROPIETARIO): elimina foto
- [x] 6.3 Añadir `PUT /api/v1/spots/{id}/fotos/orden` (ADMIN, PROPIETARIO): reordena fotos (bulk)
- [x] 6.4 Añadir `POST /api/v1/parkings/{parkingId}/planos` (ADMIN): crea o actualiza plano de una planta (upsert)
- [x] 6.5 Añadir `DELETE /api/v1/parkings/{parkingId}/planos/{planoId}` (ADMIN): elimina plano de una planta

## 7. API — OwnersController

- [x] 7.1 Crear `PropietariosController` con `GET /api/v1/propietarios` (ADMIN): lista propietarios del parking con conteo de plazas
- [x] 7.2 Añadir `GET /api/v1/propietarios/{id}` (ADMIN): detalle de propietario con sus plazas
- [x] 7.3 Añadir `GET /api/v1/propietarios/me` (PROPIETARIO): perfil propio con plazas
- [x] 7.4 Añadir `POST /api/v1/propietarios` (ADMIN): crea `PropietarioProfile` con invitación automática si el usuario no existe
- [x] 7.5 Añadir `PUT /api/v1/propietarios/{id}` (ADMIN): actualiza datos del propietario

## 8. API — AnuncioVenta

- [x] 8.1 Añadir `GET /api/v1/spots/{id}/anuncio-venta` (ADMIN, PROPIETARIO): devuelve el `AnuncioVenta` activo de la plaza
- [x] 8.2 Añadir `PUT /api/v1/spots/{id}/anuncio-venta` (ADMIN, PROPIETARIO): actualiza precio, visibilidad y descripción del anuncio activo

## 9. Frontend Angular — SpotsService y catálogo

- [x] 9.1 `SpotService` ya existe en `plazahub-web/src/app/core/services/spot.service.ts` con métodos `getSpots(estado, filters)` y `getSpot(id)`
- [x] 9.2 Actualizar `SpotService.getSpots()` para llamar al endpoint público `/api/v1/spots/catalogo` + actualizar interfaz `Spot`
- [x] 9.3 Actualizar `comprar-listado.component.ts` para usar datos de anuncio embebidos en el spot (evitar N+1 requests)
- [x] 9.4 Actualizar `filtros-listado.component.ts` para que el filtro de tipo de vehículo pase el valor al componente padre vía queryParams
- [x] 9.5 `spot-card-alquiler.component.ts` ya implementado con diseño correcto
- [x] 9.6 `spot-card-comprar.component.ts` ya implementado con lógica precio/consultar
- [x] 9.7 Páginas de detalle alquiler y comprar ya implementadas (`alquiler-ficha.component.ts`, `comprar-ficha.component.ts`)
- [x] 9.8 Verificar en navegador que el catálogo muestra las plazas del seed de barcelona (alquiler y comprar)
