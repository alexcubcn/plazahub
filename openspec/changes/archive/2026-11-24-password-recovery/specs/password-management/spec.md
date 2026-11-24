# Spec: password-management

## Purpose

Flujos de recuperación y cambio de contraseña para todos los usuarios de PlazaHub: recuperación por email (token de un solo uso) y cambio de contraseña autenticado.

---

## Requirements

### Requirement: Recuperación de contraseña por email

El sistema SHALL exponer `POST /api/v1/auth/forgot-password` (AllowAnonymous) aceptando `{ email: string }`. El sistema SHALL crear un `PasswordResetToken` (token UUID hasheado con SHA-256, expiración 1 hora) y enviar un email via SendGrid con el link de reseteo al usuario si existe y está activo. La respuesta SHALL ser siempre HTTP 200 con un mensaje genérico en español, independientemente de si el email existe, para no revelar información sobre los usuarios registrados. Los tokens anteriores del mismo usuario SHALL invalidarse al crear uno nuevo.

#### Scenario: Email existente y activo

- **WHEN** `POST /api/v1/auth/forgot-password` con `{ email }` de un usuario activo
- **THEN** el sistema crea un `PasswordResetToken`, envía email con el link `{Frontend:BaseUrl}/auth/reset-password?token={raw}`, y responde HTTP 200 con `{ "success": true, "data": { "message": "Si el email existe, recibirás un enlace en breve." } }`

#### Scenario: Email no existente o cuenta inactiva

- **WHEN** `POST /api/v1/auth/forgot-password` con un email no registrado o de cuenta inactiva
- **THEN** el sistema NO crea token ni envía email, pero responde HTTP 200 con el mismo mensaje genérico

#### Scenario: Token anterior invalidado al pedir nuevo reset

- **WHEN** el usuario solicita un segundo reset antes de que expire el primero
- **THEN** el token anterior queda marcado como inválido (`UsedAt = UtcNow`) y solo el nuevo es válido

### Requirement: Reseteo de contraseña con token

El sistema SHALL exponer `POST /api/v1/auth/reset-password` (AllowAnonymous) aceptando `{ token: string, newPassword: string, confirmPassword: string }`. El sistema SHALL verificar que el token no ha expirado ni sido usado, aplicar la nueva contraseña con `UserManager.ResetPasswordAsync`, y marcar el token como usado. Si la contraseña no cumple los requisitos de ASP.NET Identity, SHALL devolver HTTP 400 con el mensaje de validación en español.

#### Scenario: Token válido y contraseña correcta

- **WHEN** `POST /api/v1/auth/reset-password` con token no expirado, no usado, y `newPassword == confirmPassword` que cumple los requisitos
- **THEN** la contraseña se actualiza, el token queda marcado como usado (`UsedAt = UtcNow`), responde HTTP 200

#### Scenario: Token expirado

- **WHEN** `POST /api/v1/auth/reset-password` con un token cuyo `ExpiresAt < UtcNow`
- **THEN** responde HTTP 400 con `{ "error": "El enlace ha expirado. Solicita un nuevo enlace de recuperación." }`

#### Scenario: Token ya usado

- **WHEN** `POST /api/v1/auth/reset-password` con un token que ya tiene `UsedAt` establecido
- **THEN** responde HTTP 400 con `{ "error": "Este enlace ya ha sido utilizado. Solicita un nuevo enlace de recuperación." }`

#### Scenario: Las contraseñas no coinciden

- **WHEN** `newPassword != confirmPassword`
- **THEN** responde HTTP 400 con `{ "error": "Las contraseñas no coinciden." }` sin consumir el token

#### Scenario: Contraseña no cumple requisitos de seguridad

- **WHEN** `newPassword` no cumple las reglas de ASP.NET Identity (mínimo 8 chars, mayúscula, número)
- **THEN** responde HTTP 400 con mensaje de validación en español, sin consumir el token

### Requirement: Cambio de contraseña autenticado

El sistema SHALL exponer `POST /api/v1/auth/change-password` (Authorize — cualquier rol autenticado) aceptando `{ currentPassword: string, newPassword: string, confirmPassword: string }`. El sistema SHALL verificar la contraseña actual con `UserManager.ChangePasswordAsync` y actualizar a la nueva. Si la contraseña actual es incorrecta, SHALL devolver HTTP 400 sin revelar información adicional.

#### Scenario: Cambio exitoso

- **WHEN** usuario autenticado llama `POST /api/v1/auth/change-password` con `currentPassword` correcta, `newPassword` válida y `confirmPassword` coincidente
- **THEN** la contraseña se actualiza, responde HTTP 200 con `{ "message": "Contraseña actualizada correctamente." }`

#### Scenario: Contraseña actual incorrecta

- **WHEN** `currentPassword` no coincide con la almacenada
- **THEN** responde HTTP 400 con `{ "error": "La contraseña actual es incorrecta." }`

#### Scenario: Las contraseñas nuevas no coinciden

- **WHEN** `newPassword != confirmPassword`
- **THEN** responde HTTP 400 con `{ "error": "Las contraseñas no coinciden." }`
