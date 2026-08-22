## 1. Dominio — Entidad Turno

- [x] 1.1 Crear `Turno` en `PlazaHub.Domain/Spots/`: `Id` (Guid), `ParkingId` (Guid), `GestorId` (string, FK a AspNetUsers), `FechaInicio` (DateTime UTC), `FechaFin` (DateTime? UTC), `Estado` (string), `EfectivoCobrado` (decimal?), `EfectivoEntregadoPropietarios` (decimal?), `EfectivoEnCajaCierre` (decimal?), `NotasCierre` (string?, max 1000); nav props: `Parking`
- [x] 1.2 Crear clase estática `EstadoTurno` con constantes: `Activo = "ACTIVO"`, `Cerrado = "CERRADO"`

## 2. Persistencia — EF Core

- [x] 2.1 Añadir `DbSet<Turno> Turnos` en `AppDbContext`
- [x] 2.2 Crear `TurnoConfiguration`: tabla `Turnos`; FK a `Parking` (Restrict); `GestorId` MaxLength 450; `Estado` MaxLength 10, requerido; campos decimales nullable con precisión (18,2); `NotasCierre` MaxLength 1000; índice compuesto en `(ParkingId, Estado)`; índice parcial único en `ParkingId` WHERE `"Estado" = 'ACTIVO'` (via `HasFilter`) — nombre `UX_Turnos_ParkingId_Activo`
- [x] 2.3 Crear migración EF Core: `dotnet ef migrations add AddGestorShifts --project src/PlazaHub.Infrastructure --startup-project src/PlazaHub.Api`

## 3. DTOs

- [x] 3.1 Crear `TurnoDtos.cs` en `PlazaHub.Application.Contracts`: `AbrirTurnoRequest` (sin campos — ParkingId viene del contexto, GestorId del JWT), `CerrarTurnoRequest` ([Required] EfectivoCobrado: decimal, [Required] EfectivoEntregadoPropietarios: decimal, NotasCierre: string? [MaxLength 1000]), `TurnoResponse` (Id, ParkingId, GestorId, NombreGestor, FechaInicio, FechaFin?, Estado, EfectivoCobrado?, EfectivoEntregadoPropietarios?, EfectivoEnCajaCierre?, NotasCierre?, CreatedAt)

## 4. API — TurnosController

- [x] 4.1 Crear `TurnosController` con `POST /api/v1/turnos` (`[Authorize(Roles = "GESTOR,ADMIN,SUPER_ADMIN")]`): verificar parking resuelto; verificar que no existe `Turno` con `Estado = ACTIVO` para el parking (HTTP 422 si existe); crear `Turno` con `Estado = ACTIVO`, `FechaInicio = UtcNow`, `GestorId = userId`; devolver HTTP 201 con `TurnoResponse`
- [x] 4.2 Añadir `GET /api/v1/turnos/activo` (`[Authorize(Roles = "GESTOR,ADMIN,SUPER_ADMIN")]`): devuelve el `Turno` con `Estado = ACTIVO` del parking; HTTP 404 si no existe
- [x] 4.3 Añadir `GET /api/v1/turnos` (`[Authorize]`): filtro por rol — ADMIN/SUPER_ADMIN ven todos los del parking; GESTOR solo los suyos (WHERE GestorId = userId); parámetros opcionales `estado`, `gestorId` (solo ADMIN/SUPER_ADMIN), `desde` (DateTime), `hasta` (DateTime); orden `FechaInicio` DESC; resolver nombre del gestor vía `UserManager.FindByIdAsync`
- [x] 4.4 Añadir `GET /api/v1/turnos/{id}` (`[Authorize]`): GESTOR solo puede ver el suyo (HTTP 404 si es de otro); ADMIN/SUPER_ADMIN pueden ver cualquiera del parking; HTTP 404 si no pertenece al tenant
- [x] 4.5 Añadir `PATCH /api/v1/turnos/{id}/cierre` (`[Authorize(Roles = "GESTOR,ADMIN,SUPER_ADMIN")]`): verificar que `Estado = ACTIVO` (HTTP 422 si no); GESTOR solo puede cerrar el suyo (HTTP 403 si es de otro); calcular `EfectivoEnCajaCierre = EfectivoCobrado - EfectivoEntregadoPropietarios`; actualizar `Estado = CERRADO`, `FechaFin = UtcNow`; devolver HTTP 200

## 5. Refactor ConfiguracionTurnos — DTO tipado para HorariosJson

- [x] 5.1 Crear `HorarioTurnoDto` en `PlazaHub.Application.Contracts/ConfiguracionTurnosDtos.cs`: `Numero` (int, Required), `Nombre` (string, Required, MaxLength 50), `HoraInicio` (string, Required, formato "HH:mm"), `HoraFin` (string, Required, formato "HH:mm")
- [x] 5.2 Cambiar `UpsertConfiguracionTurnosRequest`: reemplazar `string HorariosJson` por `List<HorarioTurnoDto> Horarios` ([Required, MinLength 1])
- [x] 5.3 Actualizar `ConfiguracionTurnosController.UpsertConfiguracion`: serializar `request.Horarios` con `System.Text.Json.JsonSerializer.Serialize(request.Horarios)` antes de asignar a `HorariosJson`
- [x] 5.4 Actualizar `ConfiguracionTurnosResponse`: añadir `List<HorarioTurnoDto> Horarios` además de mantener `HorariosJson` como campo interno (o deserializar al mapear la respuesta)

## 6. Verificación local

- [x] 6.1 Verificar con curl: SUPER_ADMIN abre turno (`POST /api/v1/turnos`) → HTTP 201, Estado `ACTIVO`, FechaFin null
- [x] 6.2 Verificar con curl: intentar abrir segundo turno con turno ya ACTIVO → HTTP 422
- [x] 6.3 Verificar con curl: `GET /api/v1/turnos/activo` devuelve el turno abierto → HTTP 200
- [x] 6.4 Verificar con curl: `PATCH /api/v1/turnos/{id}/cierre` con EfectivoCobrado=350 y EfectivoEntregadoPropietarios=200 → HTTP 200, Estado `CERRADO`, EfectivoEnCajaCierre=150
- [x] 6.5 Verificar con curl: intentar cerrar el mismo turno de nuevo → HTTP 422
- [x] 6.6 Verificar con curl: `PUT /api/v1/parkings/{id}/configuracion-turnos` con `Horarios` tipado → HTTP 200, respuesta incluye array `Horarios` deserializado
