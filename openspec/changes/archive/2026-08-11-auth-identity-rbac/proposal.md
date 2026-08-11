## Why

Sin autenticación, ningún endpoint de la API puede identificar quién hace la llamada ni qué puede hacer. Los cinco portales (propietario, inquilino, gestor, admin, superadmin) requieren un usuario autenticado con un rol específico. Este change establece la capa de identidad completa — prerequisito bloqueante para toda la lógica de negocio posterior.

## What Changes

- **ApplicationUser** extendiendo `IdentityUser` de ASP.NET Identity: añade campos como `full_name`, `parking_id` (nullable para SUPER_ADMIN), y el rol activo.
- **JWT Bearer tokens** generados en login y validados en cada request protegido.
- **Refresh tokens** persistidos en base de datos, rotativos y revocables, con expiración configurable.
- **5 roles** registrados en ASP.NET Identity: `SUPER_ADMIN`, `ADMIN`, `GESTOR`, `PROPIETARIO`, `INQUILINO`.
- **Endpoints de autenticación**: login, refresh, logout (revocación de refresh token), validación de token de invitación y activación de cuenta.
- **Sistema de invitaciones**: `InvitacionRegistro` con token UUID y expiración. ADMIN invita a PROPIETARIO e INQUILINO. SUPER_ADMIN crea ADMIN directamente.
- **Delegación gestor**: modelo de delegación por plaza individual (`delegada_a_gestor: bool` en `PlazaParking`), revocable por el propietario. El gestor solo actúa sobre las plazas que le han delegado.
- **Guards de Angular** implementados: `authGuard` verifica token válido; `roleGuard` verifica rol requerido. Ambos estaban como stubs que retornaban `true`.
- **AuthService Angular** con login, logout, refresco automático de token y persistencia en `localStorage` (access token) + cookie HttpOnly (refresh token).
- **HTTP interceptor Angular** actualizado para adjuntar el `Bearer` token en cada request y gestionar el refresco automático ante un 401.

## Capabilities

### New Capabilities

- `user-authentication`: Login con email/contraseña, generación de JWT, refresh tokens rotativos, logout.
- `role-based-access-control`: Definición de 5 roles, guards en endpoints (`[Authorize(Roles = "...")]`), aplicación de políticas por portal.
- `invitation-system`: Entidad `InvitacionRegistro` (token UUID, expiración 72h, rol destino), endpoints de invitación y activación, notificación por email.
- `gestor-delegation`: Modelo de delegación de plaza a gestor, endpoints para delegar y revocar, filtrado de plazas por delegación en el contexto del gestor.
- `angular-auth`: `AuthService`, almacenamiento seguro de tokens, interceptor con renovación automática, implementación real de `authGuard` y `roleGuard`.

### Modified Capabilities

- `angular-shell`: Los guards `authGuard` y `roleGuard` pasan de stubs (`return true`) a implementaciones reales que verifican token y rol. Cambio de comportamiento a nivel de especificación.

## Impact

- **Base de datos**: Nuevas tablas de ASP.NET Identity (`AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, etc.) más `RefreshTokens` e `InvitacionesRegistro`.
- **API**: Pipeline de ASP.NET Core añade `UseAuthentication()` y `UseAuthorization()`. Todos los controllers de changes futuros usarán `[Authorize]`.
- **Angular**: `app.config.ts` actualizado con el interceptor real. `app.routes.ts` ya tiene los guards aplicados desde el Change 1 — ahora funcionarán de verdad.
- **Dependencias nuevas**: `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`.
- **Configuración nueva**: Sección `Jwt` en `appsettings.json` con `Secret`, `Issuer`, `Audience`, `AccessTokenExpiryMinutes`, `RefreshTokenExpiryDays`.
