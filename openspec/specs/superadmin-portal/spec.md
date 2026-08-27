# Capability: superadmin-portal

## Purpose

Portal Angular `/superadmin/*` exclusivo para el rol SUPER_ADMIN. Permite gestionar todos los parkings de la plataforma: crear nuevos clientes, activar/desactivar módulos premium y ver el estado global de la plataforma.

## Requirements

### Requirement: Shell con navegación responsive
El sistema SHALL mostrar un portal con sidenav lateral (modo `side` en desktop, `over` en móvil) bajo la ruta `/superadmin`, con ítems: Dashboard, Parkings. Al acceder a `/superadmin` SHALL redirigir a `/superadmin/dashboard`. El portal SHALL ser accesible únicamente por usuarios con rol `SUPER_ADMIN`; cualquier otro rol SHALL ser redirigido al login.

#### Scenario: Acceso autenticado como SUPER_ADMIN
- **WHEN** un usuario con rol SUPER_ADMIN accede a `/superadmin`
- **THEN** el sistema muestra el shell con sidenav y redirige a `/superadmin/dashboard`

#### Scenario: Acceso denegado a otros roles
- **WHEN** un usuario con rol ADMIN o inferior accede a `/superadmin/*`
- **THEN** el sistema redirige a `/auth/login`

---

### Requirement: Dashboard global de plataforma
El sistema SHALL mostrar en `/superadmin/dashboard` KPIs globales: número total de parkings, número de parkings con admin activo vs. invitación pendiente, y número de módulos premium activos en total en la plataforma.

#### Scenario: KPIs calculados desde datos reales
- **WHEN** el SUPER_ADMIN accede al dashboard
- **THEN** los KPIs reflejan el estado actual de `GET /api/v1/parkings` y módulos

---

### Requirement: Listado de parkings
El sistema SHALL mostrar en `/superadmin/parkings` el listado de todos los parkings de la plataforma. Por cada parking SHALL mostrar: slug, plan, estado del admin (activo / invitación pendiente), módulos activos (chips). SHALL incluir enlace o acción para crear un nuevo parking.

#### Scenario: Estado admin visible por parking
- **WHEN** un parking tiene `adminInvitacionPendiente: true`
- **THEN** se muestra el badge "Invitación pendiente" junto al email del admin
- **AND** cuando el admin acepta la invitación, el badge cambia a "Activo"

#### Scenario: Módulos activos por parking
- **WHEN** un parking tiene módulos activos
- **THEN** se muestran chips de color para cada módulo (FLEX, BARRERAS, REPORTING_AVANZADO)

---

### Requirement: Crear nuevo parking
El sistema SHALL proporcionar un formulario de creación de parking en un solo paso con los campos: slug (subdominio), adminEmail (email del administrador del parking), plan (ESTANDAR | PREMIUM), dominioCustom (opcional). Al enviar SHALL llamar a `POST /api/v1/parkings` con `{ slug, adminEmail, plan, dominioCustom }`. El backend crea el parking y envía automáticamente una invitación de registro al adminEmail con rol ADMIN.

#### Scenario: Parking creado con invitación automática
- **GIVEN** el SUPER_ADMIN completa el formulario con slug "valencia" y adminEmail "admin@valencia.com"
- **WHEN** envía el formulario
- **THEN** el sistema llama a `POST /api/v1/parkings`, el parking se crea con `AdminId = null`, y se envía un email de invitación a "admin@valencia.com"
- **AND** el nuevo parking aparece en el listado con estado "Invitación pendiente"

#### Scenario: Validación de slug duplicado
- **WHEN** se intenta crear un parking con un slug ya existente
- **THEN** el sistema devuelve HTTP 422 y el formulario muestra el error

---

### Requirement: Gestión de módulos premium por parking
El sistema SHALL permitir al SUPER_ADMIN activar y desactivar módulos premium (FLEX, BARRERAS, REPORTING_AVANZADO) por parking mediante toggles. SHALL llamar a `POST /api/v1/parkings/{parkingId}/modulos/{modulo}` para activar y `DELETE` para desactivar. El cambio SHALL reflejarse inmediatamente en la UI.

#### Scenario: Activar módulo FLEX en un parking
- **WHEN** el SUPER_ADMIN activa el toggle FLEX para un parking
- **THEN** el sistema llama a `POST /api/v1/parkings/{parkingId}/modulos/FLEX`
- **AND** el chip FLEX aparece activo en el listado de ese parking

#### Scenario: Desactivar módulo
- **WHEN** el SUPER_ADMIN desactiva un toggle de módulo activo
- **THEN** el sistema llama a `DELETE /api/v1/parkings/{parkingId}/modulos/{modulo}`
- **AND** el chip desaparece del listado
