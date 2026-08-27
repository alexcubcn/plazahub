# Delta Spec: parking-tenancy

## MODIFIED Requirements

### Requirement: SUPER_ADMIN creates parkings
`POST /api/v1/parkings` (requires `SUPER_ADMIN` role) SHALL accept `{ slug, dominioCustom?, plan, adminEmail }` — reemplazando `adminId` por `adminEmail`. El sistema SHALL validar que `slug` es único y lowercase alfanumérico con guiones. Al crear el parking: (1) se persiste con `AdminId = null`; (2) se crea una `InvitacionRegistro` con `rolDestino = ADMIN` y `parkingId` del parking recién creado; (3) se envía el email de invitación vía SendGrid. El campo `adminEmail` se almacena en la invitación, no en la entidad `Parking`. On success SHALL return HTTP 201 with the created parking.

#### Scenario: SUPER_ADMIN crea parking con adminEmail
- **GIVEN** un SUPER_ADMIN autenticado
- **WHEN** `POST /api/v1/parkings` se llama con `{ slug: "valencia", plan: "ESTANDAR", adminEmail: "admin@valencia.com" }`
- **THEN** la respuesta SHALL ser HTTP 201, el parking se crea con `AdminId = null`, y se envía un email de invitación a "admin@valencia.com" con rol ADMIN

#### Scenario: Admin acepta invitación y se vincula al parking
- **GIVEN** un admin que recibe una invitación de tipo ADMIN para parkingId X
- **WHEN** acepta la invitación en `POST /api/v1/invitations/accept`
- **THEN** su cuenta se crea con `ParkingId = X` y `parking.AdminId` se actualiza con su nuevo userId

## ADDED Requirements

### Requirement: Estado de invitación en respuesta de parkings
`GET /api/v1/parkings` SHALL incluir en cada parking los campos `adminEmail: string?` y `adminInvitacionPendiente: bool`. `adminInvitacionPendiente` SHALL ser `true` cuando `AdminId` es null y existe una `InvitacionRegistro` activa (no expirada, no usada) con `rolDestino = ADMIN` para ese parking.

#### Scenario: Parking con invitación pendiente
- **GIVEN** un parking recién creado con adminEmail "admin@parking.com" e `AdminId = null`
- **WHEN** `GET /api/v1/parkings` es llamado por el SUPER_ADMIN
- **THEN** ese parking SHALL tener `adminInvitacionPendiente: true` y `adminEmail: "admin@parking.com"`

#### Scenario: Parking con admin activo
- **GIVEN** un parking cuyo admin ya aceptó la invitación (AdminId != null)
- **WHEN** `GET /api/v1/parkings` es llamado
- **THEN** ese parking SHALL tener `adminInvitacionPendiente: false`
