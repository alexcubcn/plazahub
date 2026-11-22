## Why

La ficha pública de alquiler muestra un placeholder "Próximamente" en lugar de un formulario real. Los portales de Propietario, Admin y Gestor tampoco exponen las solicitudes de alquiler pendientes, por lo que nadie puede aprobar ni rechazar las que llegarían del catálogo. El backend de `SolicitudAlquiler` está completamente implementado (change #7); lo que falta es conectarlo con Angular.

## What Changes

- **Formulario público de solicitud de alquiler** en `alquiler-ficha`: sustituye el placeholder por un formulario funcional (nombre, email, teléfono, mensaje opcional) que llama a `POST /api/v1/spots/{id}/solicitudes-alquiler`. Muestra estado de éxito tras el envío.
- **Sección "Solicitudes de alquiler" en portal Propietario**: listado de solicitudes de sus plazas con acciones Aprobar / Rechazar. Visible como nuevo ítem en el sidenav del propietario.
- **Sección "Solicitudes de alquiler" en portal Admin**: listado global del parking, con las mismas acciones. Badge de contador de pendientes en el sidenav.
- **Sección "Solicitudes de alquiler" en portal Gestor**: solo plazas con `delegada_a_gestor = true`. Mismas acciones de Aprobar / Rechazar.
- **Fix URL de invitación**: el controlador tiene hardcoded `https://parkinghub.com` en `CrearInvitacionSiNecesario`. Corregir a `aparkio.com` y mover a `appsettings.json` bajo `Frontend:BaseUrl`.

## Capabilities

### New Capabilities

*(Sin capabilities nuevas — el spec de `rental-requests` ya cubre el comportamiento de backend completo.)*

### Modified Capabilities

- `rental-requests`: añadir requisito de formulario público en la ficha Angular y de sección de gestión en portales Propietario, Admin y Gestor. El backend ya cumple la spec; los escenarios nuevos son de UI/flujo angular.
- `spot-detail-pages`: actualizar la spec de la ficha de alquiler para reflejar que incluye formulario de solicitud (no placeholder).

## Impact

- **Angular**: `alquiler-ficha.component.ts`, `propietario/` (nuevo componente + ruta), `admin/` (nuevo componente + ruta), `gestor/` (nuevo componente + ruta), services de solicitudes en cada portal.
- **Backend**: `SolicitudesAlquilerController.cs` — solo cambio de URL (`Frontend:BaseUrl`). Sin cambios de dominio ni migrations.
- **appsettings.json**: añadir `"Frontend:BaseUrl": "https://aparkio.com"` (dev: `http://localhost:4200`).
