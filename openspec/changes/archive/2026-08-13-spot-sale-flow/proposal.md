## Why

Con el Change 4 las plazas pueden ponerse EN_VENTA y tener un AnuncioVenta activo, pero no existe ningún mecanismo para que un comprador exprese su interés ni para que el ADMIN ejecute la transferencia legal de la titularidad. Sin este change, el ciclo de venta queda incompleto: el propietario no recibe leads y la plataforma no registra quién es el nuevo dueño.

## What Changes

- **Nuevo**: Entidad `ContactoInteresCompra` — formulario público (sin cuenta) vinculado a un `AnuncioVenta` activo. Estados: `PENDIENTE | CONTACTADO | DESCARTADO`.
- **Nuevo**: Notificación por email al propietario (SendGrid) cuando llega un nuevo contacto de interés.
- **Nuevo**: Endpoints ADMIN para listar y gestionar contactos de interés de un anuncio.
- **Nuevo**: Flujo de transferencia de titularidad gestionado por ADMIN (`POST /api/v1/spots/{id}/transferencia`): reasigna la plaza a un nuevo `PropietarioProfile` (existente o creado en el momento), marca el `AnuncioVenta` activo como `VENDIDA`, deja la plaza en estado `DISPONIBLE` bajo el nuevo propietario, y envía invitación al nuevo propietario si aún no tiene cuenta.
- **Nuevo**: Caso de venta externa — mismo endpoint de transferencia, sin `ContactoInteresCompra` vinculado; el ADMIN puede indicar los datos del comprador directamente.
- **Modificado**: `AnuncioVenta` incorpora la transición `ACTIVO → VENDIDA`, que solo se dispara desde el flujo de transferencia de titularidad.

## Capabilities

### New Capabilities

- `buyer-interest`: Gestión de contactos de interés de compra. Incluye el formulario público, notificación al propietario, y panel de ADMIN para gestionar el estado de cada contacto.
- `ownership-transfer`: Transferencia de titularidad de una plaza por el ADMIN. Cubre venta interna (con `ContactoInteresCompra` previo) y venta externa (sin historial en plataforma). Incluye onboarding del nuevo propietario vía invitación.

### Modified Capabilities

- `spot-sale-listing`: Añadir el requisito de la transición `ACTIVO → VENDIDA` del `AnuncioVenta`, disparada únicamente por el flujo de transferencia de titularidad.

## Impact

- **Backend nuevas entidades**: `ContactoInteresCompra` (con migración EF Core).
- **Backend nuevos endpoints**: `POST /api/v1/anuncios-venta/{anuncioId}/contactos` (público), `GET /api/v1/spots/{id}/anuncio-venta/contactos` (ADMIN), `PATCH /api/v1/anuncios-venta/{anuncioId}/contactos/{contactoId}` (ADMIN), `POST /api/v1/spots/{id}/transferencia` (ADMIN/SUPER_ADMIN).
- **Email**: nueva plantilla SendGrid para notificación de contacto de interés al propietario.
- **Sin cambios en Angular** — el catálogo público y el formulario de interés de compra se construirán en el Change 6.
- **Sin pasarela de pago** — la negociación y el pago ocurren fuera de la plataforma; la transferencia es puramente administrativa.
