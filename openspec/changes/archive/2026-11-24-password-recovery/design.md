## Context

PlazaHub ya tiene ASP.NET Identity + JWT + refresh tokens. Los usuarios se crean únicamente por invitación (no hay registro público). No existe actualmente ningún mecanismo para que un usuario recupere o cambie su contraseña.

El email provider es SendGrid (SDK oficial .NET). La entidad `InvitacionRegistro` sirve como referencia de patrón para tokens de un solo uso.

## Goals / Non-Goals

**Goals:**
- Recuperación de contraseña por email (token de un solo uso, 1 hora de expiración)
- Cambio de contraseña para usuario autenticado (requiere contraseña actual)
- UI Angular mínima y funcional para ambos flujos
- Email de reset con link al portal Angular

**Non-Goals:**
- Autenticación con proveedores externos (Google, etc.)
- Reset forzado por Admin (queda para un change de administración de usuarios)
- 2FA / MFA
- Bloqueo por intentos fallidos de reset (se deja para hardening post-MVP)

## Decisions

**Entidad `PasswordResetToken`** — tabla propia con `Id`, `UserId`, `TokenHash` (SHA-256 del token raw, igual que RefreshToken), `ExpiresAt` (UTC + 1 hora), `UsedAt` (nullable). Se invalida al usarse o al expirar. No se reutiliza entre reseteos: cada `POST /forgot-password` crea un nuevo token e invalida los anteriores del mismo usuario.

**Token raw** — UUID v4 generado con `tokenService.GenerateRefreshToken()` (ya existente). Se envía en el link como query param: `/auth/reset-password?token=<raw>`. El backend almacena solo el hash.

**Link del email** — `{Frontend:BaseUrl}/auth/reset-password?token={raw}`. El placeholder `Frontend:BaseUrl` ya existe en `appsettings.json`.

**Flujo forgot-password**:
1. `POST /api/v1/auth/forgot-password` con `{ email }` — siempre devuelve 200 (no revela si el email existe)
2. Si el usuario existe y está activo: invalida tokens anteriores, crea `PasswordResetToken`, envía email SendGrid
3. Angular muestra "Si el email existe recibirás un mensaje en breve"

**Flujo reset-password**:
1. Angular recibe el token del query param, muestra formulario (nueva contraseña + confirmación)
2. `POST /api/v1/auth/reset-password` con `{ token, newPassword, confirmPassword }`
3. Backend: busca `PasswordResetToken` por hash, verifica no expirado ni usado, usa `userManager.ResetPasswordAsync` con token generado por Identity, marca `UsedAt`
4. Responde 200 → Angular muestra "Contraseña actualizada, ya puedes iniciar sesión"

**Flujo change-password** (autenticado):
1. Formulario en cada portal (enlazado desde el menú de usuario / perfil)
2. `POST /api/v1/auth/change-password` con `{ currentPassword, newPassword, confirmPassword }` + Bearer token
3. Backend usa `userManager.ChangePasswordAsync`
4. Responde 200 → Angular muestra confirmación

**Ubicación UI del change-password** — componente compartido en `/auth/change-password`, accesible desde todos los portales (sidenav o menú de usuario). No se crean variantes por rol.

**Validación de contraseña** — reutiliza las reglas de ASP.NET Identity ya configuradas (mínimo 8 chars, mayúscula, número). Los errores se traducen al español en el frontend.

## Risks / Trade-offs

- **Enumeración de emails**: el endpoint `forgot-password` siempre devuelve 200 para no revelar si un email existe. Trade-off: el usuario no sabe si se lo envió o no; el mensaje "si el email existe..." es el estándar de la industria.
- **Tokens de un solo uso**: si el usuario hace click dos veces en el link, el segundo intento falla con "token inválido". Se considera comportamiento correcto.
- **Sin rate limiting en MVP**: se puede hacer `forgot-password` muchas veces para el mismo email. Post-MVP se añadirá limitación por IP o por email.
