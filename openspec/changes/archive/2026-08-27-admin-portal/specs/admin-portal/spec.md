# Spec: admin-portal

## Purpose

Portal Angular para el rol ADMIN que permite administrar íntegramente el parking: gestión de plazas, propietarios, contratos, pagos, solicitudes de alquiler, usuarios, turnos, comunicados, incidencias y configuración del parking.

## Requirements

### Requirement: Shell con navegación responsive
El sistema SHALL mostrar un portal con sidenav lateral (modo `side` en desktop, `over` en móvil) que incluya las secciones: Dashboard, Plazas, Propietarios, Contratos, Pagos, Solicitudes, Usuarios, Turnos, Comunicados, Incidencias, Configuración.

#### Scenario: Acceso autenticado como admin
- **WHEN** un usuario con rol ADMIN accede a `/admin`
- **THEN** el sistema muestra el shell con sidenav y redirige a `/admin/dashboard`

---

### Requirement: Dashboard operativo
El sistema SHALL mostrar en el dashboard un resumen operativo del parking: número de plazas disponibles y ocupadas, contratos activos, pagos pendientes del mes, solicitudes de alquiler pendientes y si hay turno activo.

#### Scenario: Sin turno activo
- **WHEN** no hay turno activo abierto por ningún gestor
- **THEN** el dashboard lo indica visualmente sin bloquear la navegación

#### Scenario: Solicitudes pendientes
- **WHEN** hay solicitudes de alquiler sin aprobar
- **THEN** el dashboard muestra el recuento con enlace a la sección Solicitudes

---

### Requirement: Gestión de plazas
El sistema SHALL mostrar el listado completo de plazas del parking con su estado, propietario, flag `delegada_a_gestor` y si tienen contrato activo. El admin SHALL poder cambiar el estado de una plaza y habilitar/deshabilitar la delegación al gestor.

#### Scenario: Cambiar estado de plaza
- **WHEN** el admin selecciona una nueva estado para una plaza
- **THEN** el sistema llama a `PATCH /api/v1/spots/{id}/estado` y actualiza la vista

#### Scenario: Habilitar delegación al gestor
- **WHEN** el admin activa `delegada_a_gestor` en una plaza
- **THEN** el sistema llama a `PATCH /api/v1/spots/{id}/delegacion` con `{ delegadaAGestor: true }`

---

### Requirement: Gestión de propietarios
El sistema SHALL listar los propietarios del parking y permitir al admin invitar nuevos propietarios enviando una invitación de registro, y dar de baja a propietarios existentes.

#### Scenario: Invitar propietario
- **WHEN** el admin introduce el email del nuevo propietario
- **THEN** el sistema llama a `POST /api/v1/invitations` con rol `PROPIETARIO` y el sistema envía el email de invitación

#### Scenario: Dar de baja propietario
- **WHEN** el admin pulsa "Dar de baja" en un propietario
- **THEN** el sistema solicita confirmación y llama a `DELETE /api/v1/propietarios/{id}`

---

### Requirement: Gestión de contratos
El sistema SHALL mostrar el listado de contratos del parking (activos e históricos) con plaza, inquilino, precio y estado. El admin SHALL poder crear contratos y cambiar su estado.

#### Scenario: Listar contratos
- **WHEN** el admin accede a la sección Contratos
- **THEN** el sistema muestra todos los contratos del parking con filtros por estado

#### Scenario: Finalizar contrato
- **WHEN** el admin pulsa "Finalizar" en un contrato activo y confirma
- **THEN** el sistema llama a `PATCH /api/v1/contratos/{id}/estado` con `{ estado: "FINALIZADO" }`

---

### Requirement: Gestión de pagos
El sistema SHALL mostrar los pagos de alquiler del parking con filtros por estado, plaza y periodo. El admin SHALL poder actualizar el estado de los pagos y ver los morosos de comunidad.

#### Scenario: Filtrar pagos por estado
- **WHEN** el admin selecciona un filtro de estado (PENDIENTE, EN_GARITA, CONFIRMADO, etc.)
- **THEN** el sistema muestra solo los pagos que coincidan

#### Scenario: Actualizar estado de pago
- **WHEN** el admin cambia el estado de un pago
- **THEN** el sistema llama a `PATCH /api/v1/pagos/{id}/estado` y actualiza la lista

---

### Requirement: Gestión de solicitudes de alquiler
El sistema SHALL mostrar las solicitudes de alquiler pendientes de plazas no delegadas al gestor y permitir al admin aprobarlas o rechazarlas.

#### Scenario: Aprobar solicitud
- **WHEN** el admin pulsa "Aprobar" en una solicitud PENDIENTE
- **THEN** el sistema llama a `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ estado: "APROBADA" }`

#### Scenario: Rechazar solicitud
- **WHEN** el admin pulsa "Rechazar" en una solicitud PENDIENTE
- **THEN** el sistema llama a `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ estado: "RECHAZADA" }`

---

### Requirement: Gestión de usuarios del parking
El sistema SHALL mostrar todos los usuarios del parking (propietarios, gestores, inquilinos) con su rol. El admin SHALL poder invitar nuevos gestores enviando una invitación de registro.

#### Scenario: Invitar gestor
- **WHEN** el admin introduce el email del nuevo gestor
- **THEN** el sistema llama a `POST /api/v1/invitations` con rol `GESTOR` y envía el email de invitación

---

### Requirement: Turnos e historial
El sistema SHALL mostrar el historial de turnos cerrados del parking con resumen económico de cada uno. El admin SHALL poder ver y editar la configuración de turnos (`ConfiguracionTurnos`).

#### Scenario: Ver historial de turnos
- **WHEN** el admin accede a la sección Turnos
- **THEN** el sistema muestra los turnos cerrados ordenados por fecha descendente

#### Scenario: Editar configuración de turnos
- **WHEN** el admin guarda los cambios en ConfiguracionTurnos
- **THEN** el sistema llama a `PUT /api/v1/parkings/{parkingId}/configuracion-turnos`

---

### Requirement: Comunicados
El sistema SHALL permitir al admin crear comunicados/circulares para los usuarios del parking y listar los comunicados publicados.

#### Scenario: Crear comunicado
- **WHEN** el admin completa el formulario de nuevo comunicado (título, cuerpo, destinatarios)
- **THEN** el sistema llama a `POST /api/v1/comunicados` y añade el comunicado a la lista

---

### Requirement: Incidencias
El sistema SHALL mostrar las incidencias del parking con filtros de estado y urgencia. El admin SHALL poder cambiar el estado de una incidencia.

#### Scenario: Ver incidencias con filtros
- **WHEN** el admin filtra por estado o urgencia
- **THEN** el sistema muestra solo las incidencias que coincidan

#### Scenario: Cambiar estado de incidencia
- **WHEN** el admin selecciona un nuevo estado para una incidencia
- **THEN** el sistema llama a `PATCH /api/v1/incidencias/{id}/estado` y actualiza la lista

---

### Requirement: Configuración del parking
El sistema SHALL mostrar los datos del parking actual (nombre, slug, plan) y los módulos premium activos, en modo lectura. La activación de módulos es exclusiva del SUPER_ADMIN.

#### Scenario: Ver módulos activos
- **WHEN** el admin accede a Configuración
- **THEN** el sistema muestra qué módulos (FLEX, BARRERAS, REPORTING_AVANZADO) están activos, sin botones de activación
