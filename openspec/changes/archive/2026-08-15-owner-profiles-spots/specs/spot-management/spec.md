## ADDED Requirements

### Requirement: Entidad PlazaParking con características físicas completas
El sistema SHALL mantener la entidad `PlazaParking` con los siguientes campos: `numero_plaza` (string, identificador visible en el parking), `planta` (int), `largo_cm` (int, nullable), `ancho_cm` (int, nullable), `alto_cm` (int, nullable — altura libre, relevante para SUV y furgonetas), `tipos_vehiculo_aceptados` (flags: `MOTO|PEQUEÑO|MEDIANO|GRANDE|FURGONETA`, selección múltiple almacenada como `jsonb`), `tipo_acceso` (`INTERIOR|EXTERIOR`), `descripcion_adicional` (texto libre, nullable), `indicaciones_ubicacion` (texto libre, nullable, editable solo por ADMIN y GESTOR), `indicaciones_actualizadas_por_id` (FK auditoría del último editor de indicaciones), `flex_habilitada` (bool, default `false`, configuración independiente del estado operativo), `delegada_a_gestor` (bool, default `false`, revocable por PROPIETARIO o ADMIN).

#### Scenario: ADMIN crea una plaza con características completas
- **WHEN** un ADMIN hace `POST /api/v1/spots` con los campos de características
- **THEN** el sistema crea la plaza en estado `DISPONIBLE` y la devuelve con `201 Created`

#### Scenario: PROPIETARIO no puede editar indicaciones de ubicación
- **WHEN** un usuario con rol `PROPIETARIO` hace `PUT /api/v1/spots/{id}` incluyendo `indicaciones_ubicacion`
- **THEN** el sistema ignora el campo `indicaciones_ubicacion` en la actualización

#### Scenario: ADMIN y GESTOR pueden editar indicaciones de ubicación
- **WHEN** un ADMIN o GESTOR hace `PUT /api/v1/spots/{id}` con `indicaciones_ubicacion`
- **THEN** el campo se actualiza y `indicaciones_actualizadas_por_id` queda registrado con el ID del editor

### Requirement: Estados de plaza y transiciones
El sistema SHALL gestionar el estado operativo de cada `PlazaParking` con los valores: `DISPONIBLE | EN_VENTA | ALQUILADA | USO_PROPIO | OCUPADA_FLEX | MANTENIMIENTO`. `EN_VENTA` es mutuamente exclusivo con `DISPONIBLE`: una plaza no puede estar simultáneamente disponible para alquilar y en venta. `flex_habilitada` es configuración independiente del estado (una plaza `ALQUILADA` puede tener `flex_habilitada = true` para cuando quede libre). El ADMIN puede cambiar cualquier estado. El PROPIETARIO puede cambiar entre `DISPONIBLE`, `EN_VENTA` y `USO_PROPIO` en sus propias plazas. Los estados `ALQUILADA`, `OCUPADA_FLEX` y `MANTENIMIENTO` los gestiona el sistema o el ADMIN.

#### Scenario: Transición DISPONIBLE → EN_VENTA crea AnuncioVenta
- **WHEN** un ADMIN o PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ estado: "EN_VENTA" }`
- **THEN** la plaza pasa a estado `EN_VENTA` y el sistema crea automáticamente un `AnuncioVenta` en estado `ACTIVO` asociado a la plaza

#### Scenario: No se puede poner EN_VENTA una plaza ALQUILADA
- **WHEN** se intenta cambiar el estado de una plaza `ALQUILADA` a `EN_VENTA`
- **THEN** el sistema devuelve `422 Unprocessable Entity` con error "No se puede poner en venta una plaza con contrato de alquiler activo"

#### Scenario: PROPIETARIO no puede cambiar una plaza ALQUILADA a DISPONIBLE
- **WHEN** un PROPIETARIO intenta cambiar el estado de su plaza `ALQUILADA` a `DISPONIBLE`
- **THEN** el sistema devuelve `403 Forbidden`

#### Scenario: Transición a DISPONIBLE cancela AnuncioVenta activo
- **WHEN** una plaza en estado `EN_VENTA` se cambia a `DISPONIBLE`
- **THEN** el `AnuncioVenta` activo pasa a estado `CANCELADA` automáticamente

### Requirement: AnuncioVenta creado al poner una plaza en venta
El sistema SHALL crear y mantener un `AnuncioVenta` cuando una plaza está en estado `EN_VENTA`. Campos: `plaza_id`, `precio_venta` (decimal, nullable), `visibilidad_precio` (`PUBLICO|CONSULTAR`, default `CONSULTAR`), `descripcion_venta` (texto libre, nullable), `estado` (`ACTIVO|VENDIDA|CANCELADA`). Solo puede existir un `AnuncioVenta` en estado `ACTIVO` por plaza en un momento dado. El flujo de interés de compra y transferencia de titularidad se implementa en Change #5.

#### Scenario: ADMIN actualiza precio y visibilidad del AnuncioVenta
- **WHEN** un ADMIN hace `PUT /api/v1/spots/{id}/anuncio-venta` con `{ precio_venta, visibilidad_precio: "PUBLICO" }`
- **THEN** el `AnuncioVenta` activo se actualiza con el nuevo precio y visibilidad

#### Scenario: Plaza EN_VENTA con precio CONSULTAR no expone precio en la API pública
- **WHEN** se consulta `GET /api/v1/spots?estado=EN_VENTA` y una plaza tiene `visibilidad_precio = "CONSULTAR"`
- **THEN** el campo `precio_venta` del DTO público devuelve `null` y el campo `visibilidad_precio` devuelve `"CONSULTAR"`

### Requirement: Galería de fotos por plaza
El sistema SHALL permitir asociar N fotos a una `PlazaParking` mediante la entidad `FotoPlaza`. Campos: `plaza_id`, `url` (string), `orden` (int, para ordenar la galería), `es_principal` (bool). Solo una foto puede ser `es_principal = true` por plaza. La foto con menor `orden` se usa como foto principal en listados si no hay ninguna marcada como principal. ADMIN y PROPIETARIO (propietario de la plaza) pueden subir y eliminar fotos.

#### Scenario: Subir foto a una plaza
- **WHEN** un ADMIN hace `POST /api/v1/spots/{id}/fotos` con la URL de la foto y el orden
- **THEN** se crea el registro `FotoPlaza` y se devuelve `201 Created`

#### Scenario: La foto principal se usa en el catálogo público
- **WHEN** `GET /api/v1/spots?estado=DISPONIBLE` devuelve la lista de plazas
- **THEN** cada plaza incluye la URL de su foto principal (o `null` si no tiene fotos)

#### Scenario: Eliminar una foto
- **WHEN** un ADMIN hace `DELETE /api/v1/spots/{id}/fotos/{fotoId}`
- **THEN** el registro se elimina; si era la foto principal, ninguna foto queda marcada como principal

### Requirement: Planos del parking por planta
El sistema SHALL permitir al ADMIN subir la imagen del plano de cada planta del parking (`PlanoParking`). Campos: `parking_id`, `planta` (int), `url_imagen`, `subido_por_id`. Un parking puede tener N planos (uno por planta). Cada `PlazaParking` puede tener coordenadas opcionales del marcador en el plano (`plano_coordenada_x`, `plano_coordenada_y` como decimal nullable, expresadas en % de la imagen 0–100).

#### Scenario: ADMIN sube el plano de una planta
- **WHEN** un ADMIN hace `POST /api/v1/parkings/floor-plans` con `{ planta, url_imagen }`
- **THEN** se crea o actualiza el `PlanoParking` para esa planta y devuelve `201 Created`

#### Scenario: Detalle de plaza incluye URL del plano si existe
- **WHEN** `GET /api/v1/spots/{id}` se llama y la plaza tiene `planta = -1` y existe un `PlanoParking` para `planta = -1`
- **THEN** la respuesta incluye `plano_url` con la URL del plano y `plano_coordenada_x / _y` si están definidas

#### Scenario: Coordenadas de marcador en plano
- **WHEN** un ADMIN hace `PATCH /api/v1/spots/{id}/plano-coordenadas` con `{ x: 42.5, y: 67.3 }`
- **THEN** las coordenadas se guardan y aparecen en `GET /api/v1/spots/{id}`

### Requirement: Delegación de plaza al gestor
El sistema SHALL permitir que una `PlazaParking` tenga `delegada_a_gestor = true`, lo que autoriza al `GESTOR` del parking a gestionar esa plaza en nombre del propietario (aprobar solicitudes de alquiler, cobrar pagos). La delegación es por plaza individual y revocable en cualquier momento por el PROPIETARIO o ADMIN.

#### Scenario: PROPIETARIO delega una plaza al gestor
- **WHEN** un PROPIETARIO hace `PATCH /api/v1/spots/{id}/delegacion` con `{ delegada: true }`
- **THEN** la plaza queda con `delegada_a_gestor = true`; el GESTOR ya puede actuar sobre ella

#### Scenario: PROPIETARIO revoca la delegación
- **WHEN** un PROPIETARIO hace `PATCH /api/v1/spots/{id}/delegacion` con `{ delegada: false }`
- **THEN** `delegada_a_gestor` pasa a `false`; el GESTOR pierde acceso de gestión sobre esa plaza

#### Scenario: PROPIETARIO no puede delegar una plaza que no es suya
- **WHEN** un PROPIETARIO intenta hacer `PATCH /api/v1/spots/{spotId}/delegacion` sobre una plaza de otro propietario
- **THEN** el sistema devuelve `403 Forbidden`

### Requirement: API pública de spots para el catálogo
El sistema SHALL exponer `GET /api/v1/spots` (AllowAnonymous) que devuelve las plazas del parking actual filtradas por parámetros opcionales: `estado` (string, ej. `DISPONIBLE`), `planta` (int), `tipoVehiculo` (string, ej. `MOTO`). La respuesta incluye por plaza: `id`, `numero_plaza`, `planta`, `estado`, `largo_cm`, `ancho_cm`, `alto_cm`, `tipos_vehiculo_aceptados`, `tipo_acceso`, `foto_principal_url`, y para plazas `EN_VENTA`: `precio_venta` (null si `visibilidad_precio = CONSULTAR`) y `visibilidad_precio`. El sistema SHALL exponer `GET /api/v1/spots/{id}` (AllowAnonymous) con los datos completos de la plaza incluyendo fotos, descripción, indicaciones de ubicación y datos del plano.

#### Scenario: Catálogo filtra plazas disponibles
- **WHEN** Angular hace `GET /api/v1/spots?estado=DISPONIBLE`
- **THEN** el sistema devuelve solo las plazas con estado `DISPONIBLE` del parking resuelto por tenant

#### Scenario: Filtro combinado estado + planta + tipoVehiculo
- **WHEN** `GET /api/v1/spots?estado=DISPONIBLE&planta=-1&tipoVehiculo=GRANDE`
- **THEN** el sistema devuelve solo las plazas que cumplen los tres filtros simultáneamente

#### Scenario: Detalle de plaza con galería completa
- **WHEN** `GET /api/v1/spots/{id}` para una plaza con 3 fotos
- **THEN** la respuesta incluye el array `fotos` ordenado por `orden` ascendente

#### Scenario: Plaza no perteneciente al parking del tenant
- **WHEN** `GET /api/v1/spots/{id}` se llama con el ID de una plaza de otro parking
- **THEN** el sistema devuelve `404 Not Found`
