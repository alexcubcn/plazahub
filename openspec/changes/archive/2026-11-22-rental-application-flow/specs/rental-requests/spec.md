## ADDED Requirements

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
