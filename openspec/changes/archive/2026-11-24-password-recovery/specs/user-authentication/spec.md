## ADDED Requirements

### Requirement: Entidad PasswordResetToken

El sistema SHALL persistir tokens de reseteo de contraseña en una tabla `PasswordResetTokens` con columnas: `id` (UUID PK), `user_id` (FK AspNetUsers), `token_hash` (SHA-256 del token raw, igual que RefreshTokens), `expires_at` (UTC, 1 hora desde creación), `used_at` (nullable, timestamp cuando se consumió), `created_at`. Una vez usado o expirado, el token es inválido y no puede reutilizarse.

#### Scenario: Token de reseteo tiene expiración de 1 hora

- **WHEN** se crea un `PasswordResetToken`
- **THEN** `expires_at = UtcNow + 1 hora`
