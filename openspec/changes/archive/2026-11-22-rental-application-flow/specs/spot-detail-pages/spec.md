## MODIFIED Requirements

### Requirement: Ficha pública de plaza en alquiler
#### Scenario: Ficha muestra formulario de solicitud en lugar de placeholder
- **WHEN** un visitante accede a la ficha de una plaza en estado `DISPONIBLE`
- **THEN** la sección inferior muestra un formulario funcional de solicitud de alquiler (nombre, email, teléfono, mensaje opcional), no el mensaje "Próximamente"
