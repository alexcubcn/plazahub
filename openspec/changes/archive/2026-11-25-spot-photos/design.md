## Context

La entidad `FotoPlaza` y los endpoints de gestión (añadir URL, eliminar, reordenar) ya existen desde el change `owner-profiles-spots`. El gap es que el endpoint `POST /api/v1/spots/{id}/fotos` acepta una URL arbitraria en lugar de un fichero real. El `LocalFileStorageService` está implementado y en producción para documentos e incidencias, pero no está conectado a fotos de plazas.

En el frontend existe `GaleriaComponent` que ya muestra fotos cuando hay URLs almacenadas. No hay ningún componente de gestión (upload/delete/reorder).

## Goals / Non-Goals

**Goals:**
- Permitir subir imágenes reales desde browser → servidor → DB
- Servir esas imágenes vía HTTP estático
- UI de gestión en portal Admin y Propietario
- Validación de MIME type y tamaño en backend

**Non-Goals:**
- Redimensionado o compresión de imágenes (post-MVP)
- Almacenamiento en cloud (S3/Azure Blob) — se pospone para escala; el `IFileStorageService` hace que sea un cambio de implementación sin tocar nada más
- Marca de agua o firma de URLs
- CDN

## Decisions

### 1. Nuevo endpoint `upload` en lugar de modificar el existente

El endpoint actual `POST /api/v1/spots/{id}/fotos` acepta `[FromBody] CreateFotoRequest { Url }` y sigue siendo útil para seeds o testing. Se añade `POST /api/v1/spots/{id}/fotos/upload` que acepta `IFormFile` y delega en `LocalFileStorageService`. Ambos conviven.

**Alternativa descartada:** reemplazar el endpoint existente por uno multipart — rompe el seeder y complica los tests de integración.

### 2. Ruta de almacenamiento: `{basePath}/{parkingSlug}/spots/{spotId}/{uuid}.{ext}`

Consistente con el patrón ya usado para documentos (`{basePath}/{parkingSlug}/documentos/`) e incidencias (`{basePath}/{parkingSlug}/incidencias/`). Agrupa por spot para facilitar borrado por lotes si una plaza se elimina en el futuro.

### 3. Static files via `app.UseStaticFiles` con `PhysicalFileProvider`

ASP.NET Core sirve ficheros estáticos de forma nativa. Se registra un `StaticFilesOptions` apuntando al `BasePath` del storage, con `RequestPath = "/uploads"`. Coste cero, sin dependencias adicionales.

**Alternativa descartada:** endpoint controller que lea el fichero con `FileStream` — innecesariamente pesado para servir estáticos.

### 4. Validación en controller, no en middleware

La validación de MIME type (`image/jpeg`, `image/png`, `image/webp`) y tamaño (≤ 10 MB) se hace en el propio action method antes de llamar al storage service. Coherente con el patrón del resto de controllers.

### 5. SpotFotosComponent: componente Angular reutilizable en `shared/`

Un solo componente que recibe `[spotId]` como input y gestiona de forma autónoma el estado de fotos (carga, subida, eliminación, reordenación). Se integra en `admin/plazas/ficha/` y en `propietario/plazas/detalle/` sin duplicar lógica.

La reordenación se implementa con botones de subir/bajar (flechas) en lugar de drag & drop — menor complejidad, funcional en móvil, sin dependencias adicionales.

## Risks / Trade-offs

- **Espacio en disco sin límite de quota por parking** → Mitigación: límite de 10 fotos × 10 MB = 100 MB máx. por plaza. Monitorización de disco en Coolify como medida operativa.
- **Ficheros huérfanos si falla la DB tras guardar el fichero** → Mitigación: se guarda primero en DB; si falla el storage, el controller devuelve error y no hay huérfano. Si falla la DB después del storage, queda un fichero sin referencia — aceptable para MVP, se puede añadir un job de limpieza post-MVP.
- **Sin autenticación en la ruta `/uploads/`** → Las URLs son predecibles si se conoce el parkingSlug + spotId + UUID. Para el MVP es aceptable: las fotos son contenido marketing semi-público. Se puede añadir firma de URLs en el futuro.

## Migration Plan

1. Añadir static files middleware en `Program.cs`
2. Añadir endpoint `upload` en `SpotsController`
3. Ajustar el endpoint `DELETE` existente para borrar también el fichero físico (actualmente solo borra la fila DB)
4. Crear `SpotFotosComponent` Angular
5. Integrar en ficha de plaza del portal Admin
6. Integrar en detalle de plaza del portal Propietario
7. No hay migración de base de datos

**Rollback:** revertir los cambios de código. Los ficheros ya subidos permanecen en disco pero no causan daño.

## Open Questions

_(ninguna — el diseño es completo para MVP)_
