# Spec: user-authentication

## Purpose

Email/password authentication for PlazaHub: login, JWT access tokens, refresh token rotation with theft detection, and logout revocation.

---

## Requirements

### Requirement: User login with email and password
The system SHALL expose `POST /api/v1/auth/login` accepting `{ email, password }`. On success it SHALL return `{ accessToken, expiresIn, user: { id, fullName, email, role, parkingId } }` and set a `HttpOnly; Secure; SameSite=Strict` cookie named `refresh_token` with the refresh token value. On failure it SHALL return HTTP 401 with a generic Spanish error message (never revealing which field is wrong).

#### Scenario: Valid credentials
- **WHEN** `POST /api/v1/auth/login` is called with a valid email and password
- **THEN** the response SHALL be HTTP 200 with a signed JWT access token (15 min expiry) and a refresh token cookie (30 days).

#### Scenario: Invalid password
- **WHEN** `POST /api/v1/auth/login` is called with a valid email and wrong password
- **THEN** the response SHALL be HTTP 401 with `{ "success": false, "error": "Credenciales incorrectas." }`. The response MUST NOT indicate whether the email exists.

#### Scenario: Non-existent email
- **WHEN** `POST /api/v1/auth/login` is called with an email not registered in the system
- **THEN** the response SHALL be HTTP 401 with `{ "success": false, "error": "Credenciales incorrectas." }` — identical to wrong password.

#### Scenario: Inactive user
- **WHEN** `POST /api/v1/auth/login` is called for a user with `IsActive = false`
- **THEN** the response SHALL be HTTP 401 with `{ "success": false, "error": "Tu cuenta está desactivada. Contacta con el administrador." }`.

### Requirement: JWT access token structure
The access token SHALL be a signed JWT (HMAC-SHA256) containing claims: `sub` (user ID), `email`, `role` (one of the 5 PlazaHub roles), `parking_id` (empty string for SUPER_ADMIN), `jti` (unique token ID), `iat`, `exp`. The signing secret SHALL be read from `Jwt:Secret` configuration (minimum 256-bit key). Issuer and audience SHALL be validated on every request.

#### Scenario: Token claims are correct
- **WHEN** a JWT is decoded after successful login
- **THEN** it SHALL contain the correct `sub`, `email`, `role`, and `parking_id` for that user, and `exp` SHALL be 15 minutes from issuance.

### Requirement: Refresh token rotation
The system SHALL persist refresh tokens in a `RefreshTokens` table (columns: `id`, `user_id`, `token_hash` SHA-256, `created_at`, `expires_at`, `revoked_at`, `replaced_by_id`). `POST /api/v1/auth/refresh` SHALL read the `refresh_token` cookie, validate it, issue a new access token and rotate the refresh token (revoke old, create new). If a revoked token is presented, ALL tokens for that user SHALL be immediately revoked.

#### Scenario: Valid refresh token
- **WHEN** `POST /api/v1/auth/refresh` is called with a valid non-expired refresh token cookie
- **THEN** the response SHALL be HTTP 200 with a new access token, and the refresh token cookie SHALL be replaced with a new one.

#### Scenario: Expired refresh token
- **WHEN** `POST /api/v1/auth/refresh` is called with a refresh token past its 30-day expiry
- **THEN** the response SHALL be HTTP 401, the cookie SHALL be cleared, and the client SHALL redirect to login.

#### Scenario: Revoked token reuse (token theft detection)
- **WHEN** `POST /api/v1/auth/refresh` is called with a token that was already rotated
- **THEN** ALL active refresh tokens for that user SHALL be revoked, the response SHALL be HTTP 401, and a security warning SHALL be logged.

### Requirement: Logout revokes refresh token
`POST /api/v1/auth/logout` (requires valid access token) SHALL mark the current refresh token as revoked in the database and clear the `refresh_token` cookie.

#### Scenario: Successful logout
- **WHEN** `POST /api/v1/auth/logout` is called with a valid access token
- **THEN** the refresh token associated with that session SHALL be revoked, the cookie SHALL be cleared, and subsequent refresh attempts SHALL return HTTP 401.

### Requirement: Entidad PasswordResetToken

El sistema SHALL persistir tokens de reseteo de contraseña en una tabla `PasswordResetTokens` con columnas: `id` (UUID PK), `user_id` (FK AspNetUsers), `token_hash` (SHA-256 del token raw, igual que RefreshTokens), `expires_at` (UTC, 1 hora desde creación), `used_at` (nullable, timestamp cuando se consumió), `created_at`. Una vez usado o expirado, el token es inválido y no puede reutilizarse.

#### Scenario: Token de reseteo tiene expiración de 1 hora

- **WHEN** se crea un `PasswordResetToken`
- **THEN** `expires_at = UtcNow + 1 hora`
