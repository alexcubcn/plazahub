## Why

Los propietarios e inquilinos de una comunidad de parking no disponen de un canal estructurado para reportar incidencias (averías, problemas de seguridad), quejas o sugerencias. Sin este canal, los problemas quedan en mensajes informales y el admin/gestor pierde la trazabilidad de su resolución. Añadirlo ahora completa el módulo de comunidad antes de los portales de usuario (change #14-18).

## What Changes

- **Nueva entidad `Incidencia`**: reportes con categoría (AVERIA / SEGURIDAD / LIMPIEZA / ACCESO / OTRA), urgencia (BAJA / MEDIA / ALTA / URGENTE) y ciclo de vida (ABIERTA → EN_PROGRESO → RESUELTA → CERRADA)
- **Nueva entidad `SugerenciaQueja`**: canal paralelo para quejas y sugerencias, con opción de anonimato configurable; tipos (QUEJA / SUGERENCIA), estados (RECIBIDA → EN_REVISION → RESUELTA / ARCHIVADA)
- **Notificación automática por email** al ADMIN y GESTOR del parking al crear una incidencia o queja/sugerencia, incluyendo urgencia
- **Roles que pueden crear**: PROPIETARIO e INQUILINO (además de ADMIN/GESTOR); solo ADMIN/GESTOR gestionan el estado
- **Comentarios internos** en incidencias: hilo visible solo por ADMIN y GESTOR para coordinación
- **Adjuntos opcionales** en incidencias: fotos del problema (usa `IFileStorageService`)

## Capabilities

### New Capabilities
- `community-incidents`: Gestión de incidencias (ciclo de vida completo, adjuntos, comentarios internos, notificaciones)
- `community-suggestions`: Canal de quejas y sugerencias (con opción de anonimato, estados, notificaciones)

### Modified Capabilities
- `community-communications`: No hay cambios de requisitos; la integración con notificaciones reutiliza la misma infraestructura de email ya especificada

## Impact

- **Backend**: nuevas entidades en `PlazaHub.Domain/Community/`, configuraciones EF, migración, servicios, controladores, DTOs
- **Storage**: adjuntos de incidencias vía `IFileStorageService` (ya existe, sin cambios de interfaz)
- **Email**: notificaciones vía `IEmailService.SendBulkAsync` (ya existe, sin cambios)
- **Tests**: tests de integración en `tests/PlazaHub.IntegrationTests/Community/`
- **Roles afectados**: PROPIETARIO, INQUILINO (creación), ADMIN, GESTOR (gestión y vista completa)
