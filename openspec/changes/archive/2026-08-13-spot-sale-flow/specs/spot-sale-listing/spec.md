## MODIFIED Requirements

### Requirement: Consultar anuncio de venta de una plaza

El sistema SHALL permitir consultar el `AnuncioVenta` activo de una plaza mediante `GET /api/v1/spots/{id}/anuncio-venta`. Si la plaza no tiene anuncio activo, responde HTTP 404. ADMIN, GESTOR y el PROPIETARIO de la plaza pueden consultar todos los campos. El catálogo público (Change 6) consumirá este endpoint con las restricciones de `visibilidad_precio`. El estado `VENDIDA` solo puede ser asignado por el flujo de transferencia de titularidad (`POST /api/v1/spots/{id}/transferencia`); ningún otro endpoint puede producir ese estado.

#### Scenario: Consultar anuncio activo

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta` y existe un `AnuncioVenta` con estado `ACTIVO`
- **THEN** el sistema devuelve el anuncio completo; HTTP 200

#### Scenario: Consultar anuncio cuando no hay anuncio activo

- **WHEN** se hace `GET /api/v1/spots/{id}/anuncio-venta` y la plaza no tiene anuncio activo
- **THEN** el sistema responde HTTP 404

#### Scenario: Anuncio en estado VENDIDA tras transferencia

- **WHEN** ADMIN hace `GET /api/v1/spots/{id}/anuncio-venta/historial` después de completar una transferencia de titularidad
- **THEN** el anuncio que estaba `ACTIVO` aparece en el historial con estado `VENDIDA` y la plaza figura en estado `DISPONIBLE` bajo el nuevo propietario
