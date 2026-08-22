## 1. Dominio — Entidad ContratoAlquiler

- [x] 1.1 Crear `ContratoAlquiler` en `PlazaHub.Domain/Spots/`: `Id` (Guid), `ParkingId` (Guid), `PlazaId` (Guid, FK PlazaParking), `InquilinoId` (string, FK ApplicationUser), `SolicitudId` (Guid?, FK SolicitudAlquiler nullable), `FechaInicio` (DateTime UTC), `FechaFin` (DateTime? UTC), `PrecioMensual` (decimal), `Estado` (string), `NotasInternas` (string?, max 1000)
- [x] 1.2 Crear clase estática `EstadoContrato` con constantes: `Activo`, `Finalizado`, `Cancelado`

## 2. Persistencia — EF Core

- [x] 2.1 Añadir `DbSet<ContratoAlquiler> ContratosAlquiler` en `AppDbContext`
- [x] 2.2 Crear `ContratoAlquilerConfiguration`: tabla `ContratosAlquiler`; FK a `PlazaParking` (Restrict), `Parking` (Restrict), `SolicitudAlquiler` (SetNull, nullable); `InquilinoId` string FK a `AspNetUsers`; `PrecioMensual` con precisión (18,2); maxlength `NotasInternas` 1000; índice en `(PlazaId, Estado)`; índice parcial único en `(PlazaId)` WHERE `Estado = 'ACTIVO'` (via `HasFilter`)
- [x] 2.3 Crear migración EF Core: `dotnet ef migrations add AddRentalContracts --project src/PlazaHub.Infrastructure --startup-project src/PlazaHub.Api`

## 3. DTOs

- [x] 3.1 Crear `ContratoAlquilerDtos.cs` en `PlazaHub.Application.Contracts`: `CreateContratoRequest` (PlazaId, InquilinoId, SolicitudId?, FechaInicio, FechaFin?, PrecioMensual, NotasInternas?), `UpdateContratoRequest` (PrecioMensual?, FechaFin?, NotasInternas?), `UpdateContratoEstadoRequest` (Estado), `ContratoAlquilerResponse` (Id, PlazaId, NumeroPlaza, InquilinoId, NombreInquilino, SolicitudId?, FechaInicio, FechaFin?, PrecioMensual, Estado, NotasInternas?, CreatedAt)

## 4. API — ContratosAlquilerController

- [x] 4.1 Crear `ContratosAlquilerController` con `POST /api/v1/contratos` (`[Authorize(Roles = "SUPER_ADMIN,ADMIN,PROPIETARIO,GESTOR")]`): validar plaza DISPONIBLE en el tenant; validar `InquilinoId` es `ApplicationUser` con rol `INQUILINO` del mismo parking; verificar autorización por rol (ADMIN/SUPER_ADMIN siempre, PROPIETARIO de la plaza, GESTOR si `delegada_a_gestor = true`); si `SolicitudId` presente, verificar que pertenece a la plaza y está `APROBADA`; verificar que no hay contrato ACTIVO para la plaza; crear `ContratoAlquiler` con estado `ACTIVO`; cambiar estado de `PlazaParking` a `ALQUILADA`; responder HTTP 201
- [x] 4.2 Añadir `GET /api/v1/contratos` (`[Authorize]`): filtro por rol — ADMIN/SUPER_ADMIN devuelve todos del parking; PROPIETARIO devuelve los de sus plazas; GESTOR devuelve los de plazas con `delegada_a_gestor = true`; parámetros opcionales `estado` y `plazaId`; orden `FechaInicio` DESC
- [x] 4.3 Añadir `GET /api/v1/contratos/mio` (`[Authorize(Roles = "INQUILINO")]`): devuelve el contrato ACTIVO del `ApplicationUser` autenticado; HTTP 404 si no tiene contrato activo
- [x] 4.4 Añadir `GET /api/v1/contratos/{id}` (`[Authorize]`): detalle con mismas restricciones de acceso por rol que el listado; HTTP 404 si no existe o no pertenece al tenant/rol
- [x] 4.5 Añadir `PATCH /api/v1/contratos/{id}` (`[Authorize]`): actualizar `PrecioMensual`, `FechaFin` y/o `NotasInternas`; solo si contrato `ACTIVO`; verificar autorización por rol; HTTP 200
- [x] 4.6 Añadir `PATCH /api/v1/contratos/{id}/estado` (`[Authorize]`): transiciones `ACTIVO → FINALIZADO` y `ACTIVO → CANCELADO`; verificar autorización por rol; al finalizar/cancelar cambiar `PlazaParking` a `DISPONIBLE` en la misma transacción; HTTP 200

## 5. Validación en SpotsController — rechazar transición manual a ALQUILADA

- [x] 5.1 En `SpotsController.UpdateEstado` (o el método equivalente que gestiona `PATCH /api/v1/spots/{id}/estado`), añadir rechazo explícito si `nuevoEstado == "ALQUILADA"`: devolver HTTP 422 con mensaje "Este estado solo lo gestiona el sistema al crear un contrato de alquiler"

## 6. Verificación local

- [x] 6.1 Verificar en Swagger: SUPER_ADMIN crea contrato para plaza A-01 (DISPONIBLE) con un inquilino existente; comprobar que la plaza pasa a `ALQUILADA` y el contrato queda `ACTIVO`
- [x] 6.2 Verificar en Swagger: intentar crear segundo contrato para la misma plaza → HTTP 422
- [x] 6.3 Verificar en Swagger: `GET /api/v1/contratos` devuelve el contrato creado
- [x] 6.4 Verificar en Swagger: `PATCH /api/v1/contratos/{id}/estado` con `FINALIZADO` → contrato FINALIZADO y plaza vuelve a `DISPONIBLE`
- [x] 6.5 Verificar en Swagger: intentar `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "ALQUILADA" }` → HTTP 422
