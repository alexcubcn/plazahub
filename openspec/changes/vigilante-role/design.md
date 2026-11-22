## Context

PlazaHub tiene 5 roles registrados en ASP.NET Identity. El GESTOR es el único rol presencial operativo: abre turnos con cuadre de caja, gestiona cobros y tiene acceso a datos financieros. Se introduce el rol VIGILANTE para personal de seguridad que opera en el parking sin responsabilidad financiera: puede abrir/cerrar su propio turno de vigilancia, registrar incidencias de seguridad y verificar visitas autorizadas a garita, pero no ve ni toca datos económicos.

La entidad `Turno` ya existe y tiene campos financieros opcionales (`EfectivoCobrado`, `EfectivoEntregadoPropietarios`, `EfectivoEnCajaCierre`). La entidad `Incidencia` tiene un enum de categorías sin `SEGURIDAD`. La arquitectura RBAC usa `[Authorize(Roles = "...")]` en cada endpoint.

## Goals / Non-Goals

**Goals:**
- Registrar `VIGILANTE` como 6.º rol de ASP.NET Identity con seed idempotente.
- Permitir al VIGILANTE abrir/cerrar turno reutilizando la entidad `Turno`, sin cuadre de caja.
- Añadir categoría `SEGURIDAD` e campo `Zona` a incidencias (disponible para todos los roles).
- Permitir al VIGILANTE crear y comentar incidencias.
- Portal Angular `/vigilante/*` con sidenav propio y 4 secciones: turno, incidencias, garita (vista solo lectura), comunicados (lectura).
- Notificar a ADMIN y GESTOR cuando VIGILANTE registra incidencia con urgencia ALTA/URGENTE.
- No romper ningún portal ni endpoint existente.

**Non-Goals:**
- Cuadre de caja para el VIGILANTE (explícitamente fuera de scope).
- Acceso a pagos, contratos, propietarios, cuotas, gastos, configuración del parking.
- Módulo premium FLEX para el VIGILANTE.
- Gestión de disponibilidad de garita (solo lectura).
- Creación de comunicados (solo lectura).
- VIGILANTE como ADMIN o GESTOR en ningún endpoint (jerarquía separada).

## Decisions

### D1 — Reutilizar `Turno` en lugar de crear `TurnoVigilante`
**Decisión**: Añadir `VIGILANTE` a los guards de `POST /turnos`, `GET /turnos/activo` y `PATCH /turnos/{id}/cierre`. El cierre por VIGILANTE pasa los campos financieros a cero sin validación de importes.

**Alternativa descartada**: Crear una entidad separada `TurnoVigilancia`. Requeriría duplicar toda la infraestructura de turnos (service, controller, DTOs, migración) para una variante estructuralmente idéntica. El `Turno` actual ya tiene los campos financieros como `decimal?` (nullable) en la capa de dominio; solo el controller GESTOR los exige por validación.

**Riesgo de confusión**: Un ADMIN que liste turnos verá mezclados turnos de GESTOR y de VIGILANTE. Mitigation: añadir campo `TipoTurno: string` (`GESTION` | `VIGILANCIA`) a `Turno` para distinguirlos en listados y en el resumen de caja del ADMIN. Esto requiere una migración mínima.

### D2 — Campo `Zona` y categoría `SEGURIDAD` en `Incidencia`
**Decisión**: Añadir `Zona: string?` (max 200 chars) a la entidad `Incidencia` y `SEGURIDAD` al enum de categorías. El campo `Zona` es opcional y visible para todos los roles al crear/ver incidencias.

**Alternativa descartada**: Tabla separada `IncidenciaSeguridad`. Over-engineering: la diferencia con el resto de incidencias es solo la categoría y un campo adicional. La entidad existente es suficientemente flexible.

**Compatibilidad**: Las incidencias existentes tendrán `Zona = null` y `Categoria != SEGURIDAD`. Retrocompatible.

### D3 — Portal `/vigilante/*` como shell independiente
**Decisión**: Crear `VigilanteShellComponent` con sidenav propio, paralelo a los shells existentes. Reutilizar componentes de lógica donde sea posible (incidencias, garita read-only) mediante lazy-load.

**Alternativa descartada**: Submenú dentro del portal gestor con guard por rol. Viola la separación de portales establecida en la arquitectura (cada rol tiene su ruta raíz). Además, el GESTOR no debería ver la sección del VIGILANTE ni viceversa.

### D4 — Notificaciones de incidencias de seguridad
**Decisión**: Reutilizar el mecanismo de notificación existente en `IncidenciasService`. Cuando el creador es VIGILANTE y la urgencia es ALTA o URGENTE, el asunto del email incluirá el prefijo `[SEGURIDAD]`. No se añade una cola separada.

### D5 — Seed de roles: de 5 a 6
**Decisión**: Ampliar `DatabaseSeeder` con `VIGILANTE`. El seed es idempotente (usa `RoleManager.RoleExistsAsync`). El spec `role-based-access-control` pasa de "exactamente 5 roles" a "exactamente 6 roles".

**Riesgo**: Tests de integración que afirmen `COUNT(*) = 5` en `AspNetRoles` fallarán. Mitigation: actualizar dichos asserts al archivar el change.

## Risks / Trade-offs

- **Guard sprawl**: Hay ~12 endpoints afectados por los guards de turno e incidencias. Riesgo de olvidar alguno. Mitigation: grep sistemático de `[Authorize(Roles = "GESTOR` antes de implementar.
- **Turno financiero con importes a cero**: El cierre de turno de un VIGILANTE quedará con `EfectivoCobrado = 0`, lo que puede confundir en el dashboard de reporting. Mitigation: filtrar por `TipoTurno = GESTION` al calcular KPIs financieros.
- **VIGILANTE ve visitas de garita**: Necesita saber quién está autorizado a entrar. El endpoint `GET /api/v1/garita/visitas` actualmente solo permite GESTOR/ADMIN. Ampliar a VIGILANTE es necesario pero es solo lectura.

## Migration Plan

1. Añadir `TipoTurno` (string, default `GESTION`) a `Turno` → migración EF Core.
2. Añadir `Zona` (string?) a `Incidencia` y `SEGURIDAD` a enum `CategoriaIncidencia` → migración EF Core.
3. Seed del nuevo rol `VIGILANTE`.
4. Actualizar guards en controllers.
5. Desplegar backend. Rollback: revertir migración si falla (sin dato de producción afectado, el parking aún no usa VIGILANTE).
6. Desplegar frontend (nuevo portal, sin impacto en portales existentes).
