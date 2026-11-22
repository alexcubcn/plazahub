## Context

El sistema ya gestiona turnos de gestor (`Turno`, `ConfiguracionTurnos`) y pagos en efectivo (`PagoAlquiler` con estado EFECTIVO). Lo que falta es el puente entre ambos: un mecanismo para que el gestor publique su disponibilidad y el inquilino confirme cuándo va a pasar. Esto aplica a dos casos de uso idénticos en flujo: pago mensual ordinario y primera visita de un interesado cuya plaza está delegada al gestor.

El patrón `HorarioFlex` ya existe en el dominio (día_semana + hora_inicio + hora_fin por plaza flex). Aquí usaremos un patrón similar pero orientado a fechas concretas (no días de semana recurrentes), porque la disponibilidad de garita varía día a día.

## Goals / Non-Goals

**Goals:**
- Admin y Gestor pueden publicar/modificar un calendario de días con franjas horarias de disponibilidad en garita.
- Inquilino ve el calendario, selecciona día + franja y registra una visita indicativa.
- Gestor recibe notificación por email cuando un inquilino marca visita.
- Admin recibe confirmación de que el Gestor fue notificado cuando Admin modifica el calendario.
- Configuración por parking: `max_dias_antelacion` — los días más allá de este límite aparecen deshabilitados para el inquilino.
- Visitas pasadas se muestran en el historial del panel de Gestor.

**Non-Goals:**
- No es un sistema de reserva exclusiva: no limita el número de inquilinos por franja, no hay conflictos ni aforo.
- No modifica el estado de `PagoAlquiler` automáticamente. El Gestor marca el pago como `EN_GARITA` manualmente al recibir el efectivo.
- No hay cancelaciones con penalización ni tiempos de gracia. La marca es puramente indicativa.
- No se expone al público anónimo (solo inquilinos autenticados con contrato activo).

## Decisions

### 1. Entidad `DiaGarita` + `FranjaGarita` en lugar de días recurrentes

**Decisión:** Usar fechas concretas (`DateOnly fecha`) en lugar del patrón `dia_semana` de `HorarioFlex`.

**Razón:** La disponibilidad de garita varía semana a semana (festivos, vacaciones, turnos especiales). Un modelo de días de la semana recurrentes obliga al gestor a definir excepciones para cada caso especial. Con fechas concretas, el gestor abre explícitamente solo los días en que va a estar presente.

**Alternativa descartada:** Plantilla semanal + lista de excepciones (más compleja de UI y de lógica, innecesaria en MVP).

**Modelo de datos:**
```
DiaGarita
  Id: Guid
  ParkingId: Guid
  Fecha: DateOnly
  CreadoPorId: string (userId de Admin o Gestor)
  CreadoEn: DateTime

FranjaGarita
  Id: Guid
  DiaGaritaId: Guid
  HoraInicio: TimeOnly
  HoraFin: TimeOnly
```

### 2. Entidad `VisitaGarita` para las marcas de inquilinos

**Decisión:** Tabla independiente con referencia opcional a `PagoAlquiler`.

**Razón:** La visita es indicativa, no bloquea el pago. Desacoplarla del pago permite que el gestor vea "quién viene hoy" sin que ese dato esté embebido en el flujo de pago (que tiene su propio ciclo de vida). También facilita el caso de primera visita de interesado antes de que exista un `PagoAlquiler`.

**Modelo de datos:**
```
VisitaGarita
  Id: Guid
  ParkingId: Guid
  FranjaGaritaId: Guid
  InquilinoId: string (userId)
  Estado: PROGRAMADA | CANCELADA
  Nota: string? (texto libre opcional del inquilino)
  PagoAlquilerId: Guid? (nullable, referencia opcional)
  CreadaEn: DateTime
```

### 3. `max_dias_antelacion` en `ConfiguracionTurnos`

**Decisión:** Añadir campo `max_dias_antelacion` (int, días naturales desde hoy) a la entidad `ConfiguracionTurnos` existente en lugar de crear una nueva tabla de configuración. Tanto Admin como Gestor pueden modificarlo. Se guardan dos campos de auditoría (`max_dias_antelacion_actualizado_por_id`, `max_dias_antelacion_actualizado_en`) para trazar quién hizo el último cambio, siguiendo el mismo patrón de `indicaciones_actualizadas_por_id` en `CaracteristicasPlaza`.

**Razón:** `ConfiguracionTurnos` ya es la tabla de configuración de turnos por parking. `max_dias_antelacion` es un parámetro de la misma política operativa. El Gestor es quien mejor conoce la antelación que necesita para organizar su presencia en garita, por lo que tiene sentido que pueda ajustarlo sin depender del Admin. La trazabilidad permite al Admin ver si el Gestor modificó el valor y cuándo. Valor por defecto: 30 días.

**Alternativa descartada:** Nueva tabla `ConfiguracionGarita` — innecesaria, añade complejidad sin beneficio en MVP.

### 4. Notificaciones solo por email (no in-app)

**Decisión:** Email a través de SendGrid. Sin notificación in-app en este change.

**Razón:** El gestor no siempre tiene el portal abierto, pero sí suele revisar el email. Las notificaciones in-app requieren un sistema de push/polling que no existe todavía. El email es suficiente para el MVP.

**Eventos:**
- Admin crea/modifica `DiaGarita` → email a Gestor(es) del parking.
- Inquilino crea `VisitaGarita` → email a Gestor(es) del parking.

### 5. API REST: sub-recursos bajo `/garita`

```
GET    /api/v1/garita/disponibilidad          → días + franjas (inquilino/gestor/admin)
POST   /api/v1/garita/dias                    → crea DiaGarita + franjas (admin/gestor)
PUT    /api/v1/garita/dias/{id}               → modifica franjas de un día (admin/gestor)
DELETE /api/v1/garita/dias/{id}               → elimina día (admin/gestor)
GET    /api/v1/garita/visitas                 → visitas del parking (admin/gestor)
POST   /api/v1/garita/visitas                 → inquilino marca visita
DELETE /api/v1/garita/visitas/{id}            → inquilino cancela su visita
```

### 6. Frontend: vista calendario estilo Airbnb host

**Decisión:** Usar un grid de días (mat-calendar o grid CSS personalizado) donde:
- Días sin `DiaGarita`: neutros (gris claro).
- Días con `DiaGarita` pero fuera del límite de antelación: deshabilitados (gris oscuro con tooltip).
- Días con `DiaGarita` disponibles: verdes.
- Día con visita ya marcada por el usuario: resaltado.

Admin/Gestor ven además cuántas visitas están programadas en cada día (badge numérico).

## Risks / Trade-offs

- **Riesgo: Gestor no actualiza el calendario regularmente** → Mitigación: recordatorio visual en panel de turno cuando no hay días abiertos en los próximos 7 días.
- **Riesgo: Inquilino marca visita y no aparece** → Aceptado. La visita es indicativa; el gestor no actúa sobre ella hasta que el inquilino llega.
- **Riesgo: múltiples gestores en un parking** → Todos reciben la notificación por email. No hay asignación de visita a un gestor concreto.
- **Trade-off: fechas concretas vs. plantilla semanal** → Más trabajo de configuración para el gestor, pero más control y sin sorpresas en festivos.

## Migration Plan

1. Añadir migración EF Core: `AddGaritaCalendar` — nuevas tablas `dia_garita`, `franja_garita`, `visita_garita` + columna `max_dias_antelacion` en `configuracion_turnos`.
2. Valor por defecto de `max_dias_antelacion`: 30. Sin migración de datos existentes.
3. Sin cambios de schema breaking en entidades existentes (`PagoAlquiler`, `Turno`).
4. Deploy sin downtime: tablas nuevas, sin renombrados ni drops.

## Open Questions

- ¿El inquilino debe poder ver el historial de sus visitas anteriores (ya pasadas), o solo las futuras? → Asumido: puede ver todas pero solo puede cancelar las futuras.
- ¿El gestor puede marcar una visita como "atendida" o basta con ver que el pago pasó a EN_GARITA? → Asumido para MVP: no hay estado "atendida" en VisitaGarita; el Gestor confirma el cobro marcando el PagoAlquiler.
