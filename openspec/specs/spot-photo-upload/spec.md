## Purpose

Gestión completa del ciclo de vida de fotos de plaza: subida de ficheros desde la aplicación, almacenamiento en servidor, servicio de estáticos y UI de administración en portales Admin y Propietario.

## Requirements

### Requirement: Subida de fichero de foto

El sistema SHALL aceptar ficheros de imagen enviados desde el navegador mediante `multipart/form-data` y almacenarlos en el servidor local.

#### Scenario: Subida válida

- **WHEN** ADMIN o PROPIETARIO envía `POST /api/v1/spots/{id}/fotos/upload` con un fichero de imagen (JPEG, PNG, WebP) de tamaño ≤ 10 MB
- **THEN** el sistema guarda el fichero en `./uploads/{parkingSlug}/spots/{spotId}/{uuid}.{ext}`, crea una entrada `FotoPlaza` con la URL pública relativa y devuelve `201 Created` con el `FotoResponse`

#### Scenario: Límite de fotos alcanzado

- **WHEN** la plaza ya tiene 10 fotos y se intenta subir una más
- **THEN** el sistema devuelve `422 Unprocessable Entity` con mensaje "Se ha alcanzado el límite máximo de 10 fotos por plaza."

#### Scenario: Tipo de fichero inválido

- **WHEN** el fichero enviado no es una imagen (MIME type distinto de `image/jpeg`, `image/png`, `image/webp`)
- **THEN** el sistema devuelve `422 Unprocessable Entity` con mensaje descriptivo

#### Scenario: Fichero demasiado grande

- **WHEN** el fichero supera 10 MB
- **THEN** el sistema devuelve `422 Unprocessable Entity` con mensaje descriptivo

#### Scenario: Sin permiso

- **WHEN** un rol sin permiso (GESTOR, INQUILINO) intenta subir una foto
- **THEN** el sistema devuelve `403 Forbidden`

---

### Requirement: Servicio de ficheros estáticos

El sistema SHALL servir los ficheros de imagen subidos mediante una ruta HTTP pública.

#### Scenario: Acceso a imagen existente

- **WHEN** cualquier cliente realiza `GET /uploads/{parkingSlug}/spots/{spotId}/{filename}`
- **THEN** el servidor devuelve el fichero con el `Content-Type` correcto y código `200 OK`

#### Scenario: Imagen no encontrada

- **WHEN** la ruta solicitada no corresponde a ningún fichero
- **THEN** el servidor devuelve `404 Not Found`

---

### Requirement: Eliminación de foto

El sistema SHALL permitir eliminar una foto de plaza, borrando también el fichero del disco.

#### Scenario: Eliminación exitosa

- **WHEN** ADMIN o PROPIETARIO envía `DELETE /api/v1/spots/{id}/fotos/{fotoId}`
- **THEN** el sistema elimina la entrada `FotoPlaza` de la base de datos y el fichero físico del disco, devolviendo `204 No Content`

---

### Requirement: Reordenación de fotos

El sistema SHALL permitir cambiar el orden de visualización de las fotos de una plaza.

#### Scenario: Reordenación exitosa

- **WHEN** ADMIN o PROPIETARIO envía `PUT /api/v1/spots/{id}/fotos/orden` con la lista de IDs y sus nuevos valores de orden
- **THEN** el sistema actualiza el campo `Orden` de cada `FotoPlaza` y devuelve `204 No Content`

---

### Requirement: UI de gestión de fotos — portal Admin

El portal Admin SHALL ofrecer una sección de gestión de fotos dentro de la ficha de edición de cada plaza.

#### Scenario: Visualización del estado actual

- **WHEN** el ADMIN accede a la edición de una plaza
- **THEN** ve la galería de fotos actuales (hasta 10), con botón de subida, botón de eliminación por foto y controles de reordenación

#### Scenario: Subida desde navegador

- **WHEN** el ADMIN selecciona un fichero de imagen y pulsa subir
- **THEN** ve un preview inmediato, se envía el fichero al backend y la foto aparece en la galería al completarse la subida

#### Scenario: Plaza sin fotos

- **WHEN** la plaza no tiene fotos aún
- **THEN** se muestra un área de drop con mensaje "Añade fotos de la plaza"

---

### Requirement: UI de gestión de fotos — portal Propietario

El portal Propietario SHALL ofrecer la misma gestión de fotos en el detalle de cada plaza propia.

#### Scenario: Acceso restringido a plaza propia

- **WHEN** el PROPIETARIO accede al detalle de una de sus plazas
- **THEN** puede gestionar fotos de esa plaza (subir, eliminar, reordenar) con la misma interfaz que el ADMIN

#### Scenario: Acceso a plaza ajena

- **WHEN** el PROPIETARIO intenta acceder al detalle de una plaza que no le pertenece
- **THEN** el backend devuelve `403 Forbidden`
