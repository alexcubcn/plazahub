## MODIFIED Requirements

### Requirement: Activación del inquilino y creación del contrato
El `ContratoAlquiler` SHALL incluir un campo `MetodoPagoConfigurado` (string, EFECTIVO|BIZUM_PROPIETARIO|BIZUM_PARKING, default EFECTIVO) que define cómo se espera que el inquilino pague la renta mensual. Este campo determina el `Metodo` de cada `PagoAlquiler` creado para ese contrato.

#### Scenario: Contrato creado con método de pago por defecto
- **WHEN** se crea un `ContratoAlquiler` sin especificar `MetodoPagoConfigurado`
- **THEN** el sistema SHALL asignar `MetodoPagoConfigurado = EFECTIVO` por defecto

## ADDED Requirements

### Requirement: Cambio de método de pago en contrato activo
`PATCH /api/v1/contratos/{id}/metodo-pago` (`[Authorize(Roles = "PROPIETARIO,ADMIN,SUPER_ADMIN")]`) SHALL permitir actualizar `MetodoPagoConfigurado` en un contrato `ACTIVO`. PROPIETARIO solo puede modificar contratos de sus propias plazas. ADMIN puede modificar cualquier contrato del parking. El cambio aplica únicamente a los pagos creados **a partir de ese momento** — los `PagoAlquiler` ya existentes conservan el método con el que fueron creados.

#### Scenario: Propietario cambia de EFECTIVO a BIZUM_PROPIETARIO
- **WHEN** un PROPIETARIO llama a `PATCH /api/v1/contratos/{id}/metodo-pago` con `{ "metodoPagoConfigurado": "BIZUM_PROPIETARIO" }` sobre un contrato de su plaza
- **THEN** el sistema SHALL actualizar `MetodoPagoConfigurado = BIZUM_PROPIETARIO` y devolver HTTP 200

#### Scenario: Admin cambia método en nombre del propietario
- **WHEN** un ADMIN llama a `PATCH /api/v1/contratos/{id}/metodo-pago` con `{ "metodoPagoConfigurado": "BIZUM_PARKING" }`
- **THEN** el sistema SHALL actualizar el campo y devolver HTTP 200

#### Scenario: Propietario no puede cambiar contrato de otra plaza
- **WHEN** un PROPIETARIO llama a `PATCH /api/v1/contratos/{id}/metodo-pago` sobre un contrato cuya plaza pertenece a otro propietario
- **THEN** el sistema SHALL devolver HTTP 403

#### Scenario: Cambio en contrato no activo rechazado
- **WHEN** se llama a `PATCH /api/v1/contratos/{id}/metodo-pago` sobre un contrato con `Estado = FINALIZADO`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que solo se puede modificar contratos activos

#### Scenario: Pagos anteriores no se ven afectados
- **WHEN** un PROPIETARIO cambia `MetodoPagoConfigurado` de `EFECTIVO` a `BIZUM_PROPIETARIO`
- **THEN** los `PagoAlquiler` ya existentes del contrato SHALL conservar su `Metodo = EFECTIVO` original, y solo los nuevos pagos creados después del cambio usarán `BIZUM_PROPIETARIO`
