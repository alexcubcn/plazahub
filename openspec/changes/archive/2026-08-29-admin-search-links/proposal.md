## Why

El portal de administración carece de buscadores y navegación cruzada entre entidades: con 350+ plazas el administrador no puede localizar una plaza por número ni un propietario por nombre sin hacer scroll. Tampoco es posible navegar directamente desde una plaza a la ficha del propietario, ni ver quién ocupa una plaza alquilada ni ir desde un propietario a sus plazas filtradas.

## What Changes

- **Buscador en Plazas**: campo de texto en la cabecera de `/admin/plazas` que filtra en tiempo real por número de plaza (filtrado client-side sobre los datos ya cargados).
- **Buscador en Propietarios**: campo de texto en `/admin/propietarios` que filtra por nombre y apellidos (client-side).
- **Navegación Propietario → Plazas**: el chip "N plazas" en la tarjeta del propietario redirige a `/admin/plazas?propietarioId=xxx`, donde la vista de plazas pre-aplica ese filtro al cargar.
- **Enlace Propietario desde Plaza**: el nombre del propietario en la tarjeta de plaza es un enlace clickable que navega a `/admin/propietarios/:id`.
- **Ficha de Propietario** (`/admin/propietarios/:id`): nueva página de detalle con datos personales, lista de plazas asignadas y acceso directo a sus contratos activos.
- **Inquilino en Plaza Alquilada**: enriquecer el endpoint `GET /api/v1/spots` para devolver `inquilinoId` y `nombreInquilino` cuando `estado = ALQUILADA`, y mostrarlo en la tarjeta con link a contratos.

## Capabilities

### New Capabilities

- `admin-search-navigation`: Búsqueda, filtrado y navegación cruzada en el portal de administración entre Plazas, Propietarios y sus entidades relacionadas.

### Modified Capabilities

_(Ningún cambio de requisitos en specs existentes — esta es una mejora de UX puramente en el portal admin ya especificado.)_

## Impact

- **Backend**: `GET /api/v1/spots` — añadir `inquilinoId?` y `nombreInquilino?` al DTO de respuesta (join con `ContratoAlquiler` activo). Sin breaking change: campos opcionales.
- **Frontend**: `plazas.component.ts` — buscador por número + filtro por `propietarioId` via query param + chip de propietario clickable + chip de inquilino para ALQUILADA.
- **Frontend**: `propietarios.component.ts` — buscador por nombre + chip "N plazas" clickable.
- **Frontend**: nueva ruta `/admin/propietarios/:id` + nuevo componente `PropietarioFichaComponent`.
- **Routing**: `admin.routes.ts` — nueva entrada para la ficha de propietario.
- **No hay cambios de base de datos** (datos ya existen, solo enriquecemos DTOs y añadimos rutas Angular).
