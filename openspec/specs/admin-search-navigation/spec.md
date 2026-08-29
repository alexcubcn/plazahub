# Capability: admin-search-navigation

## Purpose

Proporciona búsqueda, filtrado y navegación cruzada en el portal de administración entre las vistas de Plazas y Propietarios, permitiendo localizar entidades rápidamente y navegar entre ellas sin perder el contexto.

## Requirements

### Requirement: Buscador de plazas por número

El sistema SHALL incluir un campo de búsqueda en la vista `/admin/plazas` que filtre en tiempo real las tarjetas de plaza por `numeroPlaza` (coincidencia parcial, case-insensitive). El filtro SHALL combinarse con el filtro de estado existente (ambos activos simultáneamente). Al borrar el texto de búsqueda, SHALL mostrar todas las plazas que cumplan el filtro de estado activo.

#### Scenario: Admin busca plaza por número parcial
- **GIVEN** un parking con plazas "A-001", "A-002", "B-001"
- **WHEN** el ADMIN escribe "A" en el buscador
- **THEN** el sistema SHALL mostrar "A-001" y "A-002" ocultando "B-001"

#### Scenario: Buscador combinado con filtro de estado
- **GIVEN** plazas "A-001 DISPONIBLE", "A-002 ALQUILADA", "B-001 DISPONIBLE"
- **WHEN** el ADMIN filtra por estado "DISPONIBLE" y escribe "A"
- **THEN** el sistema SHALL mostrar solo "A-001" (cumple ambos filtros)

---

### Requirement: Buscador de propietarios por nombre

El sistema SHALL incluir un campo de búsqueda en la vista `/admin/propietarios` que filtre en tiempo real por `nombreCompleto` (coincidencia parcial, case-insensitive). Los resultados se actualizan en cada pulsación de tecla.

#### Scenario: Admin busca propietario por apellido
- **GIVEN** propietarios "Ana García", "Luis García", "Pedro Martínez"
- **WHEN** el ADMIN escribe "García"
- **THEN** el sistema SHALL mostrar "Ana García" y "Luis García"

---

### Requirement: Navegación desde Propietario a sus Plazas

El chip "N plazas" en la tarjeta de propietario SHALL ser clickable y navegar a `/admin/plazas?propietarioId=<id>`. Al cargar la vista de plazas con ese query param, el sistema SHALL filtrar automáticamente mostrando solo las plazas de ese propietario y SHALL mostrar un banner o indicador de que el filtro está activo con opción de limpiarlo.

#### Scenario: Admin navega desde propietario a sus plazas
- **GIVEN** un propietario con id "abc-123" con 3 plazas asignadas
- **WHEN** el ADMIN hace click en el chip "3 plazas" en la tarjeta del propietario
- **THEN** el sistema SHALL navegar a `/admin/plazas?propietarioId=abc-123` mostrando solo esas 3 plazas

#### Scenario: Filtro de propietario visible y limpiable
- **WHEN** la vista de plazas carga con `?propietarioId=abc-123` activo
- **THEN** el sistema SHALL mostrar un indicador del filtro activo con un botón o enlace para limpiar el filtro y ver todas las plazas

---

### Requirement: Navegación desde Plaza a Ficha de Propietario

El nombre del propietario mostrado en la tarjeta de plaza en `/admin/plazas` SHALL ser un enlace clickable que navegue a `/admin/propietarios/<propietarioId>`.

#### Scenario: Admin navega desde plaza a ficha del propietario
- **WHEN** el ADMIN hace click en el nombre del propietario en la tarjeta de una plaza
- **THEN** el sistema SHALL navegar a `/admin/propietarios/<propietarioId>` mostrando la ficha completa del propietario

---

### Requirement: Ficha de Propietario

El sistema SHALL proveer una ruta `/admin/propietarios/:id` con una vista de detalle del propietario que incluya: datos personales (nombre, NIF, email, teléfono, dirección, IBAN), lista de plazas asignadas con estado y enlace a cada plaza, y un enlace de retorno a la lista de propietarios. La vista carga datos de `GET /api/v1/propietarios/:id` y `GET /api/v1/spots?propietarioId=:id`.

#### Scenario: Admin ve la ficha completa de un propietario
- **GIVEN** un propietario con 2 plazas asignadas
- **WHEN** el ADMIN navega a `/admin/propietarios/<id>`
- **THEN** el sistema SHALL mostrar los datos del propietario y la lista de sus 2 plazas con su estado actual

#### Scenario: Ruta inexistente devuelve mensaje de error
- **WHEN** el ADMIN navega a `/admin/propietarios/<id-inexistente>`
- **THEN** el sistema SHALL mostrar un mensaje "Propietario no encontrado" y un enlace de retorno

---

### Requirement: Inquilino visible en Plaza Alquilada

El sistema SHALL enriquecer la respuesta de `GET /api/v1/spots` (admin) con los campos opcionales `inquilinoId: string?` y `nombreInquilino: string?`. Cuando una plaza tiene `estado = "ALQUILADA"` y existe un `ContratoAlquiler` activo, estos campos SHALL contener el id y nombre del inquilino activo. La tarjeta de plaza en `/admin/plazas` SHALL mostrar el nombre del inquilino con un enlace a `/admin/contratos?plazaId=<plazaId>` cuando estos datos estén disponibles.

#### Scenario: Plaza alquilada muestra inquilino
- **GIVEN** una plaza con estado "ALQUILADA" con contrato activo del inquilino "Juan López"
- **WHEN** el sistema devuelve la lista de plazas admin
- **THEN** `SpotSummaryResponse` SHALL incluir `inquilinoId` y `nombreInquilino: "Juan López"`; la tarjeta SHALL mostrar ese nombre con enlace a contratos

#### Scenario: Plaza disponible no muestra inquilino
- **GIVEN** una plaza con estado "DISPONIBLE"
- **WHEN** el sistema devuelve la lista de plazas admin
- **THEN** `inquilinoId` y `nombreInquilino` SHALL ser null y la tarjeta no SHALL mostrar sección de inquilino
