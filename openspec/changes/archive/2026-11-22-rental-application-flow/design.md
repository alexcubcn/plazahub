## Context

El backend de `SolicitudAlquiler` está 100% implementado (change #7): `POST /api/v1/spots/{id}/solicitudes-alquiler` (AllowAnonymous), `GET /api/v1/solicitudes-alquiler`, `PATCH /api/v1/solicitudes-alquiler/{id}/estado`. Los portales de Admin y Gestor ya tienen componente, ruta y sidenav entry para "Solicitudes". 

Lo que falta es exclusivamente Angular (propietario) + el formulario público + un pequeño fix de URL en el backend.

**Estado actual por portal:**
- Admin `/admin/solicitudes` → `SolicitudesAdminComponent` ✅
- Gestor `/gestor/solicitudes` → `SolicitudesGestorComponent` ✅
- Propietario → ningún fichero existe ❌
- `alquiler-ficha` → placeholder "Próximamente" ❌
- Backend `SolicitudesAlquilerController.cs` → URL hardcoded `https://parkinghub.com` ❌

## Goals / Non-Goals

**Goals:**
- Implementar el formulario de solicitud en la ficha pública de alquiler
- Crear sección de solicitudes en el portal del Propietario (componente + ruta + sidenav)
- Corregir la URL de invitación en el backend (`Frontend:BaseUrl` desde config)

**Non-Goals:**
- Rediseñar los componentes ya existentes de Admin y Gestor (están funcionales)
- Notificaciones in-app / badges de contador (post-MVP)
- Email al propietario al recibir solicitud (backend ya lo envía vía SendGrid)
- Tests de integración para este change (el flujo de backend viene del change #7)

## Decisions

**D1: Formulario público — mismo patrón que `comprar-ficha`**
La ficha de compra tiene un formulario funcional idéntico al que necesita la ficha de alquiler. Se reutiliza el mismo patrón: `ReactiveFormsModule`, campos nombre/email/teléfono/mensaje, llamada HTTP directa con `HttpClient`, estado `enviado` que muestra confirmación.

**D2: Componente propietario — mismo patrón que `SolicitudesAdminComponent`**
El admin ya tiene el patrón completo de listado + aprobar/rechazar. El propietario solo ve sus plazas (el backend ya filtra por `PropietarioProfile`), por lo que se puede reutilizar exactamente la misma estructura sin servicio separado.

**D3: No crear servicio dedicado `SolicitudesService`**
Admin usa `HttpClient` directo, Gestor usa `GestorService`. Para el propietario se usará `HttpClient` directo igual que admin, manteniendo la consistencia existente en el portal.

**D4: `Frontend:BaseUrl` en `appsettings.json`**
El controlador usa `configuration["Frontend:BaseUrl"] ?? "https://parkinghub.com"`. Se añade la clave en `appsettings.json` con `https://aparkio.com` y en `appsettings.Development.json` con `http://localhost:4200`.

## Risks / Trade-offs

[Formulario público sin throttle] Un visitante puede spamear solicitudes → Mitigation: el backend no tiene rate limiting pero el impacto es bajo para MVP (1 parking, volumen reducido). Se añade en un change futuro si es necesario.

[Admin y Gestor sin ChangeDetectorRef] Los componentes existentes de admin/gestor usan `signal()` lo cual no requiere `detectChanges()` — correcto. El nuevo componente de propietario también usará signals.

## Migration Plan

Sin migraciones de base de datos. Cambio de configuración solo en `appsettings.json` (string, retrocompatible). Despliegue sin downtime.
