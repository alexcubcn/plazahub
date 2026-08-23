## Why

Con el módulo de finanzas de comunidad ya activo, los propietarios e inquilinos tienen visibilidad económica pero carecen de canal de comunicación formal con el ADMIN: no pueden recibir circulares ni convocatorias de reunión, no tienen acceso a los documentos oficiales del parking (estatutos, reglamento, actas), y no existe un directorio de contactos de proveedores al que acudir ante una incidencia fuera del horario del gestor. Esto obliga al ADMIN a comunicarse por WhatsApp/email personales, sin trazabilidad ni historial centralizado.

## What Changes

- **`Comunicado`**: el ADMIN (o GESTOR con permiso) publica comunicados y circulares dirigidos a todos los propietarios y/o inquilinos del parking. Tipos: `CIRCULAR` | `AVISO` | `INFORMACION`. Notificación SendGrid al publicar. Los destinatarios pueden marcar como leído (lectura individual rastreada).
- **`Reunion`**: convocatoria de reunión con fecha, hora, lugar y orden del día. Los propietarios confirman asistencia (`PENDIENTE` | `CONFIRMADA` | `RECHAZADA`). Tras la reunión, el ADMIN adjunta el acta (texto libre o documento PDF).
- **`DocumentoComunidad`**: repositorio de documentos oficiales del parking con historial de versiones. Tipos: `ESTATUTOS` | `REGLAMENTO` | `ACTA_REUNION` | `OTRO`. Solo el ADMIN sube documentos. Propietarios e inquilinos pueden descargar la versión vigente.
- **`DirectorioContacto`**: listado configurable de teléfonos y contactos importantes del parking (reparación puertas automáticas, servicio de cámaras, empresa de limpieza, etc.). El ADMIN gestiona las entradas. Visible en modo lectura para todos los roles autenticados del parking (GESTOR, PROPIETARIO, INQUILINO). Categorías: `MANTENIMIENTO` | `SEGURIDAD` | `SERVICIOS` | `EMERGENCIAS` | `OTRO`.

## Capabilities

### New Capabilities
- `community-communications`: Comunicados y circulares de la comunidad con notificación SendGrid y lectura individual rastreada. Reuniones con convocatoria, confirmación de asistencia y acta posterior.
- `community-documents`: Repositorio de documentos oficiales del parking con versiones (estatutos, reglamento, actas). Solo ADMIN sube, todos los roles autenticados descargan.
- `contact-directory`: Directorio configurable de contactos importantes del parking por categoría. ADMIN gestiona, roles autenticados consultan en lectura.

### Modified Capabilities

_(ninguna — no hay cambios de requisitos en capacidades ya especificadas)_

## Impact

- **Nuevas entidades**: `Comunicado`, `LecturaComunicado`, `Reunion`, `AsistenciaReunion`, `DocumentoComunidad`, `VersionDocumento`, `DirectorioContacto`
- **Nuevas migraciones EF Core**: una migración con todas las tablas del change
- **Nuevos endpoints API**: `/api/v1/comunicados`, `/api/v1/reuniones`, `/api/v1/documentos`, `/api/v1/directorio`
- **Almacenamiento de ficheros**: los documentos PDF se almacenan en disco en el VPS (MVP, ruta configurable). No se integra S3 en este change.
- **SendGrid**: nuevos templates de email para publicación de comunicado y convocatoria de reunión
- **Sin cambios en autenticación ni en módulos premium** — este módulo está disponible en todos los planes
