## 1. Dominio — Entidades

- [x] 1.1 Crear `PropietarioProfile` en `PlazaHub.Domain.Spots`: `Id` (Guid), `ParkingId` (Guid, FK), `UserId` (string?, FK nullable a `ApplicationUser`), `NombreCompleto`, `Nif`, `Telefono`, `Email`, `Iban` (string?), `Direccion` (string?), `Notas` (string?)
- [x] 1.2 Crear `PlazaParking` en `PlazaHub.Domain.Spots`: `Id` (Guid), `ParkingId` (Guid, FK), `PropietarioId` (Guid, FK a `PropietarioProfile`), `NumeroPlaza` (string), `Estado` (string: DISPONIBLE|EN_VENTA|ALQUILADA|USO_PROPIO|OCUPADA_FLEX|MANTENIMIENTO), `FlexHabilitada` (bool, default false), `DelegadaAGestor` (bool, default false)
- [x] 1.3 Crear `CaracteristicasPlaza` en `PlazaHub.Domain.Spots`: `Id` (Guid), `PlazaId` (Guid, FK única a `PlazaParking`), `LargoCm` (int?), `AnchoCm` (int?), `AltoCm` (int?), `TiposVehiculoAceptados` (string?), `TipoAcceso` (string?), `Planta` (int?), `DescripcionAdicional` (string?), `IndicacionesUbicacion` (string?), `IndicacionesActualizadasPorId` (string?), `PlanoCoordenadasX` (decimal?), `PlanoCoordenadasY` (decimal?)
- [x] 1.4 Crear `FotoPlaza` en `PlazaHub.Domain.Spots`: `Id` (Guid), `PlazaId` (Guid, FK), `Url` (string), `Descripcion` (string?), `Orden` (int)
- [x] 1.5 Crear `PlanoParking` en `PlazaHub.Domain.Spots`: `Id` (Guid), `ParkingId` (Guid, FK), `Planta` (int), `UrlImagen` (string), `SubidoPorId` (string, FK a `ApplicationUser`)
- [x] 1.6 Crear `AnuncioVenta` en `PlazaHub.Domain.Spots`: `Id` (Guid), `PlazaId` (Guid, FK), `PrecioVenta` (decimal?), `VisibilidadPrecio` (string: PUBLICO|CONSULTAR), `DescripcionVenta` (string?), `Estado` (string: ACTIVO|VENDIDA|CANCELADA)

## 2. Persistencia — EF Core

- [x] 2.1 Añadir `DbSet<PropietarioProfile>`, `DbSet<PlazaParking>`, `DbSet<CaracteristicasPlaza>`, `DbSet<FotoPlaza>`, `DbSet<PlanoParking>`, `DbSet<AnuncioVenta>` en `AppDbContext`
- [x] 2.2 Crear `PropietarioProfileConfiguration`: índice único compuesto `(ParkingId, Nif)`, índice único compuesto `(ParkingId, Email)`
- [x] 2.3 Crear `PlazaParkingConfiguration`: índice único compuesto `(ParkingId, NumeroPlaza)`; FK a `PropietarioProfile` (Restrict)
- [x] 2.4 Crear `CaracteristicasPlazaConfiguration`: relación 1:1 con `PlazaParking`, tabla `CaracteristicasPlaza`
- [x] 2.5 Crear `FotoPlazaConfiguration`: FK a `PlazaParking`; índice en `(PlazaId, Orden)`
- [x] 2.6 Crear `PlanosParkingConfiguration`: índice único compuesto `(ParkingId, Planta)`; FK a `Parking`
- [x] 2.7 Crear `AnuncioVentaConfiguration`: índice único parcial `(PlazaId) WHERE Estado = 'ACTIVO'` (anotado con `HasFilter`); FK a `PlazaParking`
- [x] 2.8 Crear migración EF Core `AddOwnerProfilesAndSpots`

## 3. DTOs

- [x] 3.1 Crear `PropietarioDtos.cs` en `PlazaHub.Application.Contracts`: `CreatePropietarioRequest`, `UpdatePropietarioRequest`, `UpdatePropietarioMeRequest`, `PropietarioResponse` (incluye `NumPlazas`, `TieneCuenta`)
- [x] 3.2 Crear `SpotDtos.cs`: `CreateSpotRequest`, `UpdateSpotEstadoRequest` (incluye campos opcionales de `AnuncioVenta` al poner EN_VENTA), `UpdateDelegacionRequest`, `SpotResponse`, `SpotSummaryResponse`
- [x] 3.3 Crear `CaracteristicasDtos.cs`: `UpdateCaracteristicasRequest`, `CaracteristicasResponse`
- [x] 3.4 Crear `FotoDtos.cs`: `CreateFotoRequest`, `ReordenarFotosRequest` (array de `{Id, Orden}`), `FotoResponse`
- [x] 3.5 Crear `PlanoParkingDtos.cs`: `CreatePlanoRequest`, `PlanoResponse`
- [x] 3.6 Crear `AnuncioVentaDtos.cs`: `UpdateAnuncioVentaRequest`, `AnuncioVentaResponse`

## 4. API — PropietariosController

- [x] 4.1 Crear `PropietariosController` con `POST /api/v1/propietarios` (ADMIN): crear perfil, resolver si el email tiene usuario existente o enviar invitación; HTTP 201
- [x] 4.2 Implementar `GET /api/v1/propietarios` (ADMIN): listar propietarios del parking resuelto por tenant con `NumPlazas` y `TieneCuenta`
- [x] 4.3 Implementar `GET /api/v1/propietarios/{id}` (ADMIN): detalle de propietario; HTTP 404 si no pertenece al parking
- [x] 4.4 Implementar `PUT /api/v1/propietarios/{id}` (ADMIN): editar todos los campos
- [x] 4.5 Implementar `DELETE /api/v1/propietarios/{id}` (ADMIN): eliminar si no tiene plazas; HTTP 422 si tiene plazas
- [x] 4.6 Implementar `GET /api/v1/propietarios/me` (PROPIETARIO): devolver perfil propio sin el campo `Notas`
- [x] 4.7 Implementar `PUT /api/v1/propietarios/me` (PROPIETARIO): editar `Telefono`, `Iban`, `Direccion`; ignorar `Nif`, `NombreCompleto`, `Notas`

## 5. API — SpotsController

- [x] 5.1 Crear `SpotsController` con `POST /api/v1/spots` (ADMIN): crear plaza; HTTP 422 si `NumeroPlaza` duplicado en parking o `PropietarioId` de otro parking
- [x] 5.2 Implementar `GET /api/v1/spots` (ADMIN, GESTOR): listar todas las plazas del parking con filtros opcionales `?estado=&propietarioId=&flexHabilitada=`
- [x] 5.3 Implementar `GET /api/v1/spots/mias` (PROPIETARIO): listar solo las plazas del propietario autenticado
- [x] 5.4 Implementar `GET /api/v1/spots/{id}` (ADMIN, GESTOR, PROPIETARIO propietario de la plaza): detalle con características y fotos; HTTP 403 si PROPIETARIO consulta plaza ajena
- [x] 5.5 Implementar `DELETE /api/v1/spots/{id}` (ADMIN): eliminar si estado DISPONIBLE o MANTENIMIENTO; HTTP 422 si tiene contrato activo o estado no permitido
- [x] 5.6 Implementar `PATCH /api/v1/spots/{id}/estado` (ADMIN, PROPIETARIO, GESTOR según delegación): validar transición de estado; crear/cancelar `AnuncioVenta` al transicionar a/desde EN_VENTA; HTTP 422 si transición inválida
- [x] 5.7 Implementar `PATCH /api/v1/spots/{id}/delegacion` (PROPIETARIO, ADMIN): actualizar `DelegadaAGestor`

## 6. API — Características y Fotos

- [x] 6.1 Implementar `PUT /api/v1/spots/{id}/caracteristicas` (ADMIN, GESTOR con delegación, PROPIETARIO dueño): actualizar características; si caller es PROPIETARIO, ignorar `IndicacionesUbicacion` y no tocar `IndicacionesActualizadasPorId`; si ADMIN o GESTOR, registrar `IndicacionesActualizadasPorId`
- [x] 6.2 Implementar `POST /api/v1/spots/{id}/fotos` (ADMIN, PROPIETARIO dueño): añadir foto; HTTP 422 si hay 10 fotos ya
- [x] 6.3 Implementar `DELETE /api/v1/spots/{id}/fotos/{fotoId}` (ADMIN, PROPIETARIO dueño): eliminar foto
- [x] 6.4 Implementar `PUT /api/v1/spots/{id}/fotos/orden` (ADMIN, PROPIETARIO dueño): reordenar fotos con array `[{Id, Orden}]`

## 7. API — Planos y Anuncios de Venta

- [x] 7.1 Implementar `POST /api/v1/parkings/{parkingId}/planos` (ADMIN): crear o reemplazar plano de planta; HTTP 403 si el caller no es ADMIN
- [x] 7.2 Implementar `GET /api/v1/parkings/{parkingId}/planos` (autenticado del parking): listar planos ordenados por planta
- [x] 7.3 Implementar `DELETE /api/v1/parkings/{parkingId}/planos/{planoId}` (ADMIN)
- [x] 7.4 Implementar `GET /api/v1/spots/{id}/anuncio-venta` (ADMIN, GESTOR, PROPIETARIO dueño): devolver anuncio activo; HTTP 404 si no existe
- [x] 7.5 Implementar `PUT /api/v1/spots/{id}/anuncio-venta` (ADMIN, PROPIETARIO dueño): editar anuncio activo; HTTP 422 si no está en estado ACTIVO
- [x] 7.6 Implementar `GET /api/v1/spots/{id}/anuncio-venta/historial` (ADMIN, PROPIETARIO dueño): devolver todos los anuncios ordenados por `CreatedAt` descendente

## 8. Vinculación de propietario al activar cuenta

- [x] 8.1 Extender el handler de activación de `InvitacionRegistro` (Change 2) para que, si el rol de la invitación es `PROPIETARIO`, busque el `PropietarioProfile` con `Email` coincidente en el parking de la invitación y actualice su `UserId`

## 9. Seed y verificación local

- [x] 9.1 Extender `DatabaseSeeder`: crear 1 propietario de prueba (NIF: B12345678) con 2 plazas — una en estado `DISPONIBLE` con `CaracteristicasPlaza` completas, otra en `EN_VENTA` con `AnuncioVenta` activo; todo bajo el parking "barcelona"
- [x] 9.2 Aplicar la migración y verificar que el arranque y el seed funcionan sin cambios manuales
- [x] 9.3 Probar en Swagger: crear propietario, crear plaza, añadir foto, cambiar estado a EN_VENTA, editar anuncio, activar/revocar delegación al gestor, actualizar indicaciones de ubicación con rol GESTOR y verificar que PROPIETARIO no puede modificarlas
