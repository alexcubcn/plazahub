## ADDED Requirements

### Requirement: Perfil del propietario vinculado al usuario
El sistema SHALL mantener un `PropietarioProfile` asociado 1:1 con un `ApplicationUser` de rol `PROPIETARIO`. El perfil SHALL almacenar: `nombre_completo`, `telefono` (opcional), `iban` (opcional, para liquidaciones futuras), `notas_internas` (texto libre, visible solo para ADMIN). Un propietario puede ser titular de N plazas.

#### Scenario: ADMIN crea propietario a partir de usuario existente
- **WHEN** un ADMIN hace `POST /api/v1/owners` con `{ userId, telefono, iban }`
- **THEN** el sistema crea el `PropietarioProfile` vinculado al usuario y devuelve `201 Created` con los datos del perfil

#### Scenario: No se puede crear dos perfiles para el mismo usuario
- **WHEN** un ADMIN intenta crear un segundo `PropietarioProfile` para un usuario que ya tiene perfil
- **THEN** el sistema devuelve `409 Conflict` con error "El usuario ya tiene perfil de propietario"

#### Scenario: ADMIN lista propietarios del parking
- **WHEN** un ADMIN hace `GET /api/v1/owners`
- **THEN** el sistema devuelve la lista de propietarios del parking actual con su número de plazas

#### Scenario: PROPIETARIO consulta su propio perfil
- **WHEN** un usuario con rol `PROPIETARIO` hace `GET /api/v1/owners/me`
- **THEN** el sistema devuelve su `PropietarioProfile` incluyendo sus plazas asociadas

#### Scenario: Usuario sin perfil de propietario
- **WHEN** un usuario con rol `PROPIETARIO` accede a la plataforma pero aún no tiene `PropietarioProfile`
- **THEN** `GET /api/v1/owners/me` devuelve `404 Not Found`

### Requirement: ADMIN asigna y reasigna plazas a propietarios
El sistema SHALL permitir al ADMIN asignar una `PlazaParking` a un `PropietarioProfile` y reasignarla (cambiar de propietario). Una plaza tiene exactamente un propietario en todo momento una vez asignada. El ADMIN puede dejar una plaza sin propietario (propiedad del parking).

#### Scenario: ADMIN asigna una plaza a un propietario
- **WHEN** un ADMIN hace `PATCH /api/v1/spots/{id}/owner` con `{ ownerId }`
- **THEN** la plaza queda vinculada al propietario y aparece en `GET /api/v1/owners/{ownerId}/spots`

#### Scenario: ADMIN reasigna una plaza a otro propietario
- **WHEN** un ADMIN hace `PATCH /api/v1/spots/{id}/owner` con un `ownerId` distinto al actual
- **THEN** la plaza cambia de propietario; el propietario anterior deja de verla en su portal
