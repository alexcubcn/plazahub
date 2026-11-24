## Why

Actualmente no existe ningún mecanismo para que el Gestor comunique a los inquilinos en qué momentos del día puede recibir pagos en garita, ni para que los inquilinos indiquen de antemano cuándo van a pasar. Esto genera visitas imprevistas que el gestor no puede anticipar (y puede no estar presente) y pagos retrasados porque el inquilino no sabe cuándo hay alguien en garita. La funcionalidad fue identificada en el diseño original de la plataforma (Change 9/10) pero nunca se implementó.

## What Changes

- Admin y Gestor pueden abrir días del calendario del parking con franjas horarias de disponibilidad en garita (ej: mañana 09:00–13:00, tarde 16:00–20:00). Un mismo día puede tener múltiples franjas.
- Configuración por parking: número máximo de días de antelación que puede ver/seleccionar un inquilino. Pasado ese límite, los días aparecen deshabilitados visualmente.
- Cuando el Admin abre o modifica el calendario, se envía notificación por email al Gestor del parking.
- El Inquilino ve el calendario con días y franjas disponibles; selecciona el día y franja en los que planea pasar a dejar el pago. La marca es indicativa (no exclusiva): varios inquilinos pueden marcar la misma franja.
- Al marcar una visita, el Gestor recibe notificación por email con el nombre del inquilino, día y franja.
- Cuando el Gestor recibe el efectivo en garita, actualiza el `PagoAlquiler` a estado `EN_GARITA` como ya existe hoy.
- Dos casos de uso cubiertos por el mismo flujo: (1) pago mensual de inquilino activo, (2) primera visita/pago de un interesado cuya `SolicitudAlquiler` fue aprobada y la plaza está `delegada_a_gestor = true`.

## Capabilities

### New Capabilities

- `garita-availability`: Gestión del calendario de disponibilidad en garita — ADMIN/GESTOR crean y modifican días con franjas horarias; configuración de límite de antelación por parking; notificación al Gestor cuando el Admin modifica el calendario.
- `garita-visit-booking`: Flujo del inquilino para marcar una visita en una franja disponible, con notificación al Gestor al confirmar la marca.

### Modified Capabilities

- `rental-payments`: El flujo de pago en efectivo incorpora una señal previa (`VisitaGarita`) antes del estado `EN_GARITA`: el Gestor ve las visitas programadas para ese día en su panel, facilitando el cuadre de caja anticipado.
- `gestor-shifts`: El panel del turno activo del Gestor muestra las visitas programadas para el día del turno.

## Impact

- **Backend**: Nuevas entidades `FranjaDisponibilidadGarita` (día + hora_inicio + hora_fin por parking) y `VisitaGarita` (inquilino/interesado + franja + fecha + estado PROGRAMADA|CANCELADA). Nuevos endpoints REST: gestión de franjas (ADMIN/GESTOR) y marcado de visitas (INQUILINO/usuario con SolicitudAlquiler aprobada). Campo `max_dias_antelacion` en `ConfiguracionTurnos` o tabla de configuración de garita por parking.
- **Frontend Angular**: Nueva sección en portales Admin/Gestor para gestión del calendario (similar al calendario de disponibilidad de Airbnb para anfitriones). Nueva sección en portal Inquilino para ver disponibilidad y marcar visita.
- **Notificaciones**: SendGrid — email al Gestor cuando Admin modifica calendario; email al Gestor cuando Inquilino marca visita.
- **Sin cambios de schema breaking**: la entidad `PagoAlquiler` y sus estados no cambian. `VisitaGarita` es una entidad independiente que referencia `PagoAlquiler` opcionalmente.
