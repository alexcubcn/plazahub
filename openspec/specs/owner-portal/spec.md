# Spec: owner-portal

## Purpose

Portal Angular para el usuario con rol PROPIETARIO. Proporciona acceso a todas las secciones de su ámbito: plazas propias, contratos, pagos, comunicados, reuniones, documentos, directorio, incidencias y sugerencias.

---

## Requirements

### Requirement: Portal propietario con navegación lateral
El sistema SHALL proporcionar al usuario con rol PROPIETARIO un portal con sidebar de navegación que enumere todas las secciones disponibles e indique la sección activa.

#### Scenario: Propietario accede al portal
- **WHEN** un usuario PROPIETARIO navega a `/propietario`
- **THEN** es redirigido al dashboard y ve el sidebar con todas las secciones disponibles

#### Scenario: Sección FLEX solo visible si módulo activo
- **WHEN** el parking tiene el módulo FLEX desactivado
- **THEN** la entrada "Parking Flex" no aparece en el sidebar

#### Scenario: Acceso denegado a otro rol
- **WHEN** un usuario INQUILINO intenta navegar a `/propietario/dashboard`
- **THEN** es redirigido a su portal correspondiente

### Requirement: Dashboard resumen del propietario
El sistema SHALL mostrar al propietario un panel de resumen con: número de plazas propias, contratos activos, pagos pendientes y comunicados no leídos.

#### Scenario: Dashboard con datos
- **WHEN** el propietario accede al dashboard
- **THEN** ve tarjetas con el conteo de plazas, contratos activos, importe total pendiente de pago y número de comunicados no leídos

#### Scenario: Dashboard sin datos muestra estado vacío
- **WHEN** el propietario no tiene plazas ni contratos
- **THEN** cada tarjeta muestra 0 con un mensaje de ayuda contextual

### Requirement: Mis plazas — listado y delegación
El sistema SHALL mostrar al propietario sus plazas con estado, y permitirle activar o desactivar la delegación de gestión al gestor por cada plaza individual.

#### Scenario: Listado de plazas propias
- **WHEN** el propietario accede a `/propietario/plazas`
- **THEN** ve sus plazas con número, planta, estado (badge de color) y si tiene delegación activa

#### Scenario: Propietario activa delegación en una plaza
- **WHEN** el propietario pulsa el toggle de delegación en una plaza
- **THEN** el sistema llama al endpoint correspondiente y actualiza el estado del toggle en la UI

### Requirement: Mis contratos de alquiler
El sistema SHALL mostrar al propietario sus contratos de alquiler con estado, inquilino, fechas e importe mensual.

#### Scenario: Listado de contratos activos e históricos
- **WHEN** el propietario accede a `/propietario/contratos`
- **THEN** ve los contratos agrupados por estado (ACTIVO primero) con datos del inquilino y fechas

#### Scenario: Detalle de contrato
- **WHEN** el propietario pulsa un contrato
- **THEN** ve el detalle completo: plaza, inquilino, fechas, importe y estado de pagos

### Requirement: Mis pagos — alquiler y comunidad
El sistema SHALL mostrar al propietario sus pagos de alquiler y cuotas de comunidad con estado, y permitirle descargar el recibo cuando esté disponible.

#### Scenario: Listado de pagos pendientes
- **WHEN** el propietario accede a `/propietario/pagos`
- **THEN** ve una lista con los pagos ordenados por fecha, con estado coloreado (PENDIENTE en naranja, CONFIRMADO en verde)

#### Scenario: Descarga de recibo
- **WHEN** el propietario pulsa "Descargar recibo" en un pago confirmado
- **THEN** el navegador descarga el PDF del recibo

### Requirement: Comunicados con trazabilidad de lectura
El sistema SHALL mostrar al propietario los comunicados dirigidos a él con indicador visual de leído/no leído, y marcarlos como leídos al abrirlos.

#### Scenario: Listado con badge de no leídos
- **WHEN** el propietario accede a `/propietario/comunicados`
- **THEN** los comunicados no leídos aparecen con un indicador visual destacado y los leídos en estado normal

#### Scenario: Detalle marca como leído automáticamente
- **WHEN** el propietario abre el detalle de un comunicado
- **THEN** el sistema llama a `POST /api/v1/comunicados/{id}/leer` y el indicador desaparece en el listado

### Requirement: Reuniones con RSVP
El sistema SHALL mostrar al propietario las reuniones convocadas y permitirle confirmar o rechazar su asistencia.

#### Scenario: Listado de reuniones con estado de asistencia
- **WHEN** el propietario accede a `/propietario/reuniones`
- **THEN** ve las reuniones con fecha, lugar, modalidad y su estado de asistencia (PENDIENTE / CONFIRMADA / RECHAZADA)

#### Scenario: Confirmar asistencia
- **WHEN** el propietario pulsa "Confirmar asistencia"
- **THEN** el sistema llama a `PUT /api/v1/reuniones/{id}/asistencia` y actualiza el badge en la UI

### Requirement: Documentos de comunidad — descarga
El sistema SHALL mostrar al propietario los documentos de la comunidad y permitirle descargar la versión vigente.

#### Scenario: Listado de documentos
- **WHEN** el propietario accede a `/propietario/documentos`
- **THEN** ve los documentos con nombre, tipo y botón de descarga

#### Scenario: Descarga de documento
- **WHEN** el propietario pulsa "Descargar"
- **THEN** el navegador descarga el fichero correspondiente a la versión vigente

### Requirement: Directorio de contactos importantes
El sistema SHALL mostrar al propietario el directorio de contactos del parking (teléfonos importantes).

#### Scenario: Directorio con contactos activos
- **WHEN** el propietario accede a `/propietario/directorio`
- **THEN** ve los contactos activos ordenados por campo Orden, con nombre, teléfono y categoría

### Requirement: Mis incidencias — crear y seguimiento
El sistema SHALL permitir al propietario crear nuevas incidencias y ver el estado de las suyas.

#### Scenario: Crear incidencia
- **WHEN** el propietario rellena el formulario de nueva incidencia y pulsa Enviar
- **THEN** el sistema crea la incidencia y muestra confirmación con el estado ABIERTA

#### Scenario: Listado de incidencias propias con filtros
- **WHEN** el propietario accede a `/propietario/incidencias`
- **THEN** ve sus incidencias con estado, categoría y urgencia; puede filtrar por estado

### Requirement: Quejas y sugerencias con opción anónima
El sistema SHALL permitir al propietario enviar quejas o sugerencias, con opción de hacerlo de forma anónima.

#### Scenario: Enviar sugerencia identificada
- **WHEN** el propietario envía una sugerencia con anonima=false
- **THEN** el sistema la registra con su identidad y muestra confirmación

#### Scenario: Enviar queja anónima
- **WHEN** el propietario marca la casilla "Enviar de forma anónima" y envía
- **THEN** el sistema registra la queja sin guardar su identidad y muestra confirmación
