## 1. Dominio — Entidades

- [x] 1.1 Crear `src/PlazaHub.Domain/Community/Comunicado.cs` con propiedades: `ParkingId`, `Titulo`, `Cuerpo`, `Tipo` (static class: CIRCULAR/AVISO/INFORMACION), `Destinatarios` (static class: PROPIETARIOS/INQUILINOS/TODOS), `AutorId`, `PublicadoEn` y colección `Lecturas`
- [x] 1.2 Crear `src/PlazaHub.Domain/Community/LecturaComunicado.cs` con `ComunicadoId`, `UserId`, `FechaLectura`
- [x] 1.3 Crear `src/PlazaHub.Domain/Community/Reunion.cs` con propiedades: `ParkingId`, `Titulo`, `Descripcion`, `FechaHora`, `Lugar`, `Modalidad` (PRESENCIAL/ONLINE/HIBRIDA), `Estado` (CONVOCADA/CELEBRADA/CANCELADA), `Acta` (string?, texto libre), `CreadaPorId` y colección `Asistencias`
- [x] 1.4 Crear `src/PlazaHub.Domain/Community/AsistenciaReunion.cs` con `ReunionId`, `PropietarioUserId`, `Estado` (PENDIENTE/CONFIRMADA/RECHAZADA)
- [x] 1.5 Crear `src/PlazaHub.Domain/Community/DocumentoComunidad.cs` con `ParkingId`, `Nombre`, `Tipo` (ESTATUTOS/REGLAMENTO/ACTA_REUNION/OTRO), `Descripcion`, `VersionVigenteId` (Guid?) y colección `Versiones`
- [x] 1.6 Crear `src/PlazaHub.Domain/Community/VersionDocumento.cs` con `DocumentoId`, `NumeroVersion`, `RutaFichero`, `NombreFicheroOriginal`, `TamanioBytes`, `SubidoPorId`, `SubidoEn`
- [x] 1.7 Crear `src/PlazaHub.Domain/Community/DirectorioContacto.cs` con `ParkingId`, `Nombre`, `Telefono`, `Categoria` (MANTENIMIENTO/SEGURIDAD/SERVICIOS/EMERGENCIAS/OTRO), `Descripcion`, `Email`, `Orden`, `Activo`

## 2. Infraestructura — Persistencia

- [x] 2.1 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/ComunicadoConfiguration.cs` con tabla `comunicados`, índice en `parking_id`, relación con `lecturas`
- [x] 2.2 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/ReunionConfiguration.cs` con tabla `reuniones`, índice en `parking_id`, relación con `asistencias`
- [x] 2.3 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/DocumentoComunidadConfiguration.cs` con tablas `documentos_comunidad` y `versiones_documento`
- [x] 2.4 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/DirectorioContactoConfiguration.cs` con tabla `directorio_contactos`, índice compuesto en `(parking_id, orden)`
- [x] 2.5 Registrar todos los `DbSet` nuevos en `AppDbContext`: `Comunicados`, `LecturasComunicado`, `Reuniones`, `AsistenciasReunion`, `DocumentosComunidad`, `VersionesDocumento`, `DirectorioContactos`
- [x] 2.6 Crear migración EF Core `AddCommunityCommsAndDirectory` y verificar que aplica sin errores

## 3. Infraestructura — Almacenamiento de ficheros

- [x] 3.1 Crear interfaz `src/PlazaHub.Application/Contracts/IFileStorageService.cs` con métodos `SaveAsync(stream, parking_slug, subfolder, filename) → string rutaRelativa` y `DeleteAsync(rutaRelativa)` y `GetFullPath(rutaRelativa) → string`
- [x] 3.2 Crear `src/PlazaHub.Infrastructure/Storage/LocalFileStorageService.cs` implementando `IFileStorageService`; leer `FileStorage:BasePath` de `IConfiguration`; crear directorio si no existe; retornar ruta relativa guardada en BD
- [x] 3.3 Registrar `IFileStorageService` → `LocalFileStorageService` como `Scoped` en `ServiceCollectionExtensions.cs`
- [x] 3.4 Añadir sección `"FileStorage": { "BasePath": "./uploads", "MaxFileSizeMb": 20 }` en `appsettings.json` y `appsettings.Development.json`

## 4. Infraestructura — Servicios de dominio

- [x] 4.1 Crear `src/PlazaHub.Infrastructure/Community/ComunicadosService.cs` con métodos: `CrearAsync`, `MarcarLeidoAsync`, `GetListadoAsync` (con flag `leido` por usuario), `GetDetalleAsync` (con conteo de lecturas)
- [x] 4.2 Añadir en `ComunicadosService` el envío de emails SendGrid al publicar: iterar destinatarios activos del parking y enviar email con asunto y cuerpo del comunicado
- [x] 4.3 Crear `src/PlazaHub.Infrastructure/Community/ReunionesService.cs` con métodos: `CrearAsync` (estado CONVOCADA + email convocatoria), `ConfirmarAsistenciaAsync`, `PublicarActaAsync` (estado CELEBRADA + email acta disponible), `CancelarAsync` (estado CANCELADA + email cancelación a asistentes confirmados), `GetListadoAsync` (con `miAsistencia` por usuario)
- [x] 4.4 Crear `src/PlazaHub.Infrastructure/Community/DocumentosService.cs` con métodos: `CrearAsync` (guarda fichero + crea `DocumentoComunidad` + `VersionDocumento` v1), `SubirVersionAsync` (nueva versión + actualiza `VersionVigenteId`), `GetStreamAsync` (devuelve stream de la versión vigente), `EliminarAsync` (borra BD + ficheros en disco), `GetVersionesAsync`
- [x] 4.5 Crear `src/PlazaHub.Infrastructure/Community/DirectorioService.cs` con métodos: `CrearAsync`, `ActualizarAsync`, `CambiarActivoAsync`, `EliminarAsync`, `GetListadoAsync` (con parámetro `incluirInactivos`)
- [x] 4.6 Registrar los 4 servicios nuevos como `Scoped` en `ServiceCollectionExtensions.cs`

## 5. API — Contratos DTO

- [x] 5.1 Crear `src/PlazaHub.Application/Contracts/ComunicadosDtos.cs` con: `CrearComunicadoRequest`, `ComunicadoResumenResponse` (con `leido: bool`), `ComunicadoDetalleResponse` (con `totalDestinatarios`, `totalLecturas`)
- [x] 5.2 Crear `src/PlazaHub.Application/Contracts/ReunionesDtos.cs` con: `CrearReunionRequest`, `ReunionResumenResponse` (con `miAsistencia`), `ReunionDetalleResponse`, `ConfirmarAsistenciaRequest`, `PublicarActaRequest`
- [x] 5.3 Crear `src/PlazaHub.Application/Contracts/DocumentosDtos.cs` con: `DocumentoResumenResponse`, `VersionDocumentoResponse`
- [x] 5.4 Crear `src/PlazaHub.Application/Contracts/DirectorioDtos.cs` con: `CrearContactoRequest`, `ActualizarContactoRequest`, `ContactoResponse`

## 6. API — Controladores

- [x] 6.1 Crear `src/PlazaHub.Api/Controllers/ComunicadosController.cs` con endpoints:
  - `GET /api/v1/comunicados` [ADMIN, GESTOR, PROPIETARIO] — lista con `leido`
  - `POST /api/v1/comunicados` [ADMIN, GESTOR] — crear y notificar
  - `GET /api/v1/comunicados/{id}` [ADMIN, GESTOR, PROPIETARIO] — detalle con conteo lecturas
  - `POST /api/v1/comunicados/{id}/leer` [PROPIETARIO, INQUILINO] — marcar como leído
- [x] 6.2 Crear `src/PlazaHub.Api/Controllers/ReunionesController.cs` con endpoints:
  - `GET /api/v1/reuniones` [ADMIN, PROPIETARIO] — lista con `miAsistencia`
  - `POST /api/v1/reuniones` [ADMIN] — crear y notificar
  - `GET /api/v1/reuniones/{id}` [ADMIN, PROPIETARIO] — detalle
  - `PUT /api/v1/reuniones/{id}/asistencia` [PROPIETARIO] — confirmar/rechazar
  - `PUT /api/v1/reuniones/{id}/acta` [ADMIN] — publicar acta y notificar
  - `PUT /api/v1/reuniones/{id}/cancelar` [ADMIN] — cancelar y notificar
- [x] 6.3 Crear `src/PlazaHub.Api/Controllers/DocumentosController.cs` con endpoints:
  - `GET /api/v1/documentos` [autenticado] — lista de documentos
  - `POST /api/v1/documentos` [ADMIN] — subir nuevo documento (multipart/form-data)
  - `GET /api/v1/documentos/{id}/descargar` [autenticado] — descarga versión vigente
  - `POST /api/v1/documentos/{id}/versiones` [ADMIN] — subir nueva versión
  - `GET /api/v1/documentos/{id}/versiones` [autenticado] — historial de versiones
  - `DELETE /api/v1/documentos/{id}` [ADMIN] — eliminar documento y ficheros
- [x] 6.4 Crear `src/PlazaHub.Api/Controllers/DirectorioController.cs` con endpoints:
  - `GET /api/v1/directorio` [autenticado] — lista activos (ADMIN puede añadir `?incluirInactivos=true`)
  - `POST /api/v1/directorio` [ADMIN] — crear contacto
  - `PUT /api/v1/directorio/{id}` [ADMIN] — actualizar contacto
  - `PATCH /api/v1/directorio/{id}` [ADMIN] — cambiar `activo`
  - `DELETE /api/v1/directorio/{id}` [ADMIN] — eliminar permanentemente
- [x] 6.5 Configurar en `Program.cs` el tamaño máximo de request para uploads (`options.Limits.MaxRequestBodySize`) leyendo `FileStorage:MaxFileSizeMb`

## 7. Tests de integración

- [x] 7.1 Crear `tests/PlazaHub.IntegrationTests/Community/ComunicadosTests.cs` con `[Collection("Integration")]` y tests:
  - ADMIN crea comunicado → 201
  - Propietario lista comunicados → 200 con `leido: false`
  - Propietario marca leído → 200, segunda lectura sigue 200 (idempotente)
  - Propietario lista de nuevo → `leido: true`
  - ADMIN ve detalle con `totalLecturas: 1`
  - Propietario sin permiso intenta GET comunicado de PROPIETARIOS-only → 403 si es INQUILINO
- [x] 7.2 Crear `tests/PlazaHub.IntegrationTests/Community/ReunionesTests.cs` con tests:
  - ADMIN crea reunión → 201
  - Propietario lista reuniones → `miAsistencia: PENDIENTE`
  - Propietario confirma asistencia → 200
  - Propietario vuelve a listar → `miAsistencia: CONFIRMADA`
  - ADMIN publica acta → 200, estado pasa a CELEBRADA
  - ADMIN cancela reunión → 200, estado CANCELADA
- [x] 7.3 Crear `tests/PlazaHub.IntegrationTests/Community/DocumentosTests.cs` con tests:
  - ADMIN sube documento → 201
  - Propietario descarga versión vigente → 200 con bytes > 0
  - ADMIN sube segunda versión → 201
  - Propietario ve historial → 2 versiones
  - Propietario descarga → recibe la versión 2
  - ADMIN elimina documento → 204
- [x] 7.4 Crear `tests/PlazaHub.IntegrationTests/Community/DirectorioTests.cs` con tests:
  - ADMIN crea contacto → 201
  - Propietario lista directorio → 200, ve el contacto
  - Inquilino lista directorio → 200, ve el contacto
  - ADMIN desactiva contacto → 200
  - Propietario lista → ya no aparece el contacto desactivado
  - ADMIN lista con `?incluirInactivos=true` → aparece con `activo: false`
  - Usuario anónimo → 401

## 8. Verificación final

- [x] 8.1 `dotnet build` sin errores ni warnings
- [x] 8.2 `dotnet test` — todos los tests pasan (incluidos los nuevos)
- [x] 8.3 Levantar entorno con `dev-up.sh` y verificar mediante curl: crear comunicado, listar como propietario, subir documento, listar directorio
