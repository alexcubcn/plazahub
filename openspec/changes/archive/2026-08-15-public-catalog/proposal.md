## Why

El backend ya expone plazas en venta y en alquiler, pero no existe ninguna interfaz pública para que un potencial comprador o inquilino descubra el parking y sus plazas disponibles. Sin este change, la plataforma no tiene portada, el SEO es inexistente y el flujo de captación de leads (ContactoInteresCompra, SolicitudAlquiler futura) no tiene punto de entrada.

## What Changes

- **Nuevo**: Shell Angular del proyecto — routing raíz, layout público (header con logo del parking + nav, footer), guards y estructura de módulos
- **Nuevo**: Catálogo de alquiler (`/plazas/alquiler`) — listado de plazas DISPONIBLE con filtros por tipo de vehículo y planta; tarjeta con foto, número de plaza, planta, tipos de vehículo y dimensiones
- **Nuevo**: Catálogo de compra (`/plazas/comprar`) — listado de plazas EN_VENTA con los mismos filtros; tarjeta añade precio o "Consultar precio"
- **Nuevo**: Ficha de detalle de alquiler (`/plazas/alquiler/{id}`) — galería, características, plano con marcador, formulario de solicitud **placeholder** (activado en Change 7)
- **Nuevo**: Ficha de detalle de compra (`/plazas/comprar/{id}`) — mismo layout; formulario de `ContactoInteresCompra` **funcional**
- **Nuevo**: Página `/aparcar-ahora` — **placeholder** visible únicamente si el módulo FLEX está activo en el parking (activada en Change 12)
- **Nuevo**: SEO básico — `<title>` y `og:image` dinámicos por página usando Angular Meta
- **Nuevo**: `FeatureService` — servicio Angular que consulta los módulos activos del parking para mostrar/ocultar "Aparcar ahora" en el header

## Capabilities

### New Capabilities

- `public-catalog-shell`: Shell Angular, routing público, layout con header/footer, FeatureService para módulos premium
- `spot-listing-pages`: Páginas de listado de Alquiler y Compra con tarjetas, filtros y SEO
- `spot-detail-pages`: Fichas de detalle de plaza con galería, plano, características y formularios (compra funcional, alquiler placeholder)

### Modified Capabilities

*(ninguna — todo es nuevo en Angular)*

## Impact

- **Nuevo proyecto Angular** en `src/PlazaHub.Web/` — Angular CLI, Angular Material, estructura de módulos
- **Consume endpoints existentes**: `GET /api/v1/spots` (listado), `GET /api/v1/spots/{id}` (detalle), `GET /api/v1/spots/{id}/anuncio-venta` (precio), `POST /api/v1/anuncios-venta/{anuncioId}/contactos` (formulario compra), `GET /api/v1/parkings/{parkingId}/planos` (plano)
- **Nuevo endpoint de backend necesario**: `GET /api/v1/parkings/current` — devuelve info básica del parking resuelto por tenant (nombre, logo, módulos activos) para que Angular inicialice el header y el FeatureService. Se implementa en este change.
- **Sin cambios en dominio ni migraciones** — este change es puramente frontend + un endpoint de lectura
