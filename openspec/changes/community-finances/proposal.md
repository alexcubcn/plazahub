## Why

Los parkings de comunidad de propietarios incurren en gastos comunes periódicos (seguro del edificio, limpieza, mantenimiento del ascensor) y gastos extraordinarios puntuales (obras, reparaciones). Sin este módulo, el ADMIN no tiene forma de registrar estos conceptos en la plataforma, ni de controlar qué propietarios están al corriente de pago o en situación de moroso — información crítica para la gestión diaria y para convocatorias de reuniones.

## What Changes

- Nueva entidad `ConceptoComunidad`: define un gasto de la comunidad con tipo `CUOTA_PERIODICA` (se repite) o `DERRAMA` (puntual), importe, periodicidad (mensual, trimestral, anual), fecha de inicio y descripción.
- Nueva entidad `PagoComunidad`: instancia de pago de un concepto por cada propietario activo del parking. Estados: `PENDIENTE → PAGADA` o `PENDIENTE → MOROSO`. Incluye fecha de vencimiento y fecha de pago efectivo.
- Nueva entidad `ConfiguracionComunidad`: parámetros por parking — días de gracia antes de marcar un `PagoComunidad` como `MOROSO`, IBAN de la cuenta bancaria de la comunidad (visible solo para ADMIN/PROPIETARIO autenticado).
- Al crear o activar un `ConceptoComunidad` de tipo `CUOTA_PERIODICA`, el sistema genera automáticamente un `PagoComunidad` por cada `PropietarioProfile` activo del parking para el primer periodo.
- BackgroundService que ejecuta diariamente: genera el siguiente `PagoComunidad` cuando llega el inicio del nuevo periodo (cuotas periódicas) y marca como `MOROSO` los pagos vencidos que superan los días de gracia configurados.
- Notificación SendGrid al propietario cuando su pago entra en estado `MOROSO`.
- Endpoints API: CRUD de `ConceptoComunidad` (ADMIN), listado de `PagoComunidad` con filtros (ADMIN ve todos; PROPIETARIO ve los suyos), actualización de estado a `PAGADA` (ADMIN/GESTOR), vista de morosos consolidada (ADMIN).
- Endpoint de configuración: `GET/PUT /api/v1/comunidad/configuracion` (solo ADMIN/SUPER_ADMIN).

## Capabilities

### New Capabilities
- `community-finances`: Gestión de cuotas periódicas y derramas de la comunidad de propietarios. Incluye `ConceptoComunidad`, `PagoComunidad`, `ConfiguracionComunidad`, generación automática de pagos, gestión de morosos y notificaciones.

### Modified Capabilities

_(ninguna — los cambios son aditivos y no alteran el comportamiento de specs existentes)_

## Impact

- **Dominio**: nuevas entidades en `PlazaHub.Domain/Community/`
- **Infraestructura**: configuraciones EF Core, migración, `BackgroundService` para generación periódica y marcado de morosos
- **API**: nuevo controlador `ComunidadFinanzasController` + endpoint de configuración
- **Email**: SendGrid notification al marcar `MOROSO`
- **Tests**: integración — creación de conceptos, generación de pagos, transición de estados, vista de morosos
