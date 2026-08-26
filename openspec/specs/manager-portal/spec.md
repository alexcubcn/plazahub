# Spec: manager-portal

## Purpose

Portal Angular para el rol GESTOR que permite operar el parking en garita: gestión de turnos, cobros, plazas delegadas, solicitudes de alquiler, incidencias y comunicados.

## Requirements

### Requirement: Shell con navegación responsive
El sistema SHALL mostrar un portal con sidenav lateral (modo `side` en desktop, `over` en móvil) que incluya las secciones: Dashboard, Turno, Historial de turnos, Plazas delegadas, Cobros en garita, Solicitudes de alquiler, Incidencias, Comunicados. Si el módulo FLEX está activo, SHALL mostrar una entrada adicional "Parking Flex" (placeholder, sin implementación).

#### Scenario: Acceso autenticado como gestor
- **WHEN** un usuario con rol GESTOR accede a `/gestor`
- **THEN** el sistema muestra el shell con sidenav y redirige a `/gestor/dashboard`

#### Scenario: Placeholder Flex visible con módulo activo
- **WHEN** el módulo FLEX está activo en el parking
- **THEN** el sidenav muestra la entrada "Parking Flex" tras las demás secciones

#### Scenario: Placeholder Flex oculto sin módulo
- **WHEN** el módulo FLEX no está activo
- **THEN** la entrada "Parking Flex" no aparece en el sidenav

---

### Requirement: Dashboard con estado operativo
El sistema SHALL mostrar en el dashboard: estado del turno activo (abierto/cerrado), número de pagos pendientes del día en plazas delegadas, número de plazas delegadas activas y número de solicitudes de alquiler pendientes.

#### Scenario: Turno activo en dashboard
- **WHEN** hay un turno activo abierto por el gestor
- **THEN** el dashboard muestra la hora de inicio del turno y un CTA para ir a la sección Turno

#### Scenario: Sin turno activo en dashboard
- **WHEN** no hay turno activo
- **THEN** el dashboard muestra un aviso prominente con CTA "Abrir turno"

---

### Requirement: Gestión de turno activo
El sistema SHALL permitir al gestor abrir un turno (si no hay ninguno activo), ver el turno activo con tiempo transcurrido, y cerrar el turno con un formulario de cuadre de caja que requiera confirmación.

#### Scenario: Abrir turno
- **WHEN** el gestor pulsa "Abrir turno" y no hay turno activo
- **THEN** el sistema llama a `POST /api/v1/turnos` y muestra el turno recién abierto con temporizador

#### Scenario: Cierre de turno con cuadre
- **WHEN** el gestor introduce efectivo cobrado y efectivo entregado a propietarios y confirma el cierre
- **THEN** el sistema calcula el saldo en caja (cobrado − entregado), llama a `PATCH /api/v1/turnos/{id}/cierre` y muestra el resumen del turno cerrado

#### Scenario: Confirmación obligatoria antes de cerrar
- **WHEN** el gestor pulsa "Cerrar turno"
- **THEN** el sistema muestra un dialog de confirmación antes de ejecutar el cierre

---

### Requirement: Historial de turnos
El sistema SHALL mostrar la lista de turnos cerrados del gestor con fecha, duración, efectivo cobrado y saldo en caja.

#### Scenario: Lista de turnos cerrados
- **WHEN** el gestor accede a Historial de turnos
- **THEN** el sistema muestra los turnos del gestor ordenados por fecha descendente, con resumen económico de cada uno

---

### Requirement: Plazas delegadas
El sistema SHALL mostrar la lista de plazas donde `delegada_a_gestor = true` en el parking, con su estado y el inquilino activo (si existe).

#### Scenario: Lista de plazas delegadas
- **WHEN** el gestor accede a Plazas delegadas
- **THEN** el sistema muestra las plazas con estado, número de plaza, propietario e inquilino activo si existe

#### Scenario: Plaza sin inquilino
- **WHEN** una plaza delegada no tiene contrato activo
- **THEN** el sistema muestra "Sin inquilino" en lugar de datos del inquilino

---

### Requirement: Cobros en garita
El sistema SHALL mostrar los pagos pendientes de plazas delegadas y permitir registrar el cobro en efectivo (estado `EN_GARITA`) o confirmar un Bizum notificado por el inquilino.

#### Scenario: Registrar pago en efectivo
- **WHEN** el gestor pulsa "Cobrado en garita" en un pago con estado PENDIENTE y método EFECTIVO
- **THEN** el sistema llama a `PATCH /api/v1/pagos/{id}/estado` con `{ estado: "EN_GARITA" }` y actualiza la lista

#### Scenario: Confirmar Bizum
- **WHEN** el gestor pulsa "Confirmar Bizum" en un pago con estado NOTIFICADO_POR_INQUILINO
- **THEN** el sistema llama a `PATCH /api/v1/pagos/{id}/estado` con `{ estado: "CONFIRMADO" }` y actualiza la lista

#### Scenario: Descargar recibo
- **WHEN** el gestor pulsa "Recibo" en un pago confirmado
- **THEN** el sistema descarga el PDF del recibo desde `GET /api/v1/pagos/{id}/recibo`

---

### Requirement: Solicitudes de alquiler
El sistema SHALL mostrar las solicitudes de alquiler pendientes de plazas delegadas al gestor y permitir aprobarlas o rechazarlas.

#### Scenario: Aprobar solicitud
- **WHEN** el gestor pulsa "Aprobar" en una solicitud PENDIENTE
- **THEN** el sistema llama a `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ estado: "APROBADA" }` y la solicitud desaparece de la lista de pendientes

#### Scenario: Rechazar solicitud con motivo
- **WHEN** el gestor pulsa "Rechazar" e introduce un motivo
- **THEN** el sistema llama a `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ estado: "RECHAZADA", motivo }` y la solicitud desaparece de la lista

---

### Requirement: Incidencias
El sistema SHALL permitir al gestor crear incidencias (tipo, urgencia, descripción) y ver las incidencias abiertas del parking.

#### Scenario: Crear incidencia
- **WHEN** el gestor rellena el formulario de nueva incidencia y envía
- **THEN** el sistema llama a `POST /api/v1/incidencias` y añade la incidencia a la lista

#### Scenario: Ver incidencias del parking
- **WHEN** el gestor accede a Incidencias
- **THEN** el sistema muestra las incidencias del parking ordenadas por urgencia y fecha

---

### Requirement: Comunicados (lectura)
El sistema SHALL mostrar los comunicados del parking en modo lectura.

#### Scenario: Lista de comunicados
- **WHEN** el gestor accede a Comunicados
- **THEN** el sistema muestra los comunicados del parking ordenados por fecha descendente
