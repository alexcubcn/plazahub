## Context

El Change 1 dejó `AppDbContext` heredando de `IdentityDbContext` y los guards de Angular como stubs que retornan `true`. Este change activa la capa de identidad completa: usuarios, roles, JWT, refresh tokens, invitaciones y delegación de plazas al gestor. A partir de aquí, todos los controllers del sistema llevarán `[Authorize]`.

## Goals / Non-Goals

**Goals:**
- Autenticación con email/contraseña y JWT Bearer
- Refresh tokens rotativos persistidos en base de datos
- 5 roles registrados en ASP.NET Identity con guards en endpoints
- Sistema de invitaciones por email con token UUID de 72h
- Delegación por plaza individual del propietario al gestor
- Guards de Angular operativos (`authGuard`, `roleGuard`)
- `AuthService` Angular con login, logout y refresco automático

**Non-Goals:**
- Autenticación social (Google, GitHub) — fuera del MVP
- Two-factor authentication — fuera del MVP
- Cambio de contraseña y recuperación de cuenta — se añade en el portal de usuario (Change 15+)
- Permisos granulares por recurso — los roles son suficientes para el MVP

## Decisions

### 1. ApplicationUser extiende IdentityUser, no lo reemplaza

`ApplicationUser : IdentityUser` añade `FullName`, `ParkingId` (nullable — SUPER_ADMIN no tiene parking), `IsActive` y `CreatedAt`. No se sustituye `IdentityUser` para conservar la compatibilidad con el ecosistema Identity (password hashers, claims factories, etc.).

La relación entre usuario y parking es `N:1` — un parking tiene múltiples usuarios de distintos roles. `ParkingId` en el usuario permite filtrar el tenant en cada request sin consulta adicional.

**Alternativa descartada:** tabla de perfiles separada — añade una join innecesaria en cada request autenticado.

### 2. JWT de corta duración + Refresh Token rotativo en DB

- **Access token**: 15 minutos. Stateless, firmado con clave simétrica HMAC-SHA256 configurada en `Jwt:Secret`. Claims: `sub` (userId), `email`, `role`, `parking_id`.
- **Refresh token**: UUID v4, 30 días, almacenado hasheado en tabla `RefreshTokens`. Rotativo: cada uso genera uno nuevo y revoca el anterior. Si se detecta reutilización de un token ya revocado se revocan todos los tokens del usuario (señal de robo).

**Por qué corta duración para el access token:** limita la ventana de abuso si el token se filtra. El refresh token maneja la sesión larga.

**Alternativa descartada:** tokens de larga duración sin refresh — un token robado dura días.

### 3. Roles como claims en el JWT, no consulta en cada request

El rol se incluye como claim `role` en el access token. Los `[Authorize(Roles = "ADMIN")]` de ASP.NET Core leen el claim directamente, sin tocar la base de datos. Si el rol de un usuario cambia, el cambio es efectivo al expirar el access token (máximo 15 minutos).

**Por qué no consultar roles en DB:** añade latencia y una query a cada request autenticado. 15 minutos de stale es aceptable para un cambio de rol — es un evento raro.

### 4. InvitacionRegistro con token UUID de 72 horas

Entidad con: `token` (UUID, único), `email_destino`, `rol_destino`, `parking_id`, `invitado_por_id`, `expira_en`, `usado_en` (nullable). Un ADMIN crea la invitación → el sistema envía email con enlace `/auth/invite/{token}` → el usuario rellena nombre y contraseña → la cuenta queda activa con el rol asignado.

El token se invalida al ser usado (no reutilizable) y expira a las 72h. Solo se puede tener una invitación activa por email.

### 5. Delegación por plaza: campo en PlazaParking, no tabla intermedia

`PlazaParking.DelegadaAGestor` es un `bool` simple. Cuando es `true`, el gestor activo del parking puede gestionar esa plaza. No hay relación directa plaza-gestor porque:
- Solo puede haber un gestor activo por turno en un parking
- La delegación es "al gestor del parking", no a una persona específica
- Revocable en cualquier momento por el propietario

**Alternativa descartada:** tabla `PlazaGestorDelegacion` con FK a usuario gestor — sobreingeniería para MVP con un único gestor por turno.

### 6. Angular: tokens en localStorage (access) + cookie HttpOnly (refresh)

- **Access token** en `localStorage`: el interceptor lo lee y adjunta en cada request. Se limpia en logout.
- **Refresh token** en cookie `HttpOnly; Secure; SameSite=Strict`: el servidor lo lee directamente, nunca expuesto a JavaScript. El endpoint `/api/v1/auth/refresh` lee la cookie y devuelve nuevo access token + rota la cookie.

**Por qué separar:** el access token necesita ser leído por JavaScript (interceptor). El refresh token no — guardarlo en cookie HttpOnly lo protege de XSS.

### 7. Refresco automático en el interceptor Angular

El `apiUrlInterceptor` existente se extiende para interceptar respuestas 401: reintenta automáticamente con un nuevo access token obtenido del endpoint de refresh. Si el refresh también falla (token expirado o revocado), redirige a `/auth/login`. Patrón estándar con `BehaviorSubject` para serializar múltiples requests simultáneos que lleguen con 401.

## Risks / Trade-offs

- **JWT secret en configuración** → En producción, `Jwt:Secret` debe ser una cadena aleatoria de 256+ bits inyectada por variable de entorno, nunca commiteada. El README y las instrucciones de Coolify deben advertirlo.
- **localStorage vulnerable a XSS** → El access token de 15 min en localStorage es riesgo conocido. Mitigación: duración corta + headers `X-Content-Type-Options` y `Content-Security-Policy` ya aplicados en Change 1. Para MVP es el trade-off estándar.
- **Cambio de rol con delay de hasta 15 min** → Aceptable para este dominio. Si se necesita revocación inmediata en el futuro, se añade una blocklist de JTI en Redis.
- **Un único gestor por parking** → La delegación actual asume un gestor por turno. Si en el futuro hay múltiples gestores simultáneos, `DelegadaAGestor: bool` necesitará evolucionar a una tabla intermedia.

## Migration Plan

1. Añadir paquetes `Microsoft.AspNetCore.Authentication.JwtBearer` e `Identity`.
2. Registrar `ApplicationUser`, crear migración con tablas Identity + `RefreshTokens` + `InvitacionesRegistro`.
3. Configurar pipeline: `UseAuthentication()` antes de `UseAuthorization()` en `Program.cs`.
4. Seed inicial: crear usuario SUPER_ADMIN con credenciales configuradas por variable de entorno (`SuperAdmin:Email` / `SuperAdmin:Password`).
5. Despliegue: sin datos previos que migrar — el sistema arranca vacío excepto el SUPER_ADMIN seed.

## Open Questions

- ¿El refresco del token Angular debe ser silencioso (sin que el usuario lo note) o mostrar un indicador? → Silencioso para UX fluida.
- ¿Límite de sesiones concurrentes por usuario? → Sin límite en MVP. Un mismo usuario puede tener sesión en móvil y escritorio.
