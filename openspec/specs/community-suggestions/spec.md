# Spec: community-suggestions

## Purpose

Gestión de quejas y sugerencias de los miembros de la comunidad de propietarios. Permite a propietarios e inquilinos comunicarse con el equipo gestor del parking de forma estructurada, incluyendo la opción de anonimato. ADMIN y GESTOR gestionan el ciclo de vida y pueden responder con notas.

## Requirements

### Requirement: Propietario e inquilino pueden enviar quejas y sugerencias
El sistema SHALL permitir a PROPIETARIO e INQUILINO enviar una queja o sugerencia al equipo gestor del parking, con opción de hacerlo de forma anónima. ADMIN y GESTOR también pueden crearlas.

#### Scenario: Propietario envía sugerencia
- **WHEN** un PROPIETARIO envía POST /api/v1/sugerencias con tipo SUGERENCIA y contenido
- **THEN** el sistema crea la sugerencia con estado RECIBIDA, asociada al parking, y retorna 201

#### Scenario: Propietario envía queja anónima
- **WHEN** un PROPIETARIO envía POST /api/v1/sugerencias con tipo QUEJA y anonima=true
- **THEN** el sistema crea la queja sin almacenar el userId del autor y retorna 201

#### Scenario: Usuario anónimo no puede enviar quejas
- **WHEN** se envía POST /api/v1/sugerencias sin token de autenticación
- **THEN** el sistema retorna 401

### Requirement: Notificación automática a ADMIN y GESTOR al recibir una queja o sugerencia
El sistema SHALL enviar un email de notificación a todos los ADMIN y GESTOR del parking cuando se reciba una nueva queja o sugerencia, indicando el tipo (QUEJA/SUGERENCIA) y si es anónima.

#### Scenario: Notificación enviada para nueva queja
- **WHEN** se crea una queja no anónima
- **THEN** el sistema envía email a todos los ADMIN y GESTOR con el tipo y un extracto del contenido

#### Scenario: Notificación no revela identidad en queja anónima
- **WHEN** se crea una queja anónima
- **THEN** el email de notificación indica "remitente anónimo" sin revelar el userId

### Requirement: ADMIN y GESTOR gestionan el estado de quejas y sugerencias
El sistema SHALL permitir a ADMIN y GESTOR actualizar el estado de una queja o sugerencia (RECIBIDA → EN_REVISION → RESUELTA | ARCHIVADA) y añadir una nota de respuesta.

#### Scenario: ADMIN cambia estado a EN_REVISION
- **WHEN** un ADMIN envía PATCH /api/v1/sugerencias/{id} con estado EN_REVISION
- **THEN** el sistema actualiza el estado y retorna 200

#### Scenario: ADMIN resuelve con nota de respuesta
- **WHEN** un ADMIN envía PATCH /api/v1/sugerencias/{id} con estado RESUELTA y notaRespuesta
- **THEN** el sistema guarda la nota y actualiza el estado

#### Scenario: PROPIETARIO no puede cambiar estado
- **WHEN** un PROPIETARIO intenta PATCH /api/v1/sugerencias/{id}
- **THEN** el sistema retorna 403

### Requirement: Listado de quejas y sugerencias con visibilidad por rol
El sistema SHALL retornar la lista de quejas y sugerencias adaptada al rol. PROPIETARIO e INQUILINO ven solo las suyas (sin identificar las anónimas de otros). ADMIN y GESTOR ven todas.

#### Scenario: PROPIETARIO lista sus sugerencias
- **WHEN** un PROPIETARIO solicita GET /api/v1/sugerencias
- **THEN** el sistema retorna solo las sugerencias/quejas creadas por ese usuario

#### Scenario: ADMIN lista todas con filtro de tipo
- **WHEN** un ADMIN solicita GET /api/v1/sugerencias?tipo=QUEJA
- **THEN** el sistema retorna todas las quejas del parking

#### Scenario: Quejas anónimas no revelan autor a ADMIN
- **WHEN** un ADMIN lista las quejas y hay quejas anónimas
- **THEN** las quejas anónimas aparecen con autorId null en la respuesta
