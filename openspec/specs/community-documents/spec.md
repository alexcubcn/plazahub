# Spec: Community Documents

**Purpose**: Repositorio de documentos oficiales del parking (estatutos, reglamento, actas) con historial de versiones y descarga por roles autenticados.

---

## Requirements
### Requirement: Repositorio de documentos de la comunidad con versiones
El sistema SHALL permitir al ADMIN subir documentos oficiales del parking (estatutos, reglamento, actas, otros). Cada documento tendrá: nombre, tipo (`ESTATUTOS` | `REGLAMENTO` | `ACTA_REUNION` | `OTRO`), descripción opcional, y un historial de versiones. Cada versión incluye: número de versión (entero auto-incremental), fecha de subida, subido por (usuario), y ruta del fichero en disco. Los propietarios e inquilinos autenticados pueden ver el listado y descargar la versión vigente (la más reciente). Solo el ADMIN puede subir nuevas versiones o eliminar documentos.

#### Scenario: ADMIN sube un nuevo documento
- **WHEN** un ADMIN hace `POST /api/v1/documentos` con nombre, tipo y fichero (multipart/form-data)
- **THEN** el sistema SHALL crear el `DocumentoComunidad` y su primera `VersionDocumento` (version=1), guardar el fichero en disco bajo la ruta configurada y devolver HTTP 201

#### Scenario: ADMIN sube una nueva versión de un documento existente
- **WHEN** un ADMIN hace `POST /api/v1/documentos/{id}/versiones` con un nuevo fichero
- **THEN** el sistema SHALL crear una nueva `VersionDocumento` con version = (última versión + 1) y actualizar la referencia de versión vigente en el documento

#### Scenario: Propietario descarga la versión vigente de un documento
- **WHEN** un PROPIETARIO hace `GET /api/v1/documentos/{id}/descargar`
- **THEN** el sistema SHALL devolver el fichero de la versión más reciente con `Content-Disposition: attachment`

#### Scenario: Propietario ve el historial de versiones de un documento
- **WHEN** un PROPIETARIO hace `GET /api/v1/documentos/{id}/versiones`
- **THEN** el sistema SHALL devolver la lista de versiones con número, fecha y autor, ordenadas por versión DESC

#### Scenario: ADMIN elimina un documento y todas sus versiones
- **WHEN** un ADMIN hace `DELETE /api/v1/documentos/{id}`
- **THEN** el sistema SHALL eliminar el `DocumentoComunidad`, todas sus `VersionDocumento` y los ficheros en disco, y devolver HTTP 204

#### Scenario: Rol anónimo no puede acceder al repositorio de documentos
- **WHEN** una petición sin token JWT hace `GET /api/v1/documentos`
- **THEN** el sistema SHALL devolver HTTP 401
