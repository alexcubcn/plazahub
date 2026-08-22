# Spec: invitation-system

## Purpose

Token-based invitation flow that lets an ADMIN invite new users by email (via SendGrid) and lets invitees create their account through a public token-validated acceptance flow.

---

## Requirements

### Requirement: InvitacionRegistro entity
The system SHALL persist invitations in an `InvitacionesRegistro` table with the following columns:
- `id: Guid` (PK)
- `email_destino: string` (max 256)
- `rol_destino: string` (one of: ADMIN, GESTOR, PROPIETARIO, INQUILINO)
- `parking_id: Guid`
- `invitado_por_id: string` (FK to AspNetUsers)
- `token: Guid` (unique index)
- `expira_en: DateTime` (UTC, 72 hours from creation)
- `usado_en: DateTime?` (null until used)
- `created_at: DateTime`

Only one active invitation (unused and non-expired) per `email_destino + parking_id` combination SHALL exist at a time. Creating a new invitation for the same email in the same parking SHALL invalidate (mark as expired) the previous one.

### Requirement: ADMIN creates invitation
`POST /api/v1/invitations` (requires `ADMIN` or `SUPER_ADMIN` role) SHALL accept `{ emailDestino, rolDestino, parkingId }`. The system SHALL validate that `rolDestino` is not `SUPER_ADMIN` (only SUPER_ADMIN can create another SUPER_ADMIN, and that path is handled via seed). On success it SHALL create the `InvitacionRegistro`, send an invitation email, and return `{ id, emailDestino, rolDestino, expiresAt }`.

Additionally, the system SHALL support **system-initiated invitations** created programmatically (without a direct ADMIN API call) when a `SolicitudAlquiler` is approved and the applicant has no existing account. In this case `invitado_por_id` SHALL be set to the approving user's ID and `rol_destino` SHALL be `INQUILINO`.

#### Scenario: Admin creates a valid invitation
- **GIVEN** an authenticated ADMIN for parking `parking-001`
- **WHEN** `POST /api/v1/invitations` is called with `{ emailDestino: "owner@email.com", rolDestino: "PROPIETARIO", parkingId: "parking-001" }`
- **THEN** the invitation SHALL be persisted, an email SHALL be sent to `owner@email.com`, and the response SHALL be HTTP 201 with the invitation details.

#### Scenario: Admin cannot create SUPER_ADMIN invitation
- **GIVEN** an authenticated ADMIN
- **WHEN** `POST /api/v1/invitations` is called with `rolDestino: "SUPER_ADMIN"`
- **THEN** the response SHALL be HTTP 400 with `{ "success": false, "error": "No se puede invitar con este rol." }`.

#### Scenario: Duplicate invitation invalidates previous
- **GIVEN** an active invitation for `owner@email.com` in parking `parking-001`
- **WHEN** a new invitation is created for the same email and parking
- **THEN** the previous invitation SHALL be marked as expired and a new one SHALL be created.

#### Scenario: Invitation created automatically during rental approval
- **WHEN** a `SolicitudAlquiler` is approved and the applicant's email has no active `ApplicationUser`
- **THEN** the system SHALL create an `InvitacionRegistro` with `rol_destino = INQUILINO`, `invitado_por_id` = the approving user's ID, and send the invitation email to the applicant

### Requirement: Invitation email content
The invitation email (sent via `IEmailService`) SHALL contain:
- Subject: "Te han invitado a PlazaHub"
- A clear call-to-action link: `{FrontendBaseUrl}/auth/invite/{token}`
- The inviter's name and the parking name
- Expiry date (72 hours from now, formatted as readable date)
- Instructions to ignore if not expected

### Requirement: Validate invitation token
`GET /api/v1/invitations/validate/{token}` SHALL be a **public endpoint** (no auth required). It SHALL return the invitation details if the token is valid and non-expired, or an appropriate error if invalid.

#### Scenario: Valid token
- **WHEN** `GET /api/v1/invitations/validate/{valid-token}` is called
- **THEN** the response SHALL be HTTP 200 with `{ emailDestino, rolDestino, parkingName, invitadoPorName, expiresAt }`.

#### Scenario: Expired token
- **WHEN** `GET /api/v1/invitations/validate/{expired-token}` is called
- **THEN** the response SHALL be HTTP 400 with `{ "success": false, "error": "La invitación ha expirado." }`.

#### Scenario: Already used token
- **WHEN** `GET /api/v1/invitations/validate/{used-token}` is called
- **THEN** the response SHALL be HTTP 400 with `{ "success": false, "error": "Esta invitación ya ha sido utilizada." }`.

### Requirement: Accept invitation and activate account
`POST /api/v1/invitations/accept` SHALL be a **public endpoint**. It accepts `{ token, fullName, password, confirmPassword }`. The system SHALL:
1. Validate the token (not expired, not used)
2. Validate the password meets requirements (min 8 chars, at least 1 uppercase, 1 digit)
3. Validate `password == confirmPassword`
4. Create the `ApplicationUser` with the token's `emailDestino`, `rolDestino`, and `parkingId`
5. Mark `InvitacionRegistro.usado_en = UTC now`
6. Return `{ accessToken, expiresIn, user }` (same as login response) + set the refresh token cookie

#### Scenario: Successful invitation acceptance
- **GIVEN** a valid unexpired invitation token
- **WHEN** `POST /api/v1/invitations/accept` is called with valid `fullName`, `password`, `confirmPassword`
- **THEN** a new user SHALL be created with `IsActive = true` and the correct role, the invitation SHALL be marked used, and the response SHALL be equivalent to a successful login.

#### Scenario: Password too weak
- **WHEN** `POST /api/v1/invitations/accept` is called with `password: "abc"`
- **THEN** the response SHALL be HTTP 400 with `{ "success": false, "error": "La contraseña no cumple los requisitos mínimos de seguridad." }`.
