## ADDED Requirements

### Requirement: Endpoint para contrato activo del inquilino autenticado
El sistema SHALL exponer `GET /api/v1/inquilino/mi-contrato` que devuelve el contrato activo del inquilino autenticado sin necesidad de conocer el ID del contrato. Si no existe contrato activo, devuelve 404.

#### Scenario: Inquilino obtiene su contrato activo
- **WHEN** el inquilino hace `GET /api/v1/inquilino/mi-contrato`
- **THEN** el sistema devuelve el contrato activo con: id, plazaNumero, planta, propietarioNombre, fechaInicio, fechaFin (nullable), importeMensual, metodoPago, estado

#### Scenario: Sin contrato activo
- **WHEN** el inquilino hace `GET /api/v1/inquilino/mi-contrato` y no tiene contrato activo
- **THEN** el sistema devuelve HTTP 404
