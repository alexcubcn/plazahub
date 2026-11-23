# Spec: community-incidents

## Purpose

Gestión de incidencias en la comunidad de propietarios. Permite a propietarios e inquilinos reportar averías, problemas o situaciones que requieren atención del equipo gestor del parking. Incluye ciclo de vida completo, notificaciones automáticas, adjuntos y comentarios internos de coordinación.

## Requirements

### Requirement: Propietario e inquilino pueden crear incidencias
El sistema SHALL permitir a usuarios con rol PROPIETARIO, INQUILINO o VIGILANTE crear una incidencia en su parking, especificando título, descripción, categoría y urgencia. Los usuarios ADMIN y GESTOR también pueden crearlas.

#### Scenario: Propietario crea incidencia con urgencia alta
- **WHEN** un PROPIETARIO envía POST /api/v1/incidencias con título, categoría AVERIA y urgencia ALTA
- **THEN** el sistema crea la incidencia con estado ABIERTA, la asocia al parking del usuario y retorna 201

#### Scenario: Inquilino crea incidencia
- **WHEN** un INQUILINO envía POST /api/v1/incidencias con datos válidos
- **THEN** el sistema crea la incidencia con estado ABIERTA y retorna 201

#### Scenario: VIGILANTE crea incidencia de seguridad
- **WHEN** un VIGILANTE envía POST /api/v1/incidencias con categoría SEGURIDAD, urgencia ALTA y zona "Planta -2, acceso norte"
- **THEN** el sistema crea la incidencia con estado ABIERTA, persiste la zona y retorna 201

#### Scenario: Usuario no autenticado no puede crear incidencia
- **WHEN** se envía POST /api/v1/incidencias sin token de autenticación
- **THEN** el sistema retorna 401

### Requirement: Notificación automática a ADMIN y GESTOR al crear incidencia
El sistema SHALL enviar un email de notificación a todos los usuarios con rol ADMIN y GESTOR del parking afectado cuando se crea una nueva incidencia, incluyendo el nivel de urgencia.

#### Scenario: Notificación enviada tras creación
- **WHEN** se crea una incidencia con urgencia URGENTE
- **THEN** el sistema envía un email a todos los ADMIN y GESTOR del parking con el título, categoría y urgencia de la incidencia

#### Scenario: Incidencia sin ADMIN ni GESTOR no falla
- **WHEN** se crea una incidencia en un parking sin usuarios ADMIN o GESTOR
- **THEN** el sistema crea la incidencia correctamente sin enviar emails

### Requirement: ADMIN y GESTOR gestionan el ciclo de vida de la incidencia
El sistema SHALL permitir a ADMIN y GESTOR actualizar el estado de una incidencia (ABIERTA → EN_PROGRESO → RESUELTA → CERRADA) y asignarla a un gestor concreto.

#### Scenario: ADMIN cambia estado a EN_PROGRESO
- **WHEN** un ADMIN envía PATCH /api/v1/incidencias/{id} con estado EN_PROGRESO
- **THEN** el sistema actualiza el estado y retorna 200 con la incidencia actualizada

#### Scenario: PROPIETARIO no puede cambiar estado
- **WHEN** un PROPIETARIO envía PATCH /api/v1/incidencias/{id}/estado
- **THEN** el sistema retorna 403

#### Scenario: Incidencia resuelta puede cerrarse
- **WHEN** un ADMIN envía PATCH /api/v1/incidencias/{id} con estado CERRADA desde RESUELTA
- **THEN** el sistema actualiza el estado a CERRADA

### Requirement: Adjuntos opcionales en incidencias
El sistema SHALL permitir subir hasta 3 adjuntos (imágenes o documentos) al crear o actualizar una incidencia, almacenándolos mediante IFileStorageService.

#### Scenario: Propietario sube foto al crear incidencia
- **WHEN** un PROPIETARIO envía un multipart/form-data con datos de incidencia y un fichero imagen
- **THEN** el sistema almacena el fichero, crea la incidencia y devuelve la URL relativa del adjunto en la respuesta

#### Scenario: Límite de 3 adjuntos por incidencia
- **WHEN** se intenta añadir un 4.º adjunto a una incidencia que ya tiene 3
- **THEN** el sistema retorna 422 con mensaje de error indicando el límite

### Requirement: Comentarios internos en incidencias
El sistema SHALL permitir a ADMIN y GESTOR añadir comentarios internos a una incidencia para coordinación. Estos comentarios NO son visibles para PROPIETARIO ni INQUILINO.

#### Scenario: GESTOR añade comentario interno
- **WHEN** un GESTOR envía POST /api/v1/incidencias/{id}/comentarios con texto
- **THEN** el sistema crea el comentario asociado a la incidencia y retorna 201

#### Scenario: PROPIETARIO no ve comentarios internos
- **WHEN** un PROPIETARIO solicita GET /api/v1/incidencias/{id}
- **THEN** la respuesta no incluye la lista de comentarios internos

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

### Requirement: Listado de incidencias con filtros
El sistema SHALL retornar la lista de incidencias del parking con filtros opcionales por estado, categoría y urgencia. El listado se adapta al rol: PROPIETARIO e INQUILINO ven solo las suyas; ADMIN y GESTOR ven todas.

#### Scenario: PROPIETARIO lista sus incidencias
- **WHEN** un PROPIETARIO solicita GET /api/v1/incidencias
- **THEN** el sistema retorna solo las incidencias creadas por ese usuario, ordenadas por fecha descendente

#### Scenario: ADMIN lista todas con filtro de urgencia
- **WHEN** un ADMIN solicita GET /api/v1/incidencias?urgencia=URGENTE
- **THEN** el sistema retorna todas las incidencias urgentes del parking

#### Scenario: Filtro por estado
- **WHEN** un GESTOR solicita GET /api/v1/incidencias?estado=ABIERTA
- **THEN** el sistema retorna solo las incidencias con estado ABIERTA
