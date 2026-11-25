## Why

Las plazas de parking tienen infraestructura de modelo (`FotoPlaza`) y endpoints de gestión de URLs, pero no existe ningún mecanismo para que ADMIN o PROPIETARIO suban imágenes reales desde la aplicación. El endpoint actual acepta una URL externa en lugar de un fichero, y no hay UI de gestión en ningún portal. Como resultado, todas las fichas del catálogo muestran la imagen por defecto y los anuncios de venta y alquiler pierden atractivo.

## What Changes

- **Nuevo endpoint de upload** `POST /api/v1/spots/{id}/fotos/upload` con `multipart/form-data` que recibe el fichero, lo guarda con `LocalFileStorageService` (subcarpeta `spots/`) y almacena la URL resultante en `FotoPlaza`.
- **Servicio de ficheros estáticos** en la API: la ruta `/uploads/...` sirve los ficheros guardados en el directorio de uploads.
- **Componente Angular de gestión de fotos** (`SpotFotosComponent`) reutilizable: lista de fotos actuales, botón de subida con preview, eliminación, reordenación (drag & drop o flechas).
- **Integración en portal Admin**: sección de fotos en la ficha de cada plaza (edición).
- **Integración en portal Propietario**: sección de fotos en "Mis plazas" → detalle de plaza.
- El `GaleriaComponent` existente no cambia — ya muestra las fotos correctamente cuando hay URLs almacenadas.

## Capabilities

### New Capabilities

- `spot-photo-upload`: Subida y gestión de fotos de plaza desde los portales Admin y Propietario. Incluye upload de fichero al servidor, servicio de estáticos, y UI con preview, eliminación y reordenación.

### Modified Capabilities

_(ninguna — los requisitos de visualización de fotos ya estaban cubiertos por `owner-profiles-spots`)_

## Impact

- **Backend**: nuevo endpoint en `SpotsController`, configuración de static files en `Program.cs`, validación de tipo MIME y tamaño (≤ 10 MB, solo imágenes).
- **Frontend**: nuevo componente `SpotFotosComponent` en `shared/`, integrado en `admin/plazas/` y `propietario/plazas/`.
- **Almacenamiento**: ficheros en `./uploads/{parkingSlug}/spots/{spotId}/`. En producción Coolify monta este directorio como volumen persistente.
- **Sin migración de base de datos**: la entidad `FotoPlaza` y la tabla ya existen.
- **Dependencias**: ninguna nueva librería — usa `IFileStorageService` existente y la API nativa de Angular para `FormData`.
