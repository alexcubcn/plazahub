## MODIFIED Requirements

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
