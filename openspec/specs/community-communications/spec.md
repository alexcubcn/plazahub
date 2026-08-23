# Spec: Community Communications

**Purpose**: Gestión de comunicados y circulares con trazabilidad de lectura individual, y convocatoria de reuniones con RSVP de propietarios y publicación de actas.

---

## Requirements
### Requirement: Publicación de comunicados por el ADMIN
El sistema SHALL permitir al ADMIN (y al GESTOR con permiso explícito del ADMIN) publicar comunicados dirigidos a todos los propietarios activos y/o inquilinos activos del parking. Cada comunicado tendrá: título, cuerpo (texto HTML), tipo (`CIRCULAR` | `AVISO` | `INFORMACION`), destinatarios (`PROPIETARIOS` | `INQUILINOS` | `TODOS`), fecha de publicación y autor. Al publicar, el sistema SHALL enviar una notificación SendGrid a cada destinatario.

#### Scenario: ADMIN publica un comunicado y los propietarios reciben email
- **WHEN** un ADMIN llama a `POST /api/v1/comunicados` con tipo CIRCULAR y destinatarios PROPIETARIOS
- **THEN** el sistema SHALL crear el comunicado, marcarlo como publicado y enviar un email SendGrid a cada propietario activo del parking

#### Scenario: Propietario marca un comunicado como leído
- **WHEN** un PROPIETARIO llama a `POST /api/v1/comunicados/{id}/leer`
- **THEN** el sistema SHALL crear un registro `LecturaComunicado` con la fecha de lectura para ese usuario y comunicado

#### Scenario: ADMIN ve el recuento de lecturas de un comunicado
- **WHEN** un ADMIN llama a `GET /api/v1/comunicados/{id}`
- **THEN** el sistema SHALL devolver el comunicado con `totalDestinatarios` (int) y `totalLecturas` (int)

#### Scenario: Propietario lista comunicados no leídos primero
- **WHEN** un PROPIETARIO llama a `GET /api/v1/comunicados`
- **THEN** el sistema SHALL devolver la lista de comunicados del parking ordenados con los no leídos primero, después por fecha de publicación DESC, con campo `leido: bool` por cada entrada

#### Scenario: Rol no destinatario no puede ver el comunicado
- **WHEN** un INQUILINO intenta ver un comunicado con destinatarios PROPIETARIOS
- **THEN** el sistema SHALL devolver HTTP 403

---

### Requirement: Gestión de reuniones de la comunidad
El sistema SHALL permitir al ADMIN crear convocatorias de reunión con: título, descripción/orden del día, fecha y hora, lugar (texto libre), y modalidad (`PRESENCIAL` | `ONLINE` | `HIBRIDA`). Al crear la reunión el sistema SHALL notificar por email a todos los propietarios activos. Los propietarios podrán confirmar o rechazar asistencia. Tras la reunión el ADMIN podrá publicar el acta (texto libre).

#### Scenario: ADMIN convoca una reunión y propietarios reciben notificación
- **WHEN** un ADMIN llama a `POST /api/v1/reuniones`
- **THEN** el sistema SHALL crear la reunión en estado CONVOCADA y enviar email SendGrid con los detalles a todos los propietarios activos del parking

#### Scenario: Propietario confirma asistencia a una reunión
- **WHEN** un PROPIETARIO llama a `PUT /api/v1/reuniones/{id}/asistencia` con estado CONFIRMADA
- **THEN** el sistema SHALL actualizar o crear su registro `AsistenciaReunion` con estado CONFIRMADA

#### Scenario: ADMIN publica el acta de una reunión celebrada
- **WHEN** un ADMIN llama a `PUT /api/v1/reuniones/{id}/acta` con el texto del acta
- **THEN** el sistema SHALL actualizar la reunión con el acta y cambiar su estado a CELEBRADA, y notificar a los propietarios de que el acta está disponible

#### Scenario: ADMIN cancela una reunión
- **WHEN** un ADMIN llama a `PUT /api/v1/reuniones/{id}/cancelar`
- **THEN** el sistema SHALL cambiar el estado de la reunión a CANCELADA y notificar a todos los propietarios que habían confirmado asistencia

#### Scenario: Propietario ve listado de reuniones con su estado de asistencia
- **WHEN** un PROPIETARIO llama a `GET /api/v1/reuniones`
- **THEN** el sistema SHALL devolver las reuniones del parking con el campo `miAsistencia: PENDIENTE|CONFIRMADA|RECHAZADA` según el registro del propietario autenticado

#### Scenario: Inquilino no puede ver ni confirmar asistencia a reuniones
- **WHEN** un INQUILINO llama a `GET /api/v1/reuniones`
- **THEN** el sistema SHALL devolver HTTP 403
