## Context

PlazaHub ya tiene gestión de pagos de alquiler (`PagoAlquiler`, change #10). Las finanzas de comunidad son un dominio distinto: los pagos no son entre propietario e inquilino sino entre cada propietario y la comunidad (representada por el ADMIN). El parking de Barcelona tiene ~350 plazas con propietarios que abonan cuotas de gastos comunes; el ADMIN necesita saber en todo momento quién está al corriente y quién en mora.

## Goals / Non-Goals

**Goals:**
- CRUD de `ConceptoComunidad` por ADMIN con generación automática de `PagoComunidad` al crear
- BackgroundService que genera pagos periódicos y marca morosos — sin intervención manual
- Vista consolidada de morosos para ADMIN
- Notificación email via SendGrid al entrar en MOROSO
- Tests de integración cubriendo el ciclo completo

**Non-Goals:**
- Domiciliación bancaria real o integración con pasarela de pago (fase futura)
- Reconciliación contable automatizada con extractos bancarios
- Portal Angular para este módulo (cambios 15–18)
- Remisión de deuda / gestión judicial de morosos

## Decisions

**D1: Carpeta de dominio `Community/` separada de `Spots/`**
Las entidades `ConceptoComunidad`, `PagoComunidad` y `ConfiguracionComunidad` van en `src/PlazaHub.Domain/Community/`. El módulo de comunidad es conceptualmente distinto del ciclo de vida de plazas y contratos — no mezclarlos facilita el mantenimiento y la eventual extracción a un bounded context.

**D2: `ConfiguracionComunidad` como entidad propia (no extender `Parking`)**
Añadir columnas a `Parking` cada vez que un módulo necesite configuración engrosaría la entidad raíz. Una entidad `ConfiguracionComunidad` (1:1 con `Parking`, creada en seed/migración) mantiene la cohesión y permite añadir más campos sin migraciones en la tabla principal. Se crea con defaults al hacer seed de un nuevo parking.

**D3: `PropietarioId` (Guid, FK a `PropietarioProfile`) como propietario del pago — no `UserId`**
`PagoComunidad` referencia al perfil de propietario, no directamente al usuario de Identity. Un propietario puede tener múltiples plazas pero solo un `PropietarioProfile` por parking — los pagos de comunidad son por propietario, no por plaza.

**D4: `Periodo` como string "YYYY-MM" para CUOTA_PERIODICA, null para DERRAMA**
Igual que `PagoAlquiler.Periodo`. Permite índice único `(ConceptoId, PropietarioId, Periodo)` que impide duplicados en el BackgroundService — operación idempotente sin necesidad de bloqueos. Para DERRAMA el periodo es null y el índice único es simplemente `(ConceptoId, PropietarioId)`.

**D5: `FechaVencimiento` calculada en el servidor, no enviada por el cliente**
El servidor calcula `FechaVencimiento` a partir de `FechaInicio` + periodicidad para asegurar consistencia. Para CUOTA_PERIODICA mensual: fin del mes de `FechaInicio`. Para DERRAMA: `FechaInicio + 30 días`. El cliente nunca envía `FechaVencimiento`.

**D6: BackgroundService .NET con `IHostedService` — no cron externo**
El proyecto ya tiene el patrón de BackgroundService para flex (mencionado en el contexto). Usar el mismo mecanismo mantiene la stack homogénea. El servicio se registra como `AddHostedService<ComunidadFinanzasBackgroundService>`. Ejecuta al arrancar y luego con delay de 24 horas. Para CI/test, la generación automática se prueba directamente sobre los métodos internos, no via el hosted service.

**D7: Notificación MOROSO vía SendGrid — disparo síncrono desde el BackgroundService**
En el MVP no hay cola de mensajes. El BackgroundService envía el email directamente tras marcar `MOROSO`. Si el envío falla, el estado ya está persistido (idempotente); la próxima ejecución del servicio no intentará reenviar (no es un mecanismo de reintento). Registra el error en los logs de Serilog.

**D8: Estados del concepto — solo ACTIVO/INACTIVO, sin soft-delete**
Un concepto `INACTIVO` deja de generar pagos futuros pero los `PagoComunidad` ya generados permanecen visibles. No se elimina físicamente para mantener el historial contable. El ADMIN puede reactivar un concepto si lo necesita.

## Risks / Trade-offs

- **[Riesgo] BackgroundService con estado compartido en multi-instance**: si en el futuro se escala a múltiples instancias de la API, el BackgroundService correría en paralelo y podría generar duplicados. Mitigación: el índice único en `(ConceptoId, PropietarioId, Periodo)` actúa como idempotency guard a nivel DB — el segundo intento de inserción falla silenciosamente (catch `DbUpdateException` con constraint violation → log + skip).

- **[Riesgo] Propietarios creados después de activar un concepto CUOTA_PERIODICA**: un nuevo `PropietarioProfile` añadido al parking meses después del primer concepto no tendrá `PagoComunidad` retroactivos. Mitigación: solo se generan pagos desde el periodo en curso hacia adelante. Retroactividad es un caso edge que el ADMIN puede gestionar creando un `PagoComunidad` manualmente (no soportado en MVP — out of scope).

- **[Trade-off] Sin reconciliación bancaria automática**: el ADMIN confirma el pago manualmente. Esto es suficiente para MVP; la integración con SEPA/Stripe puede añadirse en un change posterior sin cambiar el modelo de datos.

## Migration Plan

1. Crear migración EF Core `AddCommunityFinances`: nuevas tablas `ConceptosComunidad`, `PagosComunidad`, `ConfiguracionComunidad`.
2. Actualizar `DatabaseSeeder` para crear `ConfiguracionComunidad` con defaults al seed del parking de Barcelona.
3. Registrar `ComunidadFinanzasBackgroundService` en `Program.cs`.
4. Aplicar migración — sin breaking changes en tablas existentes.

Rollback: la migración es aditiva (solo tablas nuevas). Revertir con `ef migrations remove` antes de merge a main.

## Open Questions

- ¿Las derramas tienen un "motivo/cuenta bancaria de destino" específico visible al propietario, o el IBAN de `ConfiguracionComunidad` es suficiente? (por ahora se asume que el IBAN global es suficiente — la descripción del concepto incluye el detalle)
- ¿El GESTOR puede marcar pagos como PAGADA en plazas no delegadas? (asumido que sí, el gestor actúa en nombre del parking — revisar si se necesita granularidad mayor en el change de portales)
