## MODIFIED Requirements

### Requirement: Propietario e inquilino pueden crear incidencias
El sistema SHALL permitir a usuarios con rol PROPIETARIO, INQUILINO o VIGILANTE crear una incidencia en su parking, especificando título, descripción, categoría y urgencia. Los usuarios ADMIN y GESTOR también pueden crearlas.

#### Scenario: Propietario crea incidencia con urgencia alta
- **WHEN** un PROPIETARIO envía POST /api/v1/incidencias con título, categoría AVERIA y urgencia ALTA
- **THEN** el sistema crea la incidencia con estado ABIERTA, la asocia al parking del usuario y retorna 201

#### Scenario: VIGILANTE crea incidencia de seguridad
- **WHEN** un VIGILANTE envía POST /api/v1/incidencias con categoría SEGURIDAD, urgencia ALTA y zona "Planta -2, acceso norte"
- **THEN** el sistema crea la incidencia con estado ABIERTA, persiste la zona y retorna 201

#### Scenario: Usuario no autenticado no puede crear incidencia
- **WHEN** se envía POST /api/v1/incidencias sin token de autenticación
- **THEN** el sistema retorna 401

## ADDED Requirements

### Requirement: Categoría SEGURIDAD y campo zona en incidencias
El sistema SHALL añadir `SEGURIDAD` como valor válido del enum `CategoriaIncidencia`. La entidad `Incidencia` SHALL incluir el campo `Zona: string?` (max 200 chars, nullable). Este campo es opcional para todas las categorías pero relevante principalmente para incidencias de tipo SEGURIDAD. Los DTOs de creación y respuesta SHALL incluir `zona`. Las incidencias existentes tendrán `Zona = null`.

#### Scenario: Incidencia con categoría SEGURIDAD y zona
- **WHEN** se crea una incidencia con categoría SEGURIDAD y zona "Acceso peatonal norte"
- **THEN** el sistema SHALL persistir `CategoriaIncidencia = SEGURIDAD` y `Zona = "Acceso peatonal norte"` y devolverlos en la respuesta

#### Scenario: Zona es opcional en categorías no SEGURIDAD
- **WHEN** se crea una incidencia con categoría AVERIA sin zona
- **THEN** el sistema SHALL crear la incidencia con `Zona = null` sin error

### Requirement: Notificación prioritaria para incidencias SEGURIDAD con urgencia alta
El sistema SHALL, al crearse una incidencia con `CategoriaIncidencia = SEGURIDAD` y urgencia `ALTA` o `URGENTE`, enviar el email de notificación a ADMIN y GESTOR del parking con el prefijo `[SEGURIDAD]` en el asunto, independientemente de quién haya creado la incidencia.

#### Scenario: Incidencia SEGURIDAD-URGENTE notifica con prefijo
- **WHEN** se crea una incidencia con categoría SEGURIDAD y urgencia URGENTE
- **THEN** el email enviado a ADMIN y GESTOR SHALL tener asunto `[SEGURIDAD] Nueva incidencia urgente: <título>`

#### Scenario: Incidencia AVERIA-URGENTE notifica sin prefijo SEGURIDAD
- **WHEN** se crea una incidencia con categoría AVERIA y urgencia URGENTE
- **THEN** el email enviado SHALL tener el asunto estándar sin prefijo `[SEGURIDAD]`
