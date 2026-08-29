# Proposal: parking-fisica

## Qué y por qué

Permitir al ADMIN configurar las características físicas de acceso al parking (altura máxima y ancho máximo de entrada) directamente desde su panel. Esta información es relevante para posibles clientes del catálogo público: si la altura máxima del parking es menor que la de su vehículo, puede descartarlo antes de contactar.

La motivación es que estas medidas pueden variar por obras o modificaciones en la estructura del parking, por lo que deben ser configurables y no estar hardcodeadas.

## Alcance

- Campo `AlturaMaximaMetros` (decimal?, precisión 4,2) en la entidad `Parking`
- Campo `AnchoMaximoMetros` (decimal?, precisión 4,2) en la entidad `Parking`
- Migración EF Core
- Endpoint `PATCH /api/v1/parkings/current` [ADMIN] para actualizar ambos campos
- `GET /api/v1/parkings/current` devuelve los nuevos campos
- Panel admin `/admin/configuracion`: sección "Características físicas" con vista y formulario de edición inline
- Catálogo público: banner de restricciones en listados y ficha de alquiler y compra
