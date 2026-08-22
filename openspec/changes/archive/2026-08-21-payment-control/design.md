## Context

Los `ContratoAlquiler` (Change 8) definen la relación inquilino-plaza-precio. Los `Turno` del gestor (Change 9) registran quién está en garita y cuándo. El siguiente eslabón es registrar el pago mensual concreto: cuánto pagó el inquilino, por qué método, y que el propietario lo recibió. Sin esta entidad no hay trazabilidad financiera, el gestor no puede confirmar cobros en garita, y no se pueden emitir recibos.

MVP: sin pasarela de pago (Stripe reservado). Flujos manuales: efectivo en garita y Bizum notificado por el inquilino.

## Goals / Non-Goals

**Goals:**
- Entidad `PagoAlquiler` con dos máquinas de estado según método (EFECTIVO / BIZUM_MANUAL)
- Unicidad por `(contrato_id, periodo)` — exactamente un pago por mes por contrato
- Recibo PDF descargable para pagos procesados (QuestPDF)
- Acceso por rol: ADMIN/SUPER_ADMIN ven todo; PROPIETARIO sus plazas; GESTOR plazas delegadas; INQUILINO sus propios pagos

**Non-Goals:**
- Integración con Stripe u otra pasarela (campo `stripe_payment_id` reservado pero sin lógica)
- Pagos de cuotas de comunidad (Change 11)
- Pagos de sesiones flex (Change 12)
- Pagos automáticos o domiciliación bancaria

## Decisions

### D1: `PagoAlquiler` como entidad independiente (no embebida en contrato)
`ContratoAlquiler` tiene N pagos mensuales. Modelar como entidad separada `PagoAlquiler` con FK a `ContratoId` permite consultar, filtrar y exportar pagos sin cargar el contrato completo, y deja espacio limpio para agregaciones futuras (morosos, cuadres, reportes). Alternativa: array JSON de pagos en el contrato — descartada porque hace imposible queries eficientes y añade complejidad sin ganancia.

### D2: Estado como string constant, no enum
Consistente con todas las entidades existentes del proyecto (`EstadoContrato`, `EstadoTurno`, etc.). Los enums se migrarán como change dedicado al final del proyecto. `EstadoPago` tiene dos conjuntos de valores según método — se validan en lógica de negocio, no a nivel de tipo.

### D3: `InquilinoId` y `Metodo` denormalizados en `PagoAlquiler`
Aunque `ContratoAlquiler` ya tiene `InquilinoId` y `MetodoPagoConfigurado`, ambos se copian en `PagoAlquiler` al crear el pago. `InquilinoId` permite filtrar `GET /pagos` por INQUILINO sin join. `Metodo` congela el método vigente en el momento del pago — si el propietario cambia `MetodoPagoConfigurado` después, los pagos anteriores no cambian de flujo de estado. Coherente con el patrón de `Turno.GestorId`.

### D4: `Periodo` como string "YYYY-MM"
Representa el mes de pago. String simple sin zona horaria ni ambigüedad. Formato fijo validado por regex `^\d{4}-(0[1-9]|1[0-2])$` en el DTO. El índice único `(ContratoId, Periodo)` garantiza un solo pago por mes por contrato. Alternativa: dos campos `Año` + `Mes` como int — más verbose sin ventajas.

### D5: QuestPDF para generación de recibo PDF
Librería .NET nativa, sin dependencia de servidor externo, sin headless browser. Genera PDF en memoria y se devuelve como stream en el endpoint `GET /pagos/{id}/recibo`. Alternativa: DinkToPdf (wrapper de wkhtmltopdf) — más pesado, requiere binary nativo, más difícil de desplegar en Coolify/Hetzner.

### D6: Tres métodos de pago explícitos en lugar de dos con flag adicional
`EFECTIVO | BIZUM_PROPIETARIO | BIZUM_PARKING` como tres constantes de primer nivel, no como dos métodos con un flag `destino_bizum`. Esto simplifica la lógica de autorización (cada método tiene un conjunto de roles que pueden confirmar, sin condición extra) y hace que los registros históricos sean autoexplicativos sin necesidad de leer la configuración del contrato en el momento del pago.

### D7: Método heredado del contrato, no elegible por el caller en la creación
`PagoAlquiler.Metodo` se hereda de `ContratoAlquiler.MetodoPagoConfigurado` al crear el pago. El caller no puede elegir ni sobreescribir. Esto evita que un gestor cree un pago EFECTIVO para un contrato configurado como BIZUM_PROPIETARIO, saltándose el flujo acordado con el propietario. ADMIN podría necesitar excepción en el futuro, pero para MVP se mantiene estricto.

### D8: Máquinas de estado explícitas en lógica del controlador
Las transiciones válidas se validan en el controlador con switch/case explícito en lugar de un framework de state machine. Con 2-3 estados por flujo, la complejidad no justifica añadir una dependencia externa. Si los flujos crecen significativamente en el futuro, se puede extraer a una clase dedicada.

### D9: `FechaPago` registrada en el estado terminal de cada flujo
EFECTIVO: se registra al llegar a `ENTREGADO_PROPIETARIO`. BIZUM_PROPIETARIO / BIZUM_PARKING: se registra al llegar a `CONFIRMADO`. Es la fecha en que el dinero se consideró recibido efectivamente. Los estados intermedios (EN_GARITA, NOTIFICADO_POR_INQUILINO) no registran fecha — son estados de tránsito, no de liquidación.

### D10: Migración EF Core con índice único parcial
`UX_PagosAlquiler_Contrato_Periodo` sobre `(ContratoId, Periodo)` garantiza unicidad a nivel de base de datos como última línea de defensa. Sin filtro parcial (aplica a todas las filas), a diferencia de `UX_Turnos_ParkingId_Activo` que usaba WHERE. Justificación: no tiene sentido permitir duplicados de ningún tipo — un contrato tiene exactamente un pago por periodo.

## Risks / Trade-offs

- **[Riesgo] GESTOR crea pago en plaza no delegada**: La verificación de `delegada_a_gestor` requiere join desde `PagoAlquiler → ContratoAlquiler → PlazaParking`. Si el modelo de delegación cambia en un change futuro, este join puede quedar desincronizado. Mitigación: centralizar la lógica en un método de servicio o policy que lea directamente la plaza.

- **[Riesgo] Race condition en creación de pago duplicado**: Si dos requests crean el mismo `(ContratoId, Periodo)` simultáneamente, ambos podrían pasar la validación en la capa de aplicación. La mitigación es el índice único en BD — el segundo insert fallará con excepción de duplicado, que el controlador captura y convierte en HTTP 422.

- **[Trade-off] Denormalización de InquilinoId**: El InquilinoId en `PagoAlquiler` puede quedar desincronizado si se reasigna un contrato (actualmente no ocurre, pero podría ser un caso edge futuro). Aceptable para MVP dado que la simplificación en queries por rol justifica el riesgo bajo.

- **[Trade-off] PDF generado en memoria en cada request**: Sin caché de PDFs. Para MVP con volumen bajo es aceptable. Si el volumen crece, se puede añadir caché (almacenar PDF en disco/blob storage y servir desde ahí) sin cambiar la API.

- **[Riesgo] Permisos PROPIETARIO y GESTOR en listado de pagos**: La lógica de filtrado por rol en `GET /pagos` requiere joins diferentes según el rol (PROPIETARIO: join a propietario de la plaza; GESTOR: plazas con delegada_a_gestor = true). Si esta lógica crece, puede volverse frágil. Mitigación: documentar claramente los casos en el controlador con comentarios de contexto.
