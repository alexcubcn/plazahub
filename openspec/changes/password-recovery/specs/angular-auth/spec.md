## ADDED Requirements

### Requirement: Página de recuperación de contraseña

El sistema SHALL disponer de una página Angular en `/auth/forgot-password` con un formulario de un campo (email, requerido, formato email). Al enviarse SHALL llamar a `POST /api/v1/auth/forgot-password` y mostrar el mensaje de confirmación genérico sin redirigir.

#### Scenario: Formulario enviado con éxito

- **WHEN** el usuario introduce un email válido y pulsa "Enviar enlace"
- **THEN** la página muestra "Si el email existe, recibirás un enlace en breve." y oculta el formulario

#### Scenario: Enlace a forgot-password desde login

- **WHEN** el usuario está en `/auth/login`
- **THEN** ve el enlace "¿Olvidaste tu contraseña?" que navega a `/auth/forgot-password`

### Requirement: Página de reseteo de contraseña con token

El sistema SHALL disponer de una página Angular en `/auth/reset-password` que lee el `token` del query param. La página SHALL mostrar un formulario con dos campos (nueva contraseña, confirmar contraseña). Al enviarse SHALL llamar a `POST /api/v1/auth/reset-password`. Si la respuesta es 200 SHALL mostrar confirmación y un enlace a login. Si la respuesta es 400 SHALL mostrar el mensaje de error del backend.

#### Scenario: Token inválido o expirado detectado por backend

- **WHEN** el backend devuelve HTTP 400 al enviar el formulario
- **THEN** la página muestra el mensaje de error del backend (ej. "El enlace ha expirado") sin redirigir

#### Scenario: Reseteo exitoso

- **WHEN** el backend devuelve HTTP 200
- **THEN** la página muestra "Contraseña actualizada correctamente. Ya puedes iniciar sesión." con enlace a `/auth/login`

### Requirement: Página de cambio de contraseña

El sistema SHALL disponer de una página Angular en `/auth/change-password` accesible para cualquier usuario autenticado. La ruta SHALL estar protegida por `authGuard`. La página SHALL tener un formulario con tres campos (contraseña actual, nueva contraseña, confirmar nueva contraseña) y enviar `POST /api/v1/auth/change-password`. Los portales de propietario, inquilino, gestor, vigilante y admin SHALL incluir un enlace a esta página en su menú de usuario o sidenav.

#### Scenario: Cambio exitoso desde cualquier portal

- **WHEN** el usuario rellena correctamente los tres campos y pulsa "Cambiar contraseña"
- **THEN** la página muestra "Contraseña actualizada correctamente." y un enlace para volver al portal
