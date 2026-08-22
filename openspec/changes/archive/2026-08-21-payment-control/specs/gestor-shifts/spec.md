## MODIFIED Requirements

### Requirement: Consulta del turno activo
#### Scenario: Gestor ve pagos EN_GARITA durante turno activo
- **WHEN** un GESTOR con un turno `ACTIVO` consulta `GET /api/v1/pagos?estado=EN_GARITA`
- **THEN** el sistema SHALL devolver los pagos EFECTIVO en estado `EN_GARITA` del parking, permitiendo al gestor saber qué efectivo tiene pendiente de entregar a propietarios en ese turno
