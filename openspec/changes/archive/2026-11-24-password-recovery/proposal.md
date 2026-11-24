## Why

Los usuarios de todos los roles no tienen forma de recuperar ni cambiar su contraseña: si la olvidan quedan bloqueados permanentemente (descubierto durante la verificación del change `vigilante-role`). Es un gap crítico de usabilidad que debe resolverse antes del despliegue MVP.

## What Changes

- Nuevo flujo de **recuperación de contraseña** (unauthenticated): el usuario introduce su email, recibe un link con token de un solo uso, y puede establecer una nueva contraseña.
- Nuevo flujo de **cambio de contraseña** (authenticated): el usuario introduce su contraseña actual y la nueva desde su portal.
- Dos nuevas páginas Angular: `/auth/forgot-password` y `/auth/reset-password/:token`.
- Enlace "¿Olvidaste tu contraseña?" en la página de login.
- Tres nuevos endpoints en `AuthController`: `POST /forgot-password`, `POST /reset-password`, `POST /change-password`.
- Nueva entidad `PasswordResetToken` (token, userId, expiresAt, usedAt) con migración EF Core.
- Email SendGrid con el link de reseteo.

## Capabilities

### New Capabilities

- `password-management`: Recuperación de contraseña por email y cambio de contraseña autenticado.

### Modified Capabilities

- `user-authentication`: Añadir scenarios de forgot-password, reset-password y change-password al spec existente.
- `angular-auth`: Añadir páginas y rutas Angular para los nuevos flujos.

## Impact

- **Backend**: nuevo endpoint `POST /api/v1/auth/forgot-password` (AllowAnonymous), `POST /api/v1/auth/reset-password` (AllowAnonymous), `POST /api/v1/auth/change-password` (Authorize). Nueva entidad `PasswordResetToken` en `ParkingHub.Domain`. Nueva migración EF Core. Email via `IEmailService` (SendGrid).
- **Frontend**: nuevas páginas en `plazahub-web/src/app/auth/`. Enlace en `login.component.ts`. Rutas en `auth.routes.ts`.
- **Sin breaking changes**: flujos completamente nuevos, no tocan los existentes.
