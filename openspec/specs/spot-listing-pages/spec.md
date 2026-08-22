# Spec: spot-listing-pages

## Purpose

Páginas de listado del catálogo público: plazas en alquiler (`/plazas/alquiler`) y plazas en venta (`/plazas/comprar`), con filtros por tipo de vehículo y planta, y SEO básico.

---

## Requirements

### Requirement: Página de listado de plazas en alquiler

El sistema SHALL disponer de una página Angular en `/plazas/alquiler` que muestre las plazas en estado `DISPONIBLE` del parking actual. Las plazas se obtienen de `GET /api/v1/spots?estado=DISPONIBLE`. Cada tarjeta SHALL mostrar: foto principal (o placeholder si no hay foto), número de plaza, planta, iconos de tipos de vehículo admitidos, dimensiones (`largo × ancho`) y badge de estado. La página SHALL filtrar por tipo de vehículo y planta mediante controles en la parte superior. No hay paginación en este change; se muestran todas las plazas que devuelve el endpoint.

#### Scenario: Listado muestra plazas disponibles con filtro de tipo de vehículo

- **WHEN** el usuario accede a `/plazas/alquiler` y aplica el filtro "Moto"
- **THEN** la lista se actualiza para mostrar solo las plazas cuyo campo `tiposVehiculo` incluye `MOTO`; las tarjetas que no coinciden desaparecen

#### Scenario: Listado muestra plazas disponibles con filtro de planta

- **WHEN** el usuario selecciona "Planta -1" en el filtro de planta
- **THEN** la lista muestra solo las plazas de `planta = -1`

#### Scenario: Sin plazas disponibles

- **WHEN** el endpoint devuelve array vacío
- **THEN** la página muestra el componente de estado vacío con icono, título y mensaje descriptivo

#### Scenario: Click en tarjeta navega a ficha de detalle

- **WHEN** el usuario hace click en una tarjeta de plaza en `/plazas/alquiler`
- **THEN** la aplicación navega a `/plazas/alquiler/{id}` de esa plaza

### Requirement: Página de listado de plazas en venta

El sistema SHALL disponer de una página Angular en `/plazas/comprar` que muestre las plazas en estado `EN_VENTA` del parking actual. Se consume `GET /api/v1/spots?estado=EN_VENTA`. Las tarjetas SHALL mostrar los mismos campos que el listado de alquiler más el precio: si `visibilidad_precio = "PUBLICO"` muestra el precio formateado en euros; si `visibilidad_precio = "CONSULTAR"` muestra "Consultar precio". La página comparte los mismos filtros (tipo de vehículo, planta) que el listado de alquiler.

#### Scenario: Tarjeta en venta con precio público

- **WHEN** el usuario accede a `/plazas/comprar` y una plaza tiene `visibilidad_precio = "PUBLICO"` y `precio_venta = 15000`
- **THEN** la tarjeta muestra "15.000 €"

#### Scenario: Tarjeta en venta con precio consultar

- **WHEN** una plaza tiene `visibilidad_precio = "CONSULTAR"`
- **THEN** la tarjeta muestra "Consultar precio" en lugar de un importe

#### Scenario: Click en tarjeta navega a ficha de detalle de compra

- **WHEN** el usuario hace click en una tarjeta de plaza en `/plazas/comprar`
- **THEN** la aplicación navega a `/plazas/comprar/{id}` de esa plaza

### Requirement: SEO básico en páginas de listado

El sistema SHALL establecer `<title>` y las metaetiquetas `og:title` y `og:description` dinámicamente para cada página de listado mediante el servicio `Meta` de Angular. Los valores SHALL incluir el nombre del parking obtenido de `GET /api/v1/parkings/current`.

#### Scenario: Title dinámico en listado de alquiler

- **WHEN** el usuario accede a `/plazas/alquiler` para el parking "barcelona"
- **THEN** el `<title>` del documento es "Plazas en alquiler — Barcelona" (usando el slug del parking)
