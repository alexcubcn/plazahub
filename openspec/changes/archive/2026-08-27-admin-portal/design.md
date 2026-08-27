# Design: admin-portal

## Context

El admin es el rol más completo dentro de un parking específico. El backend implementado desde los changes 3–11 + 13–14 cubre todos los endpoints necesarios. Ya existe una base parcial en `plazahub-web/src/app/admin/`:
- `admin-shell.ts`: solo tiene `<router-outlet />` (necesita reescribir con sidenav)
- `admin.routes.ts`: solo tiene la ruta `dashboard`
- `admin/dashboard/`: componente de reporting ya implementado con gráficas (change reporting-dashboard)
- `admin/services/reporting.service.ts`: ya implementado

El dashboard de reporting ya existe y funciona — no se toca. Se construye el resto del portal alrededor de él.

## Goals / Non-Goals

**Goals:**
- Shell completo con MatSidenav (mismo patrón que propietario/gestor).
- 9 secciones nuevas además del dashboard ya existente: Plazas, Propietarios, Contratos, Pagos, Solicitudes, Gestores (invitar), Turnos, Comunicados, Incidencias, Configuración.
- Reutilizar servicios Angular existentes donde sea posible (`GestorService`, `IncidenciasPortalService`, `ComunidadService`, `PagosService`).
- `AdminService` propio para endpoints específicos del admin: propietarios, contratos, invitaciones, configuración de turnos.

**Non-Goals:**
- Nuevos endpoints de backend.
- Listado de gestores activos (no hay endpoint de usuarios por parking para ADMIN).
- Módulo de planos del parking (endpoint de planos es SUPER_ADMIN only en backend).
- Implementación real del módulo Flex (solo placeholder).

## Decisions

### 1. Dashboard ya existe — no se reescribe
**Decisión**: el componente `admin/dashboard/dashboard.component.ts` ya está implementado con gráficas de reporting. Solo se añade como ruta en el shell, sin modificarlo.

**Rationale**: evitar regresión en funcionalidad ya verificada.

### 2. AdminService para lógica específica de admin
**Decisión**: crear `admin/services/admin.service.ts` con: propietarios (CRUD), invitaciones (POST), contratos (GET/PATCH), configuración de turnos (GET/PUT), info del parking (GET /api/v1/parkings/current).

**Rationale**: centralizar las llamadas API específicas del admin evita que los componentes dependan de múltiples servicios desconocidos. Los servicios de comunidad, pagos e incidencias (que ya existen en `propietario/services/`) se reutilizan directamente.

### 3. Plazas: listado con acciones inline
**Decisión**: la sección Plazas muestra una tabla/lista de todas las plazas con acciones inline para cambiar estado y delegación. Sin pantalla de detalle de plaza en este change (el detalle ya existe en el portal público).

**Rationale**: el admin necesita operar rápido sobre plazas. Vista densa es más eficiente que navegar a un detalle por cada acción.

### 4. Contratos: crear contrato solo si hay plaza disponible + inquilino registrado
**Decisión**: el formulario de crear contrato requiere seleccionar plaza (del listado de plazas disponibles/alquiladas sin contrato activo) y un email de inquilino registrado. No incluye invitar inquilino desde este flujo — ese flujo queda en la aprobación de SolicitudAlquiler.

**Rationale**: la creación directa de contratos es un caso edge (el flujo normal es SolicitudAlquiler → aprobación → InvitacionRegistro → contrato). Mantenerlo simple: formulario con datos mínimos.

### 5. Comunicados: formulario inline (sin editor rich text)
**Decisión**: el formulario de nuevo comunicado usa un textarea plano (sin WYSIWYG). El backend acepta texto plano.

**Rationale**: el change no incluye integración de editor rich text. Queda para una iteración posterior si el admin lo requiere.

### 6. Routing lazy-loaded igual que propietario/gestor
**Decisión**: todas las rutas son lazy-loaded con `loadComponent`. `admin.routes.ts` se amplía para incluir todas las secciones. La ruta raíz `''` ya redirige a `dashboard`.

```
/admin/dashboard      (ya existe, no se toca)
/admin/plazas
/admin/propietarios
/admin/contratos
/admin/pagos
/admin/solicitudes
/admin/gestores       (formulario invitar gestor)
/admin/turnos
/admin/comunicados
/admin/incidencias
/admin/configuracion
```

## Risks / Trade-offs

- **[Riesgo: listado de gestores]** → No hay `GET /api/v1/gestores` para ADMIN. La sección "Gestores" queda como formulario de invitación solo, sin listado. Para futuro se puede añadir un endpoint.
- **[Riesgo: contratos creados directamente]** → El form de crear contrato requiere que el inquilino ya esté registrado. Si no lo está, el admin debe usar el flujo SolicitudAlquiler.
- **[Riesgo: Vite cache]** → Si `ng serve` estaba corriendo antes de crear componentes, reiniciar con `rm -rf .angular/cache`.

## Migration Plan

1. Reescribir `admin-shell.ts` con sidenav completo.
2. Ampliar `admin.routes.ts` con todas las rutas nuevas.
3. Crear `admin/services/admin.service.ts`.
4. Crear componentes de sección uno a uno.
5. Verificar en browser con `dev-up`: login como `admin1@example.com` (o superadmin) → navegar todas las secciones.
6. Crear usuario admin de seed `admin1@example.com` / `Admin123!` si no existe.
