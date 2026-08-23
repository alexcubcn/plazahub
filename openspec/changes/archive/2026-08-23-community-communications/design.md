## Context

El change añade cuatro capacidades de comunidad al parking: comunicados con trazabilidad de lectura, gestión de reuniones con RSVP y actas, repositorio de documentos con versiones, y directorio de contactos. Todos los datos siguen el patrón multi-tenant existente: filtrados por `parking_id` obtenido de `ICurrentParkingContext`. La plataforma ya tiene SendGrid configurado, JWT, roles y EF Core; este change reutiliza toda esa infraestructura.

El MVP de almacenamiento de ficheros es disco local en el VPS (Coolify), sin S3. El directorio configurable de uploads está en `appsettings.json` bajo `FileStorage:BasePath`.

## Goals / Non-Goals

**Goals:**
- Comunicados con notificación SendGrid y trazabilidad de lectura individual
- Reuniones con RSVP (asistencia propietario), acta posterior y notificación al publicarla
- Repositorio de documentos con versiones históricas, acceso a la versión vigente y descarga directa
- Directorio de contactos de servicio: CRUD por ADMIN, lectura para todos los roles autenticados

**Non-Goals:**
- Chat o mensajería bidireccional entre usuarios
- Almacenamiento en S3 / blob storage externo (diferido a post-MVP)
- Comentarios en comunicados o reuniones
- Firmas electrónicas de actas
- Notificaciones in-app push (solo email SendGrid en este change)
- Votaciones en reuniones (reservado para change futuro si se necesita)

## Decisions

### D1 — Almacenamiento de ficheros: disco local con ruta configurable
**Decisión**: guardar los ficheros en disco bajo `{FileStorage:BasePath}/{parking_slug}/{tipo}/{filename}`. Se crea una interfaz `IFileStorageService` con implementación `LocalFileStorageService` para facilitar migrar a S3 en el futuro sin tocar los controladores.

**Alternativa descartada**: S3 en MVP. Añade complejidad de credenciales, permisos de bucket y coste variable. Para el volumen esperado (documentos de una comunidad de <400 plazas), el disco del VPS es suficiente y simplifica el despliegue en Coolify.

**Tradeoff**: si el VPS falla sin backup, se pierden los ficheros. Mitigación: script de backup diario en Coolify del directorio de uploads.

---

### D2 — Trazabilidad de lectura de comunicados: tabla `LecturaComunicado`
**Decisión**: una fila por (comunicado_id, user_id) con `fecha_lectura`. El endpoint `GET /api/v1/comunicados` hace un LEFT JOIN con las lecturas del usuario autenticado para devolver `leido: bool` por comunicado.

**Alternativa descartada**: campo de lectura en el comunicado (solo cuenta total, sin saber quién). No permite mostrar al propietario si ya lo ha leído.

---

### D3 — Estados de Reunión
Ciclo de vida: `CONVOCADA → CELEBRADA | CANCELADA`.
- Al crear: `CONVOCADA`.
- Al publicar acta: `CELEBRADA`.
- Al cancelar: `CANCELADA` + notificación SendGrid a asistentes confirmados.

No hay estado intermedio "EN_CURSO" — no añade valor para este MVP.

---

### D4 — Versiones de documentos: entidad separada `VersionDocumento`
**Decisión**: `DocumentoComunidad` tiene N `VersionDocumento`. El documento tiene un campo `versionVigenteId` (FK a la última versión). Así `GET /api/v1/documentos` devuelve el listado sin necesidad de subquery para la versión actual.

**Alternativa descartada**: tabla única con `version_numero` y soft-delete de versiones antiguas. Más simple pero dificulta reconstruir el historial completo.

---

### D5 — Subida de ficheros: `multipart/form-data` directo al endpoint
Para documentos, el cliente envía `multipart/form-data` con metadatos + fichero en un solo POST. El controlador usa `IFormFile`. Tamaño máximo: 20MB (configurable en `appsettings.json` bajo `FileStorage:MaxFileSizeMb`).

**Limitación**: para ficheros mayores en el futuro se necesitaría upload pre-signed URL o chunked upload. No aplica al MVP.

---

### D6 — Directorio de contactos: sin soft-delete, con flag `activo`
Las entradas del directorio tienen `activo: bool`. Desactivar oculta la entrada del listado público pero la conserva en BD. El ADMIN puede reactivar o borrar permanentemente. Este patrón es coherente con otros flags de activación en el dominio (propietarios activos, contratos activos).

## Risks / Trade-offs

- **Disco lleno en VPS** → los documentos de comunidad pueden acumularse. Mitigación: límite de tamaño por fichero (20MB) y monitorización de espacio en disco en Coolify.
- **Emails masivos bloqueados por SendGrid** → si hay parkings con muchos propietarios, un comunicado puede disparar muchos emails simultáneos. Mitigación: el `BackgroundService` de notificaciones ya existente en community-finances introduce un patrón de cola; para este change se envía de forma síncrona (MVP) dado el volumen esperado (<400 destinatarios). Se puede migrar a cola si hay problemas.
- **Ficheros huérfanos en disco** → si una transacción DB falla tras guardar el fichero, queda el fichero sin registro. Mitigación: guardar el fichero primero, crear el registro en BD; si falla BD, borrar el fichero en el bloque `catch`.

## Migration Plan

1. Añadir migración EF Core `AddCommunityCommsAndDirectory` con las nuevas tablas.
2. Crear directorio `{FileStorage:BasePath}` en el VPS si no existe (el servicio lo crea automáticamente al primer upload con `Directory.CreateDirectory`).
3. Sin migración de datos: las entidades son completamente nuevas.
4. Rollback: revertir migración con `dotnet ef database update <migration_anterior>` y eliminar los ficheros del directorio de uploads.
