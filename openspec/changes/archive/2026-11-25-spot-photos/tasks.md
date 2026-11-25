## 1. Backend — Static files y endpoint de upload

- [x] 1.1 Registrar `PhysicalFileProvider` en `Program.cs` para servir `/uploads/` desde el `BasePath` configurado en `FileStorage:BasePath`
- [x] 1.2 Añadir `POST /api/v1/spots/{id}/fotos/upload` en `SpotsController` que acepte `IFormFile`, valide MIME type (`image/jpeg`, `image/png`, `image/webp`) y tamaño (≤ 10 MB), guarde con `LocalFileStorageService` en subcarpeta `spots/{spotId}/` y cree la entrada `FotoPlaza`
- [x] 1.3 Actualizar `DELETE /api/v1/spots/{id}/fotos/{fotoId}` para borrar también el fichero físico del disco cuando la URL corresponde a un upload local (empieza por el parkingSlug/spots/)
- [x] 1.4 Verificar que el límite de 10 fotos aplica al nuevo endpoint de upload igual que al endpoint de URL

## 2. Frontend — Servicio

- [x] 2.1 Añadir método `uploadFoto(spotId: string, file: File)` en `SpotService` que construya un `FormData` y llame a `POST /api/v1/spots/{id}/fotos/upload`
- [x] 2.2 Añadir método `deleteFoto(spotId: string, fotoId: string)` en `SpotService` (si no existe ya)
- [x] 2.3 Añadir método `reordenarFotos(spotId: string, orden: { id: string; orden: number }[])` en `SpotService` (si no existe ya)

## 3. Frontend — Componente SpotFotosComponent

- [x] 3.1 Crear `plazahub-web/src/app/shared/spot-fotos.component.ts` como standalone component con input `spotId: string`
- [x] 3.2 Al inicializar, cargar las fotos actuales de la plaza vía `GET /api/v1/spots/{id}` (ya devuelve el array `fotos`)
- [x] 3.3 Implementar área de subida: `<input type="file" accept="image/*">` con preview inmediato de la imagen seleccionada antes de confirmar
- [x] 3.4 Implementar lista de fotos actuales con: miniatura, botón eliminar, botones subir/bajar orden
- [x] 3.5 Implementar estado vacío: mensaje "Añade fotos de la plaza" con área de drop visual
- [x] 3.6 Mostrar `app-spinner` durante subida y operaciones asíncronas
- [x] 3.7 Mostrar mensaje de error cuando se supera el límite de 10 fotos o el fichero es inválido

## 4. Integración — Portal Admin

- [x] 4.1 Localizar la ficha/edición de plaza en el portal Admin (`admin/plazas/`)
- [x] 4.2 Añadir sección "Fotos" con `<app-spot-fotos [spotId]="plaza.id" />` en la vista de edición de plaza

## 5. Integración — Portal Propietario

- [x] 5.1 Localizar la vista de detalle de plaza en el portal Propietario (`propietario/plazas/`)
- [x] 5.2 Añadir sección "Fotos" con `<app-spot-fotos [spotId]="plaza.id" />` en la vista de detalle

## 6. Verificación

- [x] 6.1 Verificar en browser: subir una foto desde portal Admin y comprobar que aparece en la galería pública del catálogo de alquiler
- [x] 6.2 Verificar en browser: subir foto desde portal Propietario y comprobar que aparece en la ficha
- [x] 6.3 Verificar que la eliminación borra tanto la fila DB como el fichero del disco
- [x] 6.4 Verificar que al subir la foto número 11 se muestra el error correctamente
- [x] 6.5 Verificar que un fichero no-imagen (PDF, TXT) es rechazado con mensaje descriptivo
