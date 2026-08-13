# Capability: Buyer Interest

## Purpose

Gestión de contactos de interés de compra (`ContactoInteresCompra`) vinculados a un `AnuncioVenta` activo. Permite a cualquier usuario (sin cuenta) expresar interés en una plaza en venta, notifica al propietario por email y proporciona al ADMIN las herramientas para gestionar el ciclo de vida de cada contacto.

## Requirements

### Requirement: Usuario público puede expresar interés en comprar una plaza

El sistema SHALL permitir a cualquier usuario (sin cuenta) enviar un `ContactoInteresCompra` vinculado a un `AnuncioVenta` activo mediante `POST /api/v1/anuncios-venta/{anuncioId}/contactos`. Campos requeridos: `nombre` (string), `email` (string, formato válido), `telefono` (string). Campo opcional: `mensaje` (string, max 500 chars). El sistema SHALL enviar un email vía SendGrid al propietario de la plaza con los datos de contacto del interesado. El estado inicial del contacto es `PENDIENTE`. La negociación ocurre fuera de la plataforma.

#### Scenario: Enviar contacto de interés correctamente

- **WHEN** un usuario anónimo hace `POST /api/v1/anuncios-venta/{anuncioId}/contactos` con `nombre`, `email` y `telefono` válidos
- **THEN** el sistema crea `ContactoInteresCompra` con estado `PENDIENTE`, envía email de notificación al propietario de la plaza, y responde HTTP 201

#### Scenario: Anuncio no existe o no está activo

- **WHEN** se envía un contacto a un `anuncioId` que no existe o cuyo `AnuncioVenta` no tiene estado `ACTIVO`
- **THEN** el sistema responde HTTP 404

#### Scenario: Email con formato inválido

- **WHEN** se envía un contacto con un `email` con formato inválido
- **THEN** el sistema responde HTTP 400 con detalle del campo inválido

### Requirement: ADMIN puede listar y gestionar contactos de interés de un anuncio

El sistema SHALL permitir al ADMIN (y al PROPIETARIO de la plaza) listar todos los `ContactoInteresCompra` de un anuncio mediante `GET /api/v1/spots/{id}/anuncio-venta/contactos`, ordenados por `created_at` descendente. El ADMIN SHALL poder cambiar el estado de un contacto a `CONTACTADO` o `DESCARTADO` mediante `PATCH /api/v1/anuncios-venta/{anuncioId}/contactos/{contactoId}`.

#### Scenario: ADMIN lista contactos de un anuncio con varios interesados

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta/contactos` y existen tres contactos en distintos estados
- **THEN** el sistema devuelve los tres contactos ordenados por `created_at` descendente con su estado actual; HTTP 200

#### Scenario: ADMIN marca contacto como CONTACTADO

- **WHEN** ADMIN hace `PATCH /api/v1/anuncios-venta/{anuncioId}/contactos/{contactoId}` con `{ "estado": "CONTACTADO" }`
- **THEN** el sistema actualiza el estado del contacto a `CONTACTADO` y responde HTTP 200

#### Scenario: ADMIN descarta un contacto

- **WHEN** ADMIN hace `PATCH /api/v1/anuncios-venta/{anuncioId}/contactos/{contactoId}` con `{ "estado": "DESCARTADO" }`
- **THEN** el sistema actualiza el estado del contacto a `DESCARTADO` y responde HTTP 200

#### Scenario: Lista vacía si no hay contactos

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta/contactos` y no hay contactos registrados
- **THEN** el sistema devuelve array vacío; HTTP 200
