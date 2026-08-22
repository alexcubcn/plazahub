## Why

El gestor de garita necesita registrar su jornada laboral (apertura y cierre de turno) y producir un cuadre de caja firmado que quede visible para el ADMIN. Hoy no existe ninguna entidad operativa de turno: `ConfiguracionTurnos` (Change 3) solo almacena la configuración estática del parking; la lógica operativa fue diferida expresamente a este change.

## What Changes

- Nuevo endpoint `POST /api/v1/turnos` — el GESTOR abre su turno.
- Nuevo endpoint `GET /api/v1/turnos/activo` — el GESTOR consulta su turno en curso.
- Nuevo endpoint `GET /api/v1/turnos` — ADMIN/SUPER_ADMIN listan todos los turnos del parking.
- Nuevo endpoint `GET /api/v1/turnos/{id}` — detalle de un turno.
- Nuevo endpoint `PATCH /api/v1/turnos/{id}/cierre` — el GESTOR cierra el turno e introduce los importes del cuadre de caja (efectivo cobrado, efectivo entregado a propietarios, efectivo en caja al cierre).
- Restricción: solo puede existir un `Turno` en estado `ACTIVO` por parking al mismo tiempo.
- Definición formal del esquema de `horarios_json` en `ConfiguracionTurnos` (pendiente desde Change 3).

## Capabilities

### New Capabilities

- `gestor-shifts`: ciclo de vida operativo del turno del gestor — apertura, consulta, cierre con cuadre de caja.

### Modified Capabilities

- `shift-configuration`: formalizar el esquema de `horarios_json` (estructura de franjas por número de turno) que era TBD en Change 3.

## Impact

- Nueva tabla `Turnos` en PostgreSQL con migración EF Core.
- Nuevo controlador `TurnosController`.
- Sin cambios de esquema en `ConfiguracionesTurnos` (solo se documenta el formato JSON que ya existe).
- Roles afectados: GESTOR (abrir/cerrar/consultar su turno), ADMIN y SUPER_ADMIN (listar y consultar todos).
