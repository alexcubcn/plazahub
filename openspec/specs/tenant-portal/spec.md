# Spec: tenant-portal

## Purpose

Portal del inquilino en PlazaHub: interfaz Angular accesible en `/inquilino` que proporciona al usuario con rol INQUILINO acceso a todas sus secciones relevantes (contrato, pagos, comunicados, reuniones, documentos, directorio, incidencias y sugerencias) con navegación lateral y guards de acceso.

---

## Requirements

### Requirement: Portal inquilino con navegación lateral
El sistema SHALL proporcionar al usuario con rol INQUILINO un portal accesible en `/inquilino` con sidebar de navegación que enumere las secciones disponibles e indique la sección activa. El portal SHALL redirigir a `/inquilino/dashboard` cuando se accede a la raíz.

#### Scenario: Inquilino accede al portal
- **WHEN** un usuario INQUILINO navega a `/inquilino`
- **THEN** es redirigido al dashboard y ve el sidebar con las secciones: Dashboard, Mi contrato, Mis pagos, Comunicados, Reuniones, Documentos, Directorio, Incidencias, Sugerencias

#### Scenario: Acceso denegado a usuario sin rol INQUILINO
- **WHEN** un usuario anónimo navega a `/inquilino/dashboard`
- **THEN** el guard lo redirige a `/auth/login`

### Requirement: Dashboard resumen del inquilino
El sistema SHALL mostrar al inquilino un panel de resumen con: estado de su contrato activo, próximo pago pendiente e importe, y comunicados no leídos.

#### Scenario: Dashboard con contrato activo
- **WHEN** el inquilino accede al dashboard y tiene un contrato activo
- **THEN** ve la plaza asignada, el importe mensual, la fecha de próximo pago y el número de comunicados no leídos

#### Scenario: Dashboard sin contrato activo
- **WHEN** el inquilino no tiene contrato activo
- **THEN** el dashboard muestra un mensaje indicando que no hay contrato activo

### Requirement: Mi contrato — detalle del contrato activo
El sistema SHALL mostrar al inquilino los detalles de su contrato de alquiler activo: plaza, planta, propietario (nombre), fechas de inicio y fin, importe mensual y método de pago pactado.

#### Scenario: Inquilino ve su contrato activo
- **WHEN** el inquilino accede a `/inquilino/contrato`
- **THEN** ve los datos completos de su contrato: plaza, planta, nombre del propietario, fechas e importe mensual

#### Scenario: Sin contrato activo
- **WHEN** el inquilino accede a `/inquilino/contrato` y no tiene contrato activo
- **THEN** ve un estado vacío informándole de que no tiene contrato activo en este momento

### Requirement: Mis pagos — listado y notificación Bizum
El sistema SHALL mostrar al inquilino sus pagos de alquiler y cuotas de comunidad. Para pagos con método Bizum en estado PENDIENTE, SHALL ofrecer un botón "He realizado el pago" que transiciona el estado a NOTIFICADO_POR_INQUILINO.

#### Scenario: Listado de pagos con estados
- **WHEN** el inquilino accede a `/inquilino/pagos`
- **THEN** ve sus pagos ordenados por fecha (más reciente primero) con estado coloreado y tipo (ALQUILER / COMUNIDAD)

#### Scenario: Notificar pago Bizum
- **WHEN** el inquilino pulsa "He realizado el pago" en un pago con método TRANSFERENCIA en estado PENDIENTE
- **THEN** el sistema llama a `PATCH /api/v1/pagos-alquiler/{id}/notificar` y actualiza el estado a NOTIFICADO_POR_INQUILINO en la UI

#### Scenario: Descarga de recibo
- **WHEN** el inquilino pulsa "Descargar recibo" en un pago CONFIRMADO o ENTREGADO_PROPIETARIO
- **THEN** el navegador descarga el PDF del recibo

### Requirement: Comunicados — lectura
El sistema SHALL mostrar al inquilino los comunicados dirigidos a él con indicador de leído/no leído, y marcarlos como leídos al abrirlos.

#### Scenario: Listado con badge de no leídos
- **WHEN** el inquilino accede a `/inquilino/comunicados`
- **THEN** ve los comunicados con badge visual para los no leídos

#### Scenario: Detalle marca como leído
- **WHEN** el inquilino abre el detalle de un comunicado no leído
- **THEN** el sistema llama a `POST /api/v1/comunicados/{id}/leer` automáticamente

### Requirement: Reuniones — RSVP
El sistema SHALL mostrar al inquilino las reuniones convocadas y permitirle confirmar o rechazar su asistencia.

#### Scenario: Confirmar asistencia a reunión
- **WHEN** el inquilino pulsa "Confirmar" en una reunión en estado CONVOCADA
- **THEN** el sistema registra su asistencia como CONFIRMADA y actualiza el badge

### Requirement: Documentos y directorio — lectura
El sistema SHALL mostrar al inquilino los documentos de comunidad y el directorio de contactos del parking, ambos en modo lectura con descarga disponible para documentos.

#### Scenario: Descarga de documento
- **WHEN** el inquilino pulsa "Descargar" en un documento de comunidad
- **THEN** el navegador descarga el fichero correspondiente

#### Scenario: Directorio de contactos
- **WHEN** el inquilino accede a `/inquilino/directorio`
- **THEN** ve los contactos activos del parking con nombre, teléfono y categoría

### Requirement: Incidencias — crear y seguimiento
El sistema SHALL permitir al inquilino crear nuevas incidencias y ver el estado de las suyas propias.

#### Scenario: Crear incidencia desde portal inquilino
- **WHEN** el inquilino rellena el formulario de nueva incidencia y pulsa Enviar
- **THEN** el sistema crea la incidencia en estado ABIERTA y notifica al equipo gestor

#### Scenario: Listado de incidencias propias
- **WHEN** el inquilino accede a `/inquilino/incidencias`
- **THEN** ve solo sus propias incidencias con estado, categoría y urgencia

### Requirement: Quejas y sugerencias con opción anónima
El sistema SHALL permitir al inquilino enviar quejas o sugerencias, con opción de hacerlo de forma anónima.

#### Scenario: Enviar queja anónima
- **WHEN** el inquilino marca "Enviar de forma anónima" y envía la queja
- **THEN** el sistema la registra sin guardar la identidad del inquilino
