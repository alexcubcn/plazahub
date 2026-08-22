# Capability: Parking Spots

## Purpose

Gestión del ciclo de vida de las plazas de parking (`PlazaParking`): creación, estados, características, fotos, planos de planta y delegación al gestor. La plaza es la unidad central del dominio de propietarios y está siempre ligada a un `PropietarioProfile` y a un parking (tenant).

## Requirements

### Requirement: ADMIN puede crear y gestionar plazas de parking

El sistema SHALL permitir al ADMIN crear plazas (`POST /api/v1/spots`) asignadas a un `PropietarioProfile` del mismo parking. Campos de `PlazaParking`: `numero_plaza` (string, identificador visible, único por parking), `propietario_id` (requerido), `estado` inicial `DISPONIBLE`, `flex_habilitada` (bool, default `false`), `delegada_a_gestor` (bool, default `false`). El sistema SHALL permitir al ADMIN listar todas las plazas del parking (`GET /api/v1/spots`) con filtros opcionales por estado, propietario y `flex_habilitada`. El ADMIN puede eliminar una plaza solo si está en estado `DISPONIBLE` o `MANTENIMIENTO` y sin contratos activos.

#### Scenario: Crear plaza con número duplicado

- **WHEN** ADMIN hace `POST /api/v1/spots` con un `numero_plaza` ya existente en el parking
- **THEN** el sistema responde HTTP 422 con mensaje en español

#### Scenario: Crear plaza asignada a propietario de otro parking

- **WHEN** ADMIN hace `POST /api/v1/spots` con un `propietario_id` que pertenece a otro parking
- **THEN** el sistema responde HTTP 422 con mensaje en español

#### Scenario: Eliminar plaza con estado ALQUILADA

- **WHEN** ADMIN hace `DELETE /api/v1/spots/{id}` y la plaza tiene estado `ALQUILADA`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la plaza tiene un contrato activo

### Requirement: Estados de plaza con transiciones controladas

El sistema SHALL mantener el estado de cada `PlazaParking` dentro de los valores permitidos (`DISPONIBLE | EN_VENTA | ALQUILADA | USO_PROPIO | OCUPADA_FLEX | MANTENIMIENTO`) y rechazar transiciones no válidas. Las transiciones permitidas son:

- `DISPONIBLE` → `EN_VENTA` (PROPIETARIO o ADMIN)
- `EN_VENTA` → `DISPONIBLE` (PROPIETARIO o ADMIN, equivale a cancelar el anuncio)
- `DISPONIBLE | EN_VENTA` → `MANTENIMIENTO` (ADMIN)
- `MANTENIMIENTO` → `DISPONIBLE` (ADMIN)
- `DISPONIBLE` → `USO_PROPIO` (PROPIETARIO o ADMIN)
- `USO_PROPIO` → `DISPONIBLE` (PROPIETARIO o ADMIN)
- `DISPONIBLE` → `ALQUILADA` **solo el sistema**, al crear un `ContratoAlquiler` activo (Change 8)
- `ALQUILADA` → `DISPONIBLE` **solo el sistema**, al finalizar o cancelar el `ContratoAlquiler` activo (Change 8)
- Transiciones `OCUPADA_FLEX` las gestiona el sistema internamente (Change 12).

El endpoint de cambio de estado manual SHALL ser `PATCH /api/v1/spots/{id}/estado` con body `{ "estado": "<nuevo_estado>" }`. Las transiciones `DISPONIBLE → ALQUILADA` y `ALQUILADA → DISPONIBLE` NO están disponibles en ese endpoint y deben rechazarse con HTTP 422.

#### Scenario: Transición válida DISPONIBLE → EN_VENTA

- **WHEN** PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "EN_VENTA" }` y la plaza está en `DISPONIBLE`
- **THEN** el sistema actualiza el estado a `EN_VENTA` y responde HTTP 200

#### Scenario: Transición inválida EN_VENTA → USO_PROPIO

- **WHEN** se intenta cambiar el estado de `EN_VENTA` a `USO_PROPIO`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que la transición no está permitida

#### Scenario: No se puede poner EN_VENTA una plaza ALQUILADA

- **WHEN** se intenta cambiar el estado de una plaza `ALQUILADA` a `EN_VENTA`
- **THEN** el sistema responde HTTP 422 con mensaje en español "No se puede poner en venta una plaza con contrato de alquiler activo"

#### Scenario: Transición DISPONIBLE → EN_VENTA crea AnuncioVenta automáticamente

- **WHEN** ADMIN o PROPIETARIO hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "EN_VENTA" }`
- **THEN** el sistema actualiza el estado a `EN_VENTA` y crea un `AnuncioVenta` en estado `ACTIVO` asociado a la plaza; HTTP 200

#### Scenario: Transición EN_VENTA → DISPONIBLE cancela AnuncioVenta activo

- **WHEN** una plaza en estado `EN_VENTA` se cambia a `DISPONIBLE`
- **THEN** el `AnuncioVenta` activo pasa a estado `CANCELADA` automáticamente; el endpoint devuelve HTTP 200

#### Scenario: GESTOR intenta cambiar estado de plaza no delegada

- **WHEN** GESTOR hace `PATCH /api/v1/spots/{id}/estado` sobre una plaza con `delegada_a_gestor = false`
- **THEN** el sistema responde HTTP 403

#### Scenario: Intento manual de cambiar plaza a ALQUILADA

- **WHEN** cualquier usuario hace `PATCH /api/v1/spots/{id}/estado` con `{ "estado": "ALQUILADA" }`
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando que ese estado solo lo gestiona el sistema al crear un contrato de alquiler

### Requirement: Delegación al gestor por plaza

El sistema SHALL permitir al PROPIETARIO o ADMIN activar (`PATCH /api/v1/spots/{id}/delegacion` con `{ "delegada_a_gestor": true }`) o revocar (`{ "delegada_a_gestor": false }`) la delegación de gestión de una plaza al GESTOR. Con delegación activa, el GESTOR SHALL poder: editar características (incluidas indicaciones), cambiar estado de la plaza, ver el precio del contrato vigente. Sin delegación activa, el GESTOR puede ver la plaza pero no modificarla.

#### Scenario: Activar delegación

- **WHEN** PROPIETARIO hace `PATCH /api/v1/spots/{id}/delegacion` con `{ "delegada_a_gestor": true }`
- **THEN** el sistema actualiza `delegada_a_gestor = true` y responde HTTP 200

#### Scenario: GESTOR edita indicaciones de plaza delegada

- **WHEN** GESTOR hace `PUT /api/v1/spots/{id}/caracteristicas` sobre una plaza con `delegada_a_gestor = true`
- **THEN** el sistema actualiza las características incluyendo `indicaciones_ubicacion` y registra `indicaciones_actualizadas_por_id`; HTTP 200

#### Scenario: GESTOR edita indicaciones de plaza no delegada

- **WHEN** GESTOR hace `PUT /api/v1/spots/{id}/caracteristicas` sobre una plaza con `delegada_a_gestor = false`
- **THEN** el sistema responde HTTP 403

### Requirement: Características de plaza

El sistema SHALL permitir gestionar las características de cada `PlazaParking` mediante `PUT /api/v1/spots/{id}/caracteristicas`. Las características son: `largo_cm` (int?), `ancho_cm` (int?), `alto_cm` (int?, altura libre para SUV/furgonetas), `tipos_vehiculo_aceptados` (flags: `MOTO | PEQUEÑO | MEDIANO | GRANDE | FURGONETA`, selección múltiple almacenada como string delimitado por `|`), `tipo_acceso` (`INTERIOR | EXTERIOR`?), `planta` (int?), `descripcion_adicional` (string?), `indicaciones_ubicacion` (string?, editable solo por ADMIN/GESTOR), `indicaciones_actualizadas_por_id` (string?, auditado automáticamente), `plano_coordenada_x` (decimal?), `plano_coordenada_y` (decimal?). El campo `indicaciones_ubicacion` se ignora silenciosamente si el caller es `PROPIETARIO`.

#### Scenario: Propietario actualiza características de su plaza (sin indicaciones)

- **WHEN** PROPIETARIO hace `PUT /api/v1/spots/{id}/caracteristicas` incluyendo `indicaciones_ubicacion`
- **THEN** el sistema actualiza todos los campos excepto `indicaciones_ubicacion` (ignorado), y no modifica `indicaciones_actualizadas_por_id`; responde HTTP 200

#### Scenario: ADMIN actualiza indicaciones de ubicación

- **WHEN** ADMIN hace `PUT /api/v1/spots/{id}/caracteristicas` con `indicaciones_ubicacion` rellenado
- **THEN** el sistema actualiza `indicaciones_ubicacion` y registra `indicaciones_actualizadas_por_id` con el ID del ADMIN; HTTP 200

#### Scenario: Propietario intenta editar plaza de otro propietario

- **WHEN** PROPIETARIO hace `PUT /api/v1/spots/{id}/caracteristicas` sobre una plaza que no le pertenece
- **THEN** el sistema responde HTTP 403

### Requirement: Galería de fotos de plaza

El sistema SHALL permitir añadir fotos a una `PlazaParking` (`POST /api/v1/spots/{id}/fotos`) y eliminarlas (`DELETE /api/v1/spots/{id}/fotos/{fotoId}`). Cada foto tiene: `url` (string, requerido, formato URL válido), `descripcion` (string?), `orden` (int, asignado automáticamente al final si no se especifica). El sistema SHALL permitir reordenar todas las fotos de una plaza en un solo request (`PUT /api/v1/spots/{id}/fotos/orden`) enviando el array `[{ "id": "<uuid>", "orden": <int> }]`. Máximo 10 fotos por plaza. Solo ADMIN y PROPIETARIO (de esa plaza) pueden gestionar fotos.

#### Scenario: Añadir foto

- **WHEN** PROPIETARIO hace `POST /api/v1/spots/{id}/fotos` con URL válida
- **THEN** el sistema crea `FotoPlaza` con `orden` = último + 1 y responde HTTP 201

#### Scenario: Superar límite de fotos

- **WHEN** PROPIETARIO hace `POST /api/v1/spots/{id}/fotos` y ya existen 10 fotos
- **THEN** el sistema responde HTTP 422 con mensaje en español indicando el límite

#### Scenario: Reordenar fotos

- **WHEN** ADMIN hace `PUT /api/v1/spots/{id}/fotos/orden` con array completo de `{id, orden}`
- **THEN** el sistema actualiza el `orden` de cada `FotoPlaza` y responde HTTP 200

### Requirement: Planos de planta del parking

El sistema SHALL permitir al ADMIN subir planos de planta del parking (`POST /api/v1/parkings/{parkingId}/planos`) con campos: `planta` (int, requerido), `url_imagen` (string, requerido, formato URL válido). Solo puede existir un plano activo por planta y parking (el nuevo reemplaza al anterior). El sistema SHALL permitir consultar los planos de un parking (`GET /api/v1/parkings/{parkingId}/planos`) y eliminar uno (`DELETE /api/v1/parkings/{parkingId}/planos/{planoId}`).

#### Scenario: Subir plano para planta existente

- **WHEN** ADMIN hace `POST /api/v1/parkings/{parkingId}/planos` con una `planta` que ya tiene plano
- **THEN** el sistema desactiva el plano anterior (o lo elimina) y crea el nuevo; responde HTTP 201

#### Scenario: Consultar planos disponibles

- **WHEN** cualquier usuario autenticado del parking hace `GET /api/v1/parkings/{parkingId}/planos`
- **THEN** el sistema devuelve la lista de planos ordenada por `planta`; HTTP 200

#### Scenario: GESTOR intenta subir un plano

- **WHEN** GESTOR hace `POST /api/v1/parkings/{parkingId}/planos`
- **THEN** el sistema responde HTTP 403

### Requirement: API pública de spots para el catálogo

El sistema SHALL exponer `GET /api/v1/spots/catalogo` (AllowAnonymous) que devuelve las plazas del parking actual filtradas por parámetros opcionales: `estado` (string), `planta` (int), `tipoVehiculo` (string). La respuesta incluye por plaza: `id`, `numero`, `planta`, `estado`, `largo_cm`, `ancho_cm`, `alto_cm`, `tipos_vehiculo` (array), `tipo_acceso`, `foto_url` (foto principal), `fotos` (array completo), y para plazas `EN_VENTA`: `precio_venta` (null si `visibilidad_precio = CONSULTAR`), `visibilidad_precio`, `anuncio_id`. El sistema SHALL exponer `GET /api/v1/spots/{id}` (AllowAnonymous) con los datos completos de la plaza.

#### Scenario: Catálogo filtra plazas disponibles

- **WHEN** Angular hace `GET /api/v1/spots/catalogo?estado=DISPONIBLE`
- **THEN** el sistema devuelve solo las plazas con estado `DISPONIBLE` del parking resuelto por tenant

#### Scenario: Filtro combinado estado + planta + tipoVehiculo

- **WHEN** `GET /api/v1/spots/catalogo?estado=DISPONIBLE&planta=-1&tipoVehiculo=GRANDE`
- **THEN** el sistema devuelve solo las plazas que cumplen los tres filtros simultáneamente

#### Scenario: Plaza EN_VENTA con precio CONSULTAR no expone precio

- **WHEN** `GET /api/v1/spots/catalogo?estado=EN_VENTA` y una plaza tiene `visibilidad_precio = "CONSULTAR"`
- **THEN** el campo `precio_venta` devuelve `null` y `visibilidad_precio` devuelve `"CONSULTAR"`

#### Scenario: Detalle de plaza con galería completa

- **WHEN** `GET /api/v1/spots/{id}` para una plaza con múltiples fotos
- **THEN** la respuesta incluye el array `fotos` ordenado por `orden` ascendente

#### Scenario: Plaza no perteneciente al parking del tenant

- **WHEN** `GET /api/v1/spots/{id}` con el ID de una plaza de otro parking
- **THEN** el sistema devuelve HTTP 404

### Requirement: PROPIETARIO puede consultar sus plazas

El sistema SHALL permitir al PROPIETARIO obtener la lista de sus plazas (`GET /api/v1/spots/mias`) incluyendo estado, características y fotos, y consultar el detalle de una plaza concreta (`GET /api/v1/spots/{id}`) siempre que le pertenezca.

#### Scenario: Propietario lista sus plazas

- **WHEN** PROPIETARIO hace `GET /api/v1/spots/mias`
- **THEN** el sistema devuelve solo las plazas cuyo `propietario_id` coincide con su `PropietarioProfile`; HTTP 200

#### Scenario: Propietario consulta plaza ajena

- **WHEN** PROPIETARIO hace `GET /api/v1/spots/{id}` con una plaza de otro propietario
- **THEN** el sistema responde HTTP 403
