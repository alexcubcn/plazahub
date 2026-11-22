# Spec: rental-requests

## Purpose

Flujo completo de solicitudes de alquiler: cualquier visitante puede solicitar el alquiler de una plaza disponible; propietarios, administradores y gestores pueden crear solicitudes directas con aprobación opcional inmediata; los roles autorizados pueden listar, aprobar, rechazar y cancelar solicitudes, con notificaciones por email en cada transición relevante.

---

## Requirements

### Requirement: Solicitud pública de alquiler
El sistema SHALL permitir a cualquier visitante (sin cuenta) enviar una `SolicitudAlquiler` para una `PlazaParking` en estado `DISPONIBLE` mediante `POST /api/v1/spots/{id}/solicitudes-alquiler` (AllowAnonymous). La solicitud SHALL almacenar: `plaza_id`, `parking_id` (del tenant), `nombre` (requerido, max 100), `email` (requerido, formato válido, max 256), `telefono` (requerido, max 20), `mensaje` (opcional, max 500), `estado` (`PENDIENTE|APROBADA|RECHAZADA|CANCELADA`), `created_at`. Una plaza puede tener N solicitudes simultáneas en estado `PENDIENTE`.

#### Scenario: Visitante envía solicitud a plaza disponible
- **WHEN** `POST /api/v1/spots/{id}/solicitudes-alquiler` con datos válidos y la plaza está en estado `DISPONIBLE`
- **THEN** el sistema crea la solicitud con estado `PENDIENTE` y responde HTTP 201

#### Scenario: Solicitud a plaza no disponible
- **WHEN** `POST /api/v1/spots/{id}/solicitudes-alquiler` y la plaza tiene estado distinto de `DISPONIBLE`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la plaza no está disponible para alquiler

#### Scenario: Solicitud con email inválido
- **WHEN** `POST /api/v1/spots/{id}/solicitudes-alquiler` con campo `email` sin formato válido
- **THEN** el sistema responde HTTP 400 con detalles de validación

### Requirement: Creación directa de solicitud por propietario o gestor (inquilino directo)
El sistema SHALL permitir a ADMIN, PROPIETARIO y GESTOR (para plazas delegadas) crear una `SolicitudAlquiler` directamente mediante `POST /api/v1/solicitudes-alquiler` (autenticado) con los datos del futuro inquilino. El campo opcional `aprobacionInmediata: bool` (default `false`) SHALL permitir crear la solicitud y aprobarla en un único paso, disparando el mismo flujo de onboarding (invitación o enlace directo). Este flujo no envía notificación al propietario/gestor (ellos son quien la crea); sí envía email de confirmación/invitación al futuro inquilino si `aprobacionInmediata = true`.

#### Scenario: PROPIETARIO crea solicitud directa con aprobación inmediata
- **WHEN** PROPIETARIO hace `POST /api/v1/solicitudes-alquiler` con datos del inquilino y `aprobacionInmediata: true`
- **THEN** el sistema crea la solicitud en estado `APROBADA`, crea `InvitacionRegistro` con `rol_destino = INQUILINO` si el email no tiene cuenta, y envía email de bienvenida/activación al futuro inquilino; HTTP 201

#### Scenario: ADMIN crea solicitud directa sin aprobación inmediata
- **WHEN** ADMIN hace `POST /api/v1/solicitudes-alquiler` con datos del inquilino y sin campo `aprobacionInmediata` (o `false`)
- **THEN** el sistema crea la solicitud en estado `PENDIENTE`; el ADMIN puede aprobarla después desde el panel; HTTP 201

#### Scenario: GESTOR crea solicitud directa para plaza no delegada
- **WHEN** GESTOR hace `POST /api/v1/solicitudes-alquiler` especificando una plaza con `delegada_a_gestor = false`
- **THEN** el sistema responde HTTP 403

### Requirement: Notificación al propietario o gestor al recibir solicitud
El sistema SHALL enviar un email de notificación vía SendGrid al recibir una `SolicitudAlquiler`. El destinatario SHALL ser: el propietario de la plaza (su email del `PropietarioProfile`) si la plaza tiene `delegada_a_gestor = false`; el GESTOR activo del parking si `delegada_a_gestor = true`. El email SHALL incluir: nombre, email, teléfono y mensaje del solicitante, número de plaza, y un enlace al panel de gestión.

#### Scenario: Notificación al propietario cuando plaza no delegada
- **WHEN** se crea una `SolicitudAlquiler` para una plaza con `delegada_a_gestor = false`
- **THEN** el sistema envía email de notificación al email del `PropietarioProfile` de esa plaza

#### Scenario: Notificación al gestor cuando plaza delegada
- **WHEN** se crea una `SolicitudAlquiler` para una plaza con `delegada_a_gestor = true`
- **THEN** el sistema envía email de notificación a la cuenta GESTOR del parking

#### Scenario: Plaza sin propietario asignado
- **WHEN** se crea una `SolicitudAlquiler` para una plaza sin `PropietarioProfile` vinculado
- **THEN** el sistema crea la solicitud correctamente y envía la notificación al ADMIN del parking

### Requirement: Listado y consulta de solicitudes
El sistema SHALL permitir consultar las solicitudes de alquiler a los roles autorizados. ADMIN y PROPIETARIO (de la plaza) pueden ver todas las solicitudes de sus plazas. GESTOR puede ver solicitudes de plazas con `delegada_a_gestor = true`. El endpoint SHALL ser `GET /api/v1/spots/{id}/solicitudes-alquiler` y `GET /api/v1/solicitudes-alquiler` (listado global filtrable por `estado` y `plaza_id`).

#### Scenario: ADMIN lista todas las solicitudes del parking
- **WHEN** ADMIN hace `GET /api/v1/solicitudes-alquiler`
- **THEN** el sistema devuelve todas las solicitudes del parking resuelto por tenant, ordenadas por `created_at` descendente; HTTP 200

#### Scenario: PROPIETARIO lista solicitudes de sus plazas
- **WHEN** PROPIETARIO hace `GET /api/v1/solicitudes-alquiler`
- **THEN** el sistema devuelve solo las solicitudes de plazas cuyo `propietario_id` coincide con su `PropietarioProfile`

#### Scenario: GESTOR lista solicitudes de plazas delegadas
- **WHEN** GESTOR hace `GET /api/v1/solicitudes-alquiler`
- **THEN** el sistema devuelve solo las solicitudes de plazas con `delegada_a_gestor = true` en el parking

#### Scenario: Solicitud no pertenece al parking del tenant
- **WHEN** se intenta acceder a una `SolicitudAlquiler` de otro parking
- **THEN** el sistema responde HTTP 404

### Requirement: Aprobación de solicitud con onboarding del inquilino
El sistema SHALL permitir aprobar una `SolicitudAlquiler` en estado `PENDIENTE` mediante `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ "estado": "APROBADA" }`. Al aprobar, el sistema SHALL: (1) verificar si existe un `ApplicationUser` activo con el email del solicitante; (2) si no existe, crear una `InvitacionRegistro` con `rol_destino = INQUILINO` y enviar email de aprobación con enlace de activación; (3) si existe, enlazar directamente sin crear invitación; (4) enviar email de confirmación al solicitante en ambos casos. Solo ADMIN, PROPIETARIO de la plaza o GESTOR (si plaza delegada) pueden aprobar.

#### Scenario: Aprobación de solicitante sin cuenta
- **WHEN** PROPIETARIO hace `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ "estado": "APROBADA" }` y el email del solicitante no tiene `ApplicationUser`
- **THEN** la solicitud pasa a `APROBADA`, el sistema crea `InvitacionRegistro` con `rol_destino = INQUILINO` y envía email al solicitante con enlace de activación; HTTP 200

#### Scenario: Aprobación de solicitante con cuenta existente
- **WHEN** PROPIETARIO hace `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ "estado": "APROBADA" }` y el email ya tiene `ApplicationUser` activo
- **THEN** la solicitud pasa a `APROBADA` sin crear invitación; el sistema envía email de confirmación al solicitante; HTTP 200

#### Scenario: Solo una solicitud aprobada por plaza en un momento dado
- **WHEN** se intenta aprobar una `SolicitudAlquiler` para una plaza que ya tiene otra solicitud en estado `APROBADA`
- **THEN** el sistema responde HTTP 422 con mensaje "Esta plaza ya tiene una solicitud aprobada pendiente de formalizar contrato"

#### Scenario: GESTOR intenta aprobar solicitud de plaza no delegada
- **WHEN** GESTOR hace `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ "estado": "APROBADA" }` y la plaza tiene `delegada_a_gestor = false`
- **THEN** el sistema responde HTTP 403

### Requirement: Formulario público de solicitud en ficha de alquiler
El sistema SHALL mostrar un formulario de solicitud de alquiler en la ficha pública de la plaza (`/plazas/alquiler/:id`). El formulario SHALL contener los campos: `nombre` (requerido), `email` (requerido, formato email), `telefono` (requerido), `mensaje` (opcional). Al enviarse con éxito SHALL mostrar un estado de confirmación en la misma página sin redirigir. El formulario SHALL llamar a `POST /api/v1/spots/{id}/solicitudes-alquiler`.

#### Scenario: Visitante envía solicitud desde la ficha pública
- **WHEN** el visitante rellena el formulario con nombre, email y teléfono válidos y pulsa "Enviar solicitud"
- **THEN** se llama al endpoint, el formulario se sustituye por un mensaje de confirmación ("Tu solicitud ha sido enviada. Te contactaremos pronto.")

#### Scenario: Envío con campos inválidos
- **WHEN** el visitante pulsa enviar con algún campo requerido vacío o email inválido
- **THEN** se muestran los errores de validación en los campos correspondientes sin llamar al backend

#### Scenario: Error en el envío
- **WHEN** el backend devuelve un error (422, 500)
- **THEN** se muestra un mensaje de error en el formulario sin reiniciar los campos

### Requirement: Sección de solicitudes de alquiler en portal Propietario
El sistema SHALL proporcionar al PROPIETARIO una sección "Solicitudes de alquiler" en su portal (`/propietario/solicitudes`) que muestre las solicitudes pendientes de sus plazas. El propietario SHALL poder aprobar o rechazar cada solicitud en estado `PENDIENTE`. Al aprobar, si el solicitante no tiene cuenta, el backend crea una `InvitacionRegistro` y envía el email de activación automáticamente. La sección SHALL estar accesible desde el sidenav del portal de propietario.

#### Scenario: Propietario ve solicitudes de sus plazas
- **WHEN** el PROPIETARIO navega a "Solicitudes de alquiler"
- **THEN** ve únicamente las solicitudes de las plazas que le pertenecen, con estado PENDIENTE primero

#### Scenario: Propietario aprueba una solicitud
- **WHEN** el PROPIETARIO pulsa "Aprobar" en una solicitud PENDIENTE
- **THEN** la solicitud desaparece del listado de pendientes y el sistema muestra confirmación de que se ha enviado la invitación al solicitante

#### Scenario: Propietario rechaza una solicitud
- **WHEN** el PROPIETARIO pulsa "Rechazar" en una solicitud PENDIENTE
- **THEN** la solicitud desaparece del listado y el sistema muestra confirmación del rechazo

### Requirement: Rechazo y cancelación de solicitudes
El sistema SHALL permitir rechazar una solicitud en `PENDIENTE` (`RECHAZADA`) y cancelar una solicitud en `PENDIENTE` o `APROBADA` (`CANCELADA`). Al rechazar, el sistema SHALL enviar email de notificación al solicitante. La cancelación puede ser iniciada por el propio solicitante (si tiene cuenta) o por ADMIN/PROPIETARIO/GESTOR delegado.

#### Scenario: PROPIETARIO rechaza solicitud con notificación
- **WHEN** PROPIETARIO hace `PATCH /api/v1/solicitudes-alquiler/{id}/estado` con `{ "estado": "RECHAZADA" }`
- **THEN** la solicitud pasa a `RECHAZADA` y el sistema envía email al solicitante informando del rechazo; HTTP 200

#### Scenario: Rechazo de solicitud no pendiente
- **WHEN** se intenta rechazar una solicitud en estado distinto de `PENDIENTE`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la transición no está permitida
