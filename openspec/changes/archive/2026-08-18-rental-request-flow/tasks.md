## 1. Dominio — Entidad SolicitudAlquiler

- [x] 1.1 Crear `SolicitudAlquiler` en `PlazaHub.Domain/Spots/`: `Id` (Guid), `ParkingId` (Guid, FK Parking), `PlazaId` (Guid, FK PlazaParking), `Nombre` (string, max 100), `Email` (string, max 256), `Telefono` (string, max 20), `Mensaje` (string?, max 500), `Estado` (string), `InvitacionId` (Guid?, FK InvitacionRegistro nullable), `CreatedAt` (DateTime UTC)
- [x] 1.2 Crear clase estática `EstadoSolicitud` con constantes: `Pendiente`, `Aprobada`, `Rechazada`, `Cancelada`

## 2. Persistencia — EF Core

- [x] 2.1 Añadir `DbSet<SolicitudAlquiler> SolicitudesAlquiler` en `AppDbContext`
- [x] 2.2 Crear `SolicitudAlquilerConfiguration`: tabla `SolicitudesAlquiler`; FK a `PlazaParking` (Restrict) y `Parking` (Restrict); FK nullable a `InvitacionesRegistro`; maxlength en campos string; índice en `(PlazaId, Estado)`; índice parcial único en `(PlazaId)` WHERE `Estado = 'APROBADA'` (via `HasFilter`)
- [x] 2.3 Registrar configuración en `AppDbContext.OnModelCreating`
- [x] 2.4 Crear migración EF Core: `dotnet ef migrations add AddRentalRequests --project src/PlazaHub.Infrastructure --startup-project src/PlazaHub.Api`

## 3. DTOs

- [x] 3.1 Crear `SolicitudAlquilerDtos.cs` en `PlazaHub.Application.Contracts`: `CreateSolicitudRequest` (Nombre, Email, Telefono, Mensaje?, PlazaId — usado por el endpoint autenticado de creación directa), `CreateSolicitudPublicaRequest` (Nombre, Email, Telefono, Mensaje? — sin PlazaId, lo toma del path), `CreateSolicitudDirectaRequest` (Nombre, Email, Telefono, Mensaje?, PlazaId, AprobacionInmediata: bool = false), `UpdateSolicitudEstadoRequest` (Estado), `SolicitudAlquilerResponse` (Id, PlazaId, Nombre, Email, Telefono, Mensaje, Estado, InvitacionId?, CreatedAt)

## 4. Email — Plantillas de notificación

- [x] 4.1 Crear `SolicitudAlquilerEmailBuilder` en `PlazaHub.Infrastructure/Email`: método `BuildNotificacionPropietario(destinatario, nombreSolicitante, email, telefono, mensaje?, numeroPlaza)` → `EmailMessage` en español con asunto "Nueva solicitud de alquiler — Plaza {numero}"
- [x] 4.2 Crear método `BuildConfirmacionSolicitante(destinatarioEmail, nombreSolicitante, numeroPlaza, conInvitacion, enlaceInvitacion?)` → `EmailMessage` en español con asunto "Tu solicitud ha sido aprobada — PlazaHub" (incluye enlace de activación si hay invitación)
- [x] 4.3 Crear método `BuildRechazoSolicitante(destinatarioEmail, nombreSolicitante, numeroPlaza)` → `EmailMessage` en español con asunto "Actualización de tu solicitud de alquiler — PlazaHub"

## 5. API — SolicitudesAlquilerController

- [x] 5.1 Crear `SolicitudesAlquilerController` con `POST /api/v1/spots/{spotId}/solicitudes-alquiler` (`[AllowAnonymous]`): validar que la plaza existe y pertenece al tenant; validar estado `DISPONIBLE`; crear `SolicitudAlquiler` con estado `PENDIENTE`; enviar email de notificación (propietario o gestor según delegación, fallback ADMIN); responder HTTP 201 con `SolicitudAlquilerResponse`
- [x] 5.2 Añadir `POST /api/v1/solicitudes-alquiler` (`[Authorize(Roles = "ADMIN,PROPIETARIO,GESTOR")]`): creación directa de solicitud por rol autenticado con `CreateSolicitudDirectaRequest`; verificar autorización por rol igual que en aprobación (GESTOR solo para plazas delegadas); si `AprobacionInmediata = true`, ejecutar flujo de aprobación completo en la misma transacción (sin enviar notificación al propietario/gestor — ellos son quien crea); responder HTTP 201
- [x] 5.3 Añadir `GET /api/v1/solicitudes-alquiler` (`[Authorize]`): filtro por rol — ADMIN devuelve todas las del parking; PROPIETARIO devuelve las de sus plazas; GESTOR devuelve las de plazas con `delegada_a_gestor = true`; parámetros opcionales `estado` y `plazaId`; orden `CreatedAt` DESC
- [x] 5.4 Añadir `GET /api/v1/solicitudes-alquiler/{id}` (`[Authorize]`): devuelve detalle de una solicitud aplicando las mismas restricciones de acceso por rol; HTTP 404 si no existe o no pertenece al tenant/rol
- [x] 5.5 Añadir `PATCH /api/v1/solicitudes-alquiler/{id}/estado` (`[Authorize]`): gestionar transiciones de estado según rol y reglas de negocio:
  - Solo `PENDIENTE → APROBADA|RECHAZADA` y `PENDIENTE|APROBADA → CANCELADA`
  - Verificar autorización por rol (ADMIN, PROPIETARIO de la plaza, GESTOR si delegada)
  - Al aprobar: verificar que no hay otra solicitud `APROBADA` para la misma plaza (HTTP 422 si hay)
  - Al aprobar sin cuenta existente: crear `InvitacionRegistro` (rol `INQUILINO`) y guardar `InvitacionId` en la solicitud; enviar email de confirmación con enlace
  - Al aprobar con cuenta existente: enviar email de confirmación sin enlace de invitación
  - Al rechazar: enviar email de rechazo al solicitante
  - Responder HTTP 200 con `SolicitudAlquilerResponse` actualizada

## 6. Helper — Resolución del destinatario de notificación

- [x] 6.1 Crear método privado (o clase helper) `ResolveNotificacionDestinatario(PlazaParking plaza)` en el controller: devuelve el email del `PropietarioProfile` si `delegada_a_gestor = false` y hay propietario; el email del `ApplicationUser` con rol `GESTOR` si `delegada_a_gestor = true`; el email del `ApplicationUser` con `Id = parking.AdminId` como fallback

## 7. Verificación local

- [x] 7.1 Verificar en Swagger: enviar solicitud anónima a una plaza `DISPONIBLE` del seed (A-01 o B-02); comprobar que se crea con estado `PENDIENTE`
- [x] 7.2 Verificar en Swagger: ADMIN crea solicitud directa con `aprobacionInmediata: true`; comprobar que la solicitud queda `APROBADA` e `InvitacionRegistro INQUILINO` creada en la BD
- [x] 7.3 Verificar en Swagger: ADMIN lista solicitudes, cambia una a `RECHAZADA`, comprobar estado resultante
- [x] 7.4 Verificar en Swagger: ADMIN aprueba una solicitud pública; comprobar que se crea `InvitacionRegistro` con `rol_destino = INQUILINO` en la BD
- [x] 7.5 Verificar que intentar aprobar una segunda solicitud para la misma plaza devuelve HTTP 422
