## 1. ApplicationUser y configuración de Identity

- [x] 1.1 Crear `ApplicationUser : IdentityUser` en `PlazaHub.Infrastructure.Auth` con propiedades `FullName`, `ParkingId` (Guid?), `IsActive`, `CreatedAt`
- [x] 1.2 Añadir paquetes NuGet: `Microsoft.AspNetCore.Identity.EntityFrameworkCore` y `Microsoft.AspNetCore.Authentication.JwtBearer` al proyecto `Infrastructure`
- [x] 1.3 Actualizar `AppDbContext` para heredar de `IdentityDbContext<ApplicationUser>` en lugar de `IdentityDbContext<IdentityUser>`
- [x] 1.4 Registrar Identity en `ServiceCollectionExtensions.AddInfrastructure()`: `AddIdentity<ApplicationUser, IdentityRole>` con opciones de contraseña (min 8 chars, uppercase, digit)
- [x] 1.5 Añadir sección `Jwt` a `appsettings.json`: `Secret`, `Issuer`, `Audience`, `AccessTokenExpiryMinutes` (15), `RefreshTokenExpiryDays` (30)
- [x] 1.6 Añadir sección `Jwt` a `appsettings.Development.json` con valores de desarrollo y `SuperAdmin:Email` / `SuperAdmin:Password`
- [x] 1.7 Registrar autenticación JWT Bearer en `ServiceCollectionExtensions`: `AddAuthentication(JwtBearer)` con validación de `Issuer`, `Audience`, `Lifetime`, y `IssuerSigningKey`
- [x] 1.8 Añadir `UseAuthentication()` antes de `UseAuthorization()` en `Program.cs`

## 2. RefreshToken — entidad y repositorio

- [x] 2.1 Crear entidad `RefreshToken` en `PlazaHub.Domain.Auth`: `Id`, `UserId`, `TokenHash` (SHA-256), `CreatedAt`, `ExpiresAt`, `RevokedAt` (nullable), `ReplacedById` (nullable, FK self)
- [x] 2.2 Añadir `DbSet<RefreshToken> RefreshTokens` al `AppDbContext` con configuración EF (índice único sobre `TokenHash`, FK a `ApplicationUser`)
- [x] 2.3 Crear interfaz `ITokenService` en `PlazaHub.Application.Contracts`: métodos `GenerateAccessToken`, `GenerateRefreshToken()`, `HashToken(string)`, `GetPrincipalFromToken(string)`
- [x] 2.4 Implementar `TokenService` en `PlazaHub.Infrastructure.Auth` con la lógica JWT (HMAC-SHA256) y SHA-256 hash para el refresh token
- [x] 2.5 Registrar `ITokenService` → `TokenService` en `ServiceCollectionExtensions`

## 3. Seed de roles y SUPER_ADMIN

- [x] 3.1 Crear `DatabaseSeeder` en `PlazaHub.Infrastructure.Persistence` que siembre los 5 roles (`SUPER_ADMIN`, `ADMIN`, `GESTOR`, `PROPIETARIO`, `INQUILINO`) de forma idempotente usando `RoleManager`
- [x] 3.2 Añadir en `DatabaseSeeder` la creación del usuario SUPER_ADMIN leyendo `SuperAdmin:Email` y `SuperAdmin:Password` de configuración. Si no están configurados, lanzar `InvalidOperationException` con mensaje claro
- [x] 3.3 Llamar a `DatabaseSeeder.SeedAsync()` en `Program.cs` tras las migraciones automáticas de Development (y también en producción antes de levantar el servidor)

## 4. Endpoints de autenticación

- [x] 4.1 Crear `AuthController` en `PlazaHub.Api.Controllers` con `[ApiController]`, `[ApiVersion("1.0")]`, `[Route("api/v{version:apiVersion}/auth")]`
- [x] 4.2 Implementar `POST /auth/login`: validar email/password con `SignInManager`, devolver 401 genérico en fallos, generar JWT + refresh token, establecer cookie `refresh_token` (HttpOnly, Secure, SameSite=Strict, 30 días)
- [x] 4.3 Implementar `POST /auth/refresh`: leer cookie `refresh_token`, buscar por hash en DB, validar no expirado/revocado, rotar token (revocar viejo, crear nuevo), devolver nuevo access token. Ante token ya revocado, revocar todos los del usuario
- [x] 4.4 Implementar `POST /auth/logout` (requiere `[Authorize]`): revocar el refresh token activo del usuario identificado por `sub` del JWT, limpiar cookie
- [x] 4.5 Registrar middleware de respuesta 401/403 personalizado en `Program.cs` para devolver `ApiResponse<T>` con mensajes en español en lugar de la respuesta vacía por defecto de ASP.NET

## 5. Sistema de invitaciones — backend

- [x] 5.1 Crear entidad `InvitacionRegistro` en `PlazaHub.Domain.Invitations`: `Id`, `EmailDestino`, `RolDestino`, `ParkingId`, `InvitadoPorId`, `Token` (Guid único), `ExpiraEn`, `UsadoEn` (nullable)
- [x] 5.2 Añadir `DbSet<InvitacionRegistro>` al `AppDbContext` con índice único sobre `Token`
- [x] 5.3 Crear migración EF que incluya tablas Identity + `RefreshTokens` + `InvitacionesRegistro` (migración `AddAuthIdentity`)
- [x] 5.4 Implementar `GET /api/v1/invitations/validate/{token}` (público, sin `[Authorize]`): devolver detalles de invitación si válida, o 400 con mensaje en español si expirada/usada/inexistente
- [x] 5.5 Implementar `POST /api/v1/invitations` (requiere rol `ADMIN` o `SUPER_ADMIN`): crear `InvitacionRegistro`, invalidar invitación activa previa para el mismo email+parking, enviar email via `IEmailService`
- [x] 5.6 Implementar `POST /api/v1/invitations/accept` (público): validar token, validar password, crear `ApplicationUser` con role correcto via `UserManager`, marcar `UsadoEn`, devolver login response con JWT + cookie
- [x] 5.7 Crear template de email de invitación en `InvitationEmailBuilder`: asunto, CTA link, nombre del invitador, fecha expiración

## 6. Delegación del gestor — backend

- [x] 6.1 Crear entidad `PlazaParking` en `PlazaHub.Domain.Spots` con campos mínimos para este change: `Id` (Guid), `ParkingId` (Guid), `PropietarioId` (string, FK ApplicationUser), `DelegadaAGestor` (bool, default false)
- [x] 6.2 Añadir `DbSet<PlazaParking>` al `AppDbContext` con tabla `PlazasParking`
- [x] 6.3 Crear `SpotsController` con `POST /api/v1/spots/{spotId}/delegate` (requiere `PROPIETARIO` o `ADMIN`): verificar ownership o rol ADMIN, establecer `DelegadaAGestor = true`
- [x] 6.4 Implementar `DELETE /api/v1/spots/{spotId}/delegate` (requiere `PROPIETARIO` o `ADMIN`): verificar ownership o rol ADMIN, establecer `DelegadaAGestor = false`
- [x] 6.5 Añadir filtro de spots delegados en `SpotsController`: cuando el caller tiene rol `GESTOR`, cualquier endpoint que liste spots debe filtrar por `DelegadaAGestor = true`

## 7. Angular — AuthService

- [x] 7.1 Crear `AuthService` en `plazahub-web/src/app/core/services/auth.service.ts` con `currentUser$: BehaviorSubject<AuthUser | null>`
- [x] 7.2 Implementar `login(email, password): Observable<void>` en `AuthService`: POST a `/api/v1/auth/login`, guardar access token en `localStorage` bajo clave `plazahub_access_token`, emitir user decodificado
- [x] 7.3 Implementar `logout(): Observable<void>` en `AuthService`: POST a `/api/v1/auth/logout`, limpiar `localStorage`, emitir `null`, navegar a `/auth/login`
- [x] 7.4 Implementar `refreshToken(): Observable<string>` en `AuthService`: POST a `/api/v1/auth/refresh`, actualizar token en `localStorage`, retornar nuevo access token
- [x] 7.5 Implementar `isAuthenticated(): boolean` y `hasRole(role: AppRole): boolean` en `AuthService` con verificación de expiración del JWT
- [x] 7.6 En el constructor de `AuthService`, leer el token de `localStorage` e inicializar `currentUser$` (o emitir `null` si expirado/inválido)
- [x] 7.7 Crear interfaces `AuthUser` y tipo `AppRole` en `plazahub-web/src/app/core/models/auth.models.ts`

## 8. Angular — Interceptor con refresco automático

- [x] 8.1 Crear `authInterceptor` en `plazahub-web/src/app/core/interceptors/auth.interceptor.ts` que reemplace `apiUrlInterceptor`
- [x] 8.2 En `authInterceptor`: añadir lógica de prepend de base URL (`environment.apiUrl`) — preservando comportamiento de Change 1
- [x] 8.3 En `authInterceptor`: añadir header `Authorization: Bearer {token}` a peticiones `/api/`
- [x] 8.4 En `authInterceptor`: interceptar respuestas 401, llamar `AuthService.refreshToken()` y reintentar la petición original. Si el refresh también falla → `AuthService.logout()`
- [x] 8.5 En `authInterceptor`: implementar mutex con `BehaviorSubject<boolean>` para serializar múltiples 401 concurrentes (solo un refresh en vuelo a la vez)
- [x] 8.6 Actualizar `app.config.ts`: reemplazar `apiUrlInterceptor` por `authInterceptor` en `withInterceptors([...])`

## 9. Angular — Guards operativos

- [x] 9.1 Implementar `authGuard` en `plazahub-web/src/app/core/guards/auth.guard.ts`: verificar `AuthService.isAuthenticated()`, redirigir a `/auth/login` si false
- [x] 9.2 Implementar `roleGuard` en `plazahub-web/src/app/core/guards/role.guard.ts`: leer `data.roles` de la ruta, verificar `AuthService.hasRole()`, redirigir a `/auth/login` si no cumple
- [x] 9.3 Actualizar `app.routes.ts`: añadir `data: { roles: [...] }` a todas las rutas de portales con sus roles correspondientes
- [x] 9.4 Actualizar `featureGuard` para aceptar `data.feature` de la ruta y continuar retornando `true` (preparado para Change 12)

## 10. Angular — Páginas de login e invitación

- [x] 10.1 Crear `LoginPageComponent` en `plazahub-web/src/app/auth/login/login-page.component.ts`: formulario reactivo con email y password, botón con estado de carga, display de error
- [x] 10.2 Añadir lógica de redirect en `LoginPageComponent`: si ya autenticado al entrar, redirigir al portal del rol; tras login exitoso, redirigir según rol
- [x] 10.3 Registrar ruta `/auth/login` en `auth.routes.ts` apuntando a `LoginPageComponent`
- [x] 10.4 Crear `AcceptInvitePageComponent` en `plazahub-web/src/app/auth/accept-invite/accept-invite-page.component.ts`: al cargar llama a `GET /api/v1/invitations/validate/:token`, muestra pantalla de error si inválido o expirado
- [x] 10.5 Añadir formulario en `AcceptInvitePageComponent`: email read-only, `fullName`, `password`, `confirmPassword`. Al enviar llama a `POST /api/v1/invitations/accept` y redirige al portal del rol
- [x] 10.6 Registrar ruta `/auth/invite/:token` en `auth.routes.ts` apuntando a `AcceptInvitePageComponent`
