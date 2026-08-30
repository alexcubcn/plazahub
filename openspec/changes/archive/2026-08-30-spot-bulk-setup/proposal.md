## Why

Al crear un parking nuevo, el ADMIN necesita dar de alta cientos de plazas. Actualmente no existe ningún mecanismo de creación masiva: las plazas solo se crean una a una vía API, lo que hace el onboarding completamente inusable para un parking real de 300+ plazas. Además, no hay forma de configurar la nomenclatura (ej: A-001, -1-001, P1-100), por lo que no existe consistencia ni validación de formato entre plazas del mismo parking.

## What Changes

- **Configuración de nomenclatura por parking**: el ADMIN define el patrón de numeración de plazas del parking (prefijo, separador, número de dígitos). Se guarda en `Parking` y se usa como referencia al generar plazas.
- **Endpoint de generación masiva**: `POST /api/v1/spots/bulk` [ADMIN] que acepta un rango numérico (`desde`, `hasta`), una planta opcional y genera todas las plazas intermedias aplicando la nomenclatura configurada. Valida colisiones con plazas ya existentes y rechaza duplicados.
- **Endpoint de previsualización**: `GET /api/v1/spots/bulk/preview` [ADMIN] que devuelve la lista de números de plaza que se generarían, sin persistir nada. Permite al ADMIN confirmar el resultado antes de crear.
- **UI en `/admin/configuracion`**: nueva sección "Plazas" con sub-sección de nomenclatura (editable) y formulario de generación bulk con previsualización inline.
- **Ampliaciones posteriores**: la generación es aditiva — solo crea plazas nuevas, nunca modifica ni borra las existentes. El ADMIN puede ejecutar el bulk varias veces para ir añadiendo rangos.

## Capabilities

### New Capabilities

- `spot-bulk-setup`: Configuración de nomenclatura de plazas y generación masiva de plazas por rango desde el portal de administración.

### Modified Capabilities

- `parking-tenancy`: Añadir campos de nomenclatura (`prefijoplaza`, `separadorPlaza`, `digitosPlaza`) a la entidad `Parking` y a `PATCH /api/v1/parkings/current`.

## Impact

- **Base de datos**: 3 campos nuevos en tabla `Parkings` (`PrefixPlaza: string?`, `SeparatorPlaza: string?`, `DigitsPlaza: int`). Migración EF Core.
- **Backend**: nuevo endpoint `POST /api/v1/spots/bulk` y `GET /api/v1/spots/bulk/preview` en `SpotsController`. `PATCH /api/v1/parkings/current` acepta los nuevos campos de nomenclatura.
- **Frontend**: nueva sección en `/admin/configuracion` con formulario de nomenclatura + generador bulk con previsualización.
- **Sin breaking changes**: los campos de nomenclatura son opcionales; los parkings existentes sin configurar siguen funcionando con el string libre actual de `NumeroPlaza`.
