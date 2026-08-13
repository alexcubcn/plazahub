## 1. Dominio — Entidad ContactoInteresCompra

- [x] 1.1 Crear `ContactoInteresCompra` en `PlazaHub.Domain.Spots`: `Id` (Guid), `AnuncioVentaId` (Guid, FK), `Nombre` (string), `Email` (string), `Telefono` (string), `Mensaje` (string?, max 500), `Estado` (string: PENDIENTE|CONTACTADO|DESCARTADO)
- [x] 1.2 Crear clase estática `EstadoContacto` con constantes: `Pendiente`, `Contactado`, `Descartado`

## 2. Persistencia — EF Core

- [x] 2.1 Añadir `DbSet<ContactoInteresCompra>` en `AppDbContext`
- [x] 2.2 Crear `ContactoInteresCompraConfiguration`: tabla `ContactosInteresCompra`; FK a `AnuncioVenta` (Cascade); índice en `(AnuncioVentaId, Estado)`; maxlength en todos los campos string
- [x] 2.3 Crear migración EF Core `AddBuyerInterestAndOwnershipTransfer`

## 3. DTOs

- [x] 3.1 Crear `ContactoInteresCompraDtos.cs` en `PlazaHub.Application.Contracts`: `CreateContactoRequest` (Nombre, Email, Telefono, Mensaje?), `UpdateContactoEstadoRequest` (Estado), `ContactoInteresCompraResponse` (Id, AnuncioVentaId, Nombre, Email, Telefono, Mensaje, Estado, CreatedAt)
- [x] 3.2 Crear `TransferenciaDtos.cs`: `TransferenciaRequest` (NuevoPropietarioId: Guid?, NuevoPropietario: NuevoPropietarioData?, ContactoInteresId: Guid?), `NuevoPropietarioData` (NombreCompleto, Nif, Telefono, Email, Iban?, Direccion?), `TransferenciaResponse` (PlazaId, NuevoPropietarioId, AnuncioVentaId, AnuncioEstado, PlazaEstado)

## 4. Email — Plantilla de notificación

- [x] 4.1 Crear método `ContactoInteresEmailBuilder.Build(...)` en `PlazaHub.Infrastructure.Email`: recibe el email del propietario, nombre del interesado, email, teléfono, mensaje y nombre de la plaza; devuelve `EmailMessage` con asunto y cuerpo en español

## 5. API — ContactosController (endpoint público)

- [x] 5.1 Crear `ContactosInteresController` con `POST /api/v1/anuncios-venta/{anuncioId}/contactos` (`[AllowAnonymous]`): validar que el anuncio existe y está `ACTIVO`; crear `ContactoInteresCompra` con estado `PENDIENTE`; enviar email al propietario vía `IEmailService`; responder HTTP 201
- [x] 5.2 Añadir `GET /api/v1/spots/{id}/anuncio-venta/contactos` en `SpotsController` (`[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`): listar todos los `ContactoInteresCompra` del anuncio activo de la plaza, ordenados por `CreatedAt` descendente; HTTP 404 si no hay anuncio activo
- [x] 5.3 Añadir `PATCH /api/v1/anuncios-venta/{anuncioId}/contactos/{contactoId}` en `ContactosInteresController` (`[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`): actualizar estado del contacto a `CONTACTADO` o `DESCARTADO`; HTTP 404 si no existe; HTTP 422 si estado inválido

## 6. API — Transferencia de titularidad

- [x] 6.1 Añadir `POST /api/v1/spots/{id}/transferencia` en `SpotsController` (`[Authorize(Roles = "ADMIN,SUPER_ADMIN")]`):
  - Validar que la plaza existe y pertenece al parking del tenant
  - Validar que la plaza está en estado `EN_VENTA`
  - Validar que `NuevoPropietarioId` y `NuevoPropietario` son mutuamente excluyentes (HTTP 400 si ambos presentes)
  - Si `NuevoPropietarioId`: verificar que el `PropietarioProfile` pertenece al mismo parking
  - Si `NuevoPropietario`: verificar que el NIF no está duplicado en el parking; crear nuevo `PropietarioProfile`; si su email no tiene `ApplicationUser`, crear `InvitacionRegistro` con rol `PROPIETARIO` y enviar invitación
  - En una sola transacción: reasignar `PlazaParking.PropietarioId`, cambiar estado de plaza a `DISPONIBLE`, marcar `AnuncioVenta` activo como `VENDIDA`
  - Si `ContactoInteresId` presente: actualizar ese contacto a `CONTACTADO` si está en `PENDIENTE`
  - Responder HTTP 200 con `TransferenciaResponse`

## 7. Seed y verificación local

- [x] 7.1 Verificar en Swagger: enviar contacto de interés anónimo a la plaza A-02 (EN_VENTA del seed), comprobar que se crea con estado `PENDIENTE`
- [x] 7.2 Verificar en Swagger: ADMIN lista contactos de A-02, cambia uno a `CONTACTADO`, otro a `DESCARTADO`
- [x] 7.3 Verificar en Swagger: ADMIN ejecuta transferencia de A-02 a un nuevo propietario con datos inline; comprobar que plaza queda `DISPONIBLE`, anuncio queda `VENDIDA`, y se envía invitación
