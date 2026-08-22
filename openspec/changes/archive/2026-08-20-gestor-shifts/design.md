## Context

`ConfiguracionTurnos` ya existe (Change 3 — parking-multitenancy) con `num_turnos` y `horarios_json` (string libre). Lo que no existe es la entidad operativa del turno: no hay `Turno` en la base de datos, ni endpoints para abrirlo, consultarlo o cerrarlo. Este change introduce esa capa operativa.

## Goals / Non-Goals

**Goals:**
- Entidad `Turno` con ciclo de vida ACTIVO → CERRADO.
- Invariante: como máximo 1 turno ACTIVO por parking al mismo tiempo (índice parcial único en PostgreSQL).
- Cuadre de caja al cierre: `EfectivoCobrado`, `EfectivoEntregadoPropietarios`, `EfectivoEnCajaCierre` (calculado).
- CRUD de consulta con filtrado por rol (GESTOR solo ve los suyos, ADMIN ve todos).
- Formalizar el esquema de `horarios_json` en `ConfiguracionTurnos` (era TBD en Change 3).

**Non-Goals:**
- Asociación directa entre `Turno` y `PagoAlquiler` — eso lo maneja Change 10.
- Franjas de recepción en garita (scheduling de visitas de inquilinos) — diferido a Change 10.
- Notificaciones de apertura/cierre de turno — sin emails en este change.
- Frontend Angular para el portal del gestor — diferido al change 17.

## Decisions

**D1: Índice parcial único `WHERE Estado = 'ACTIVO'` en `ParkingId`**
Garantiza que la BD rechaza un segundo turno activo por parking en lugar de confiar solo en validación en aplicación. Mismo patrón que `ContratoAlquiler` (Change 8). Alternativa descartada: validación solo en aplicación — no es suficiente bajo carga concurrente.

**D2: `EfectivoEnCajaCierre` calculado por el sistema, no introducido por el usuario**
El sistema calcula `EfectivoCobrado - EfectivoEntregadoPropietarios` y lo persiste. El GESTOR no puede manipular ese campo. Esto garantiza consistencia sin confiar en que el gestor reste correctamente. El ADMIN puede ver la discrepancia si el gestor comete un error humano al introducir los otros dos valores — eso es suficiente para MVP.

**D3: `GestorId` como FK a `AspNetUsers` (string, maxlength 450)**
Mismo patrón que `ContratoAlquiler.InquilinoId`. No se crea una entidad `GestorProfile` en este change — la identidad proviene directamente de ASP.NET Identity.

**D4: GESTOR solo puede cerrar su propio turno**
Por seguridad y responsabilidad: el cuadre de caja es una firma del gestor sobre el efectivo que él gestionó. El ADMIN/SUPER_ADMIN sí puede cerrar cualquier turno (ej. el gestor se fue sin cerrar). HTTP 403 si un GESTOR intenta cerrar el turno de otro.

**D5: `horarios_json` sigue siendo string en la BD**
No se crea una tabla de horarios de turno. La estructura del JSON se formaliza ahora para que los portales lo consuman de forma consistente, pero no justifica una tabla independiente en MVP. El esquema acordado: `[{"numero": int, "nombre": string, "horaInicio": "HH:mm", "horaFin": "HH:mm"}]`.

## Risks / Trade-offs

- **Condición de carrera en apertura de turno** → Mitigación: el índice parcial único en PostgreSQL actúa como última línea de defensa. Si dos requests simultáneas pasan la validación de aplicación, la BD rechazará una con excepción de unique constraint (capturada y devuelta como HTTP 422).
- **EfectivoCobrado introducido manualmente** → El gestor puede introducir un valor incorrecto. El ADMIN puede corregirlo vía `PATCH /api/v1/turnos/{id}` (solo campos de cuadre, solo en turno CERRADO). Sin impacto en contabilidad MVP — no hay reconciliación automática con `PagoAlquiler` hasta Change 10.

## Migration Plan

1. `dotnet ef migrations add AddGestorShifts` — nueva tabla `Turnos` con índice parcial único.
2. Sin datos de migración — la tabla parte vacía.
3. Sin cambios en `ConfiguracionesTurnos` — solo se documenta el esquema de `horarios_json`.
4. Rollback: eliminar la migración y la tabla (sin datos en producción en este punto del roadmap).
