# Spec: Contact Directory

**Purpose**: Directorio configurable de contactos importantes del parking (proveedores, emergencias, mantenimiento). ADMIN gestiona; todos los roles autenticados consultan.

---

## Requirements
### Requirement: Directorio de contactos importantes del parking
El sistema SHALL permitir al ADMIN gestionar un directorio de contactos de servicio del parking (proveedores, emergencias, mantenimiento, etc.). Cada entrada tendrá: nombre, teléfono, categoría (`MANTENIMIENTO` | `SEGURIDAD` | `SERVICIOS` | `EMERGENCIAS` | `OTRO`), descripción opcional, email opcional, orden (entero para ordenar la lista manualmente) y estado activo/inactivo. El ADMIN puede crear, editar, reordenar y desactivar entradas. Todos los roles autenticados del parking (GESTOR, PROPIETARIO, INQUILINO) pueden ver el listado de entradas activas en modo solo lectura.

#### Scenario: ADMIN crea una entrada en el directorio
- **WHEN** un ADMIN hace `POST /api/v1/directorio` con nombre, teléfono y categoría
- **THEN** el sistema SHALL crear el `DirectorioContacto` con `activo: true` y devolverlo con HTTP 201

#### Scenario: ADMIN actualiza una entrada existente
- **WHEN** un ADMIN hace `PUT /api/v1/directorio/{id}` con nuevos datos
- **THEN** el sistema SHALL actualizar la entrada y devolver HTTP 200

#### Scenario: ADMIN desactiva una entrada sin borrarla
- **WHEN** un ADMIN hace `PATCH /api/v1/directorio/{id}` con `activo: false`
- **THEN** el sistema SHALL marcar la entrada como inactiva; dejará de aparecer en el listado público pero se conserva en base de datos

#### Scenario: ADMIN elimina una entrada permanentemente
- **WHEN** un ADMIN hace `DELETE /api/v1/directorio/{id}`
- **THEN** el sistema SHALL eliminar el registro y devolver HTTP 204

#### Scenario: Propietario o Inquilino consulta el directorio
- **WHEN** un PROPIETARIO o INQUILINO hace `GET /api/v1/directorio`
- **THEN** el sistema SHALL devolver únicamente las entradas con `activo: true` del parking, ordenadas por `orden` ASC y luego por categoría

#### Scenario: GESTOR consulta el directorio durante su turno
- **WHEN** un GESTOR hace `GET /api/v1/directorio`
- **THEN** el sistema SHALL devolver el mismo listado activo que ven propietarios e inquilinos

#### Scenario: Usuario no autenticado no puede acceder al directorio
- **WHEN** una petición sin token JWT hace `GET /api/v1/directorio`
- **THEN** el sistema SHALL devolver HTTP 401

#### Scenario: ADMIN obtiene el listado completo incluyendo entradas inactivas
- **WHEN** un ADMIN hace `GET /api/v1/directorio?incluirInactivos=true`
- **THEN** el sistema SHALL devolver todas las entradas del parking, activas e inactivas, con campo `activo: bool` en cada una
