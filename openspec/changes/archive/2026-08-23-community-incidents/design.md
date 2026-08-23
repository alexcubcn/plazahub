## Context

PlazaHub ya tiene el módulo de comunidad (comunicados, reuniones, documentos, directorio de contactos) implementado en el change #12. Falta el canal de incidencias y quejas/sugerencias. El stack en producción es: .NET 9 + EF Core + PostgreSQL + `IFileStorageService` (disco local, MVP) + `IEmailService` (SendGrid).

La entidad raíz es `Parking`. Todo se filtra por `parkingId` inyectado por `ICurrentParkingContext`. Los roles de escritura son `PROPIETARIO` e `INQUILINO`; los de gestión son `ADMIN` y `GESTOR`.

## Goals / Non-Goals

**Goals:**
- Incidencias con ciclo de vida completo, adjuntos opcionales y comentarios internos
- Quejas/sugerencias con anonimato opcional
- Notificaciones email a ADMIN/GESTOR en el momento de creación
- Tests de integración con cobertura de roles y flujos principales

**Non-Goals:**
- Portal Angular (viene en changes #14-18)
- Notificaciones push / websockets en tiempo real
- Asignación de incidencias a técnicos externos (fuera del MVP)
- SLA o timers de resolución

## Decisions

### 1. Dos entidades separadas: `Incidencia` y `SugerenciaQueja`

Las incidencias tienen adjuntos, comentarios internos y ciclo de vida operacional (asignación). Las quejas/sugerencias son un canal de feedback con anonimato. Mezclarlas en una sola tabla añadiría complejidad de nulos y discriminadores. Separadas, cada entidad tiene columnas limpias y roles distintos.

**Alternativa considerada:** tabla única con `Tipo` discriminador. Descartada porque los campos de adjunto y comentario interno solo aplican a incidencias, generando muchas columnas nulas.

### 2. Adjuntos como tabla separada `AdjuntoIncidencia`

Cada incidencia puede tener 0-3 adjuntos. En lugar de guardar rutas en un array JSON, se usa una tabla de relación `AdjuntoIncidencia(id, incidenciaId, rutaFichero, nombreOriginal, tamanioBytes, subidoEn)`. Esto permite eliminar ficheros individualmente y consultar metadatos sin parsear JSON.

**Límite de 3 adjuntos** validado en la capa de servicio antes de guardar.

### 3. Comentarios internos como tabla `ComentarioIncidencia`

`ComentarioIncidencia(id, incidenciaId, autorId, texto, creadoEn)`. Solo retornados en el endpoint de detalle cuando el rol es ADMIN o GESTOR (filtro en el servicio, no en la query). Así el propietario no ve el hilo interno aunque consulte el detalle.

### 4. Anonimato en `SugerenciaQueja`: columna `AutorId nullable`

Si `anonima=true`, el servicio guarda `AutorId = null`. El endpoint de listado para ADMIN retorna `autorId: null` explícitamente. Esto preserva la privacidad sin datos adicionales, y es transparente en la respuesta JSON.

### 5. Notificaciones sincrónicas (fire-and-forget no bloqueante)

Al igual que en comunications (#12), la notificación email se hace justo tras el `SaveChangesAsync`. Si SendGrid falla, se loguea el error pero no se hace rollback de la incidencia. La atomicidad de la entidad es más importante que la entrega garantizada del email en MVP. Se puede agregar una cola de reintentos en un change futuro.

### 6. Controladores separados por entidad

`IncidenciasController` y `SugerenciasController`. No se añade un controller "incidents" genérico. Mantiene la coherencia con el resto del módulo de comunidad (ComunicadosController, ReunionesController, etc.).

## Risks / Trade-offs

- **Adjuntos sin limpieza en disco si falla la DB**: Si `SaveChangesAsync` falla tras subir el fichero, el archivo queda huérfano en disco. → Mitigación: limpiar en el `catch` del servicio (igual que DocumentosService).
- **Anonimato no es 100% anónimo a nivel DB**: El `AutorId` es null pero el IP o timestamp podrían correlacionarse. → En MVP es aceptable; se documenta en la política de privacidad.
- **Notificaciones a todos los ADMIN/GESTOR del parking**: En parkings con muchos gestores puede generar ruido. → Aceptable en MVP; en el futuro se puede añadir preferencia de notificación por usuario.
