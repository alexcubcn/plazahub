## 1. Dominio — Entidades

- [x] 1.1 Crear `src/PlazaHub.Domain/Community/Incidencia.cs` con propiedades: `ParkingId`, `Titulo`, `Descripcion`, `Categoria` (AVERIA/SEGURIDAD/LIMPIEZA/ACCESO/OTRA), `Urgencia` (BAJA/MEDIA/ALTA/URGENTE), `Estado` (ABIERTA/EN_PROGRESO/RESUELTA/CERRADA), `AutorId`, `AsignadaAId?`, `CreadaEn`, colecciones `Adjuntos` y `Comentarios`
- [x] 1.2 Crear `src/PlazaHub.Domain/Community/AdjuntoIncidencia.cs` con: `IncidenciaId`, `RutaFichero`, `NombreFicheroOriginal`, `TamanioBytes`, `SubidoEn`
- [x] 1.3 Crear `src/PlazaHub.Domain/Community/ComentarioIncidencia.cs` con: `IncidenciaId`, `AutorId`, `Texto`, `CreadoEn`
- [x] 1.4 Crear `src/PlazaHub.Domain/Community/SugerenciaQueja.cs` con: `ParkingId`, `Tipo` (QUEJA/SUGERENCIA), `Contenido`, `AutorId?`, `Anonima`, `Estado` (RECIBIDA/EN_REVISION/RESUELTA/ARCHIVADA), `NotaRespuesta?`, `CreadaEn`
- [x] 1.5 Añadir constantes de dominio en las entidades o clases estáticas: `CategoriaIncidencia`, `UrgenciaIncidencia`, `EstadoIncidencia`, `TipoSugerencia`, `EstadoSugerencia`

## 2. Persistencia — EF Core

- [x] 2.1 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/IncidenciaConfiguration.cs` con tabla `incidencias`, propiedades requeridas y relaciones con `AdjuntoIncidencia` y `ComentarioIncidencia`
- [x] 2.2 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/AdjuntoIncidenciaConfiguration.cs` con tabla `adjuntos_incidencia`
- [x] 2.3 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/ComentarioIncidenciaConfiguration.cs` con tabla `comentarios_incidencia`
- [x] 2.4 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/SugerenciaQuejaConfiguration.cs` con tabla `sugerencias_quejas`, columna `autor_id` nullable
- [x] 2.5 Añadir `DbSet<Incidencia> Incidencias`, `DbSet<AdjuntoIncidencia> AdjuntosIncidencia`, `DbSet<ComentarioIncidencia> ComentariosIncidencia`, `DbSet<SugerenciaQueja> SugerenciasQuejas` a `AppDbContext`
- [x] 2.6 Crear migración: `dotnet ef migrations add AddCommunityIncidents --project src/PlazaHub.Infrastructure --startup-project src/PlazaHub.Api`

## 3. DTOs de aplicación

- [x] 3.1 Crear `src/PlazaHub.Application/Contracts/IncidenciasDtos.cs` con: `CrearIncidenciaRequest`, `ActualizarIncidenciaRequest` (estado, asignadaA), `IncidenciaListItemDto` (id, titulo, categoria, urgencia, estado, creadaEn, totalAdjuntos), `IncidenciaDetalleDto` (incluye adjuntos + comentarios para ADMIN/GESTOR)
- [x] 3.2 Crear `src/PlazaHub.Application/Contracts/SugerenciasDtos.cs` con: `CrearSugerenciaRequest` (tipo, contenido, anonima), `ActualizarSugerenciaRequest` (estado, notaRespuesta), `SugerenciaListItemDto`, `SugerenciaDetalleDto`
- [x] 3.3 Crear `src/PlazaHub.Application/Contracts/ComentarioIncidenciaDtos.cs` con: `CrearComentarioRequest` (texto), `ComentarioDto` (id, autorId, texto, creadoEn)

## 4. Servicios de infraestructura

- [x] 4.1 Crear `src/PlazaHub.Infrastructure/Community/IncidenciasService.cs`:
  - `CrearAsync(parkingId, autorId, request, ficheros, ct)` → valida ≤3 adjuntos, guarda ficheros vía IFileStorageService, crea Incidencia + AdjuntoIncidencia, notifica ADMIN/GESTOR
  - `ActualizarEstadoAsync(incidenciaId, parkingId, request, ct)` → cambia estado, asignación
  - `AgregarAdjuntoAsync(incidenciaId, parkingId, fichero, ct)` → valida límite 3
  - `AgregarComentarioAsync(incidenciaId, autorId, texto, ct)` → crea ComentarioIncidencia
  - `GetListadoAsync(parkingId, userId, esGestor, filtros, ct)` → filtra por rol
  - `GetDetalleAsync(incidenciaId, parkingId, userId, esGestor, ct)` → incluye comentarios solo si esGestor
- [x] 4.2 Crear `src/PlazaHub.Infrastructure/Community/SugerenciasService.cs`:
  - `CrearAsync(parkingId, autorId, request, ct)` → si anonima=true guarda autorId=null, notifica ADMIN/GESTOR
  - `ActualizarAsync(sugerenciaId, parkingId, request, ct)` → actualiza estado y notaRespuesta
  - `GetListadoAsync(parkingId, userId, esGestor, filtros, ct)` → filtra por rol
  - `GetDetalleAsync(sugerenciaId, parkingId, userId, esGestor, ct)`
- [x] 4.3 Registrar `IncidenciasService` y `SugerenciasService` en `ServiceCollectionExtensions.cs`

## 5. Controladores API

- [x] 5.1 Crear `src/PlazaHub.Api/Controllers/IncidenciasController.cs`:
  - `POST /api/v1/incidencias` — roles: PROPIETARIO, INQUILINO, ADMIN, GESTOR; soporta multipart/form-data para adjuntos
  - `GET /api/v1/incidencias` — todos los roles autenticados; query params: estado, categoria, urgencia
  - `GET /api/v1/incidencias/{id}` — todos los roles autenticados
  - `PATCH /api/v1/incidencias/{id}` — roles: ADMIN, GESTOR
  - `POST /api/v1/incidencias/{id}/adjuntos` — roles: PROPIETARIO, INQUILINO, ADMIN, GESTOR
  - `POST /api/v1/incidencias/{id}/comentarios` — roles: ADMIN, GESTOR
- [x] 5.2 Crear `src/PlazaHub.Api/Controllers/SugerenciasController.cs`:
  - `POST /api/v1/sugerencias` — roles: PROPIETARIO, INQUILINO, ADMIN, GESTOR
  - `GET /api/v1/sugerencias` — todos los roles autenticados; query params: tipo, estado
  - `GET /api/v1/sugerencias/{id}` — todos los roles autenticados
  - `PATCH /api/v1/sugerencias/{id}` — roles: ADMIN, GESTOR

## 6. Tests de integración

- [x] 6.1 Crear `tests/PlazaHub.IntegrationTests/Community/IncidenciasTests.cs`:
  - `Propietario_CreaIncidencia_Returns201`
  - `Inquilino_CreaIncidencia_Returns201`
  - `CrearIncidencia_NotificaAdminGestor_NoFalla`
  - `Admin_CambiaEstado_Returns200`
  - `Propietario_NoPuedeCambiarEstado_Returns403`
  - `Admin_GetDetalle_TieneComentariosInternos`
  - `Propietario_GetDetalle_NoTieneComentariosInternos`
  - `Admin_ListadoConFiltroUrgencia_Returns200`
  - `Propietario_SoloVeSusIncidencias`
  - `UsuarioAnonimo_NoAccede_Returns401`
- [x] 6.2 Crear `tests/PlazaHub.IntegrationTests/Community/SugerenciasTests.cs`:
  - `Propietario_EnviaSugerencia_Returns201`
  - `Propietario_EnviaQuejaAnonima_AutorIdNull`
  - `Admin_CambiaEstadoConNota_Returns200`
  - `Propietario_SoloVeSusSugerencias`
  - `Admin_ListaTodas_VeQuejaAnonimaSinAutor`
  - `UsuarioAnonimo_NoAccede_Returns401`
- [x] 6.3 Ejecutar `dotnet test` y confirmar que todos los tests nuevos pasan

## 7. Verificación final

- [x] 7.1 Confirmar que `dotnet build` compila sin errores ni warnings
- [x] 7.2 Aplicar migración con `dotnet ef database update` y verificar que las 4 tablas nuevas existen en la DB
