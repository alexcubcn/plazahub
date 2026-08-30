## 1. Base de datos — Cambios en dominio y migración

- [x] 1.1 Añadir campos `PrefijoPlaza: string?`, `SeparadorPlaza: string?`, `DigitosPlaza: int` a la entidad `Parking` (default `DigitosPlaza = 0`)
- [x] 1.2 Hacer `PlazaParking.PropietarioId` nullable (`Guid?`) y su navigation property nullable
- [x] 1.3 Actualizar `ParkingConfiguration.cs` y `PlazaParkingConfiguration.cs` con los nuevos campos y la FK nullable
- [x] 1.4 Crear migración EF Core `AddSpotBulkSetup`
- [x] 1.5 Aplicar migración (`dotnet ef database update`)

## 2. Backend — DTOs y endpoint de nomenclatura

- [x] 2.1 Añadir `PrefijoPlaza`, `SeparadorPlaza`, `DigitosPlaza` a `ParkingCurrentResponse` y a `UpdateParkingFisicaRequest`
- [x] 2.2 Actualizar `PATCH /api/v1/parkings/current` en `ParkingsController` para guardar los nuevos campos
- [x] 2.3 Añadir método helper `FormatearNumeroPlaza(int numero, Parking parking): string` en `SpotsController` o clase estática auxiliar

## 3. Backend — Endpoints bulk

- [x] 3.1 Añadir `GET /api/v1/spots/bulk/preview?desde&hasta&planta` [ADMIN]: valida rango ≤500, genera números con nomenclatura, detecta colisiones, devuelve preview sin persistir
- [x] 3.2 Añadir `POST /api/v1/spots/bulk` [ADMIN]: valida rango ≤500, genera plazas saltando colisiones, devuelve `{ creadas, saltadas }`
- [x] 3.3 Añadir DTOs `BulkPreviewResponse` y `BulkCreateRequest` en `SpotDtos.cs`

## 4. Backend — Adaptar código existente a PropietarioId nullable

- [x] 4.1 Revisar todos los accesos a `s.Propietario.NombreCompleto` en `SpotsController` y usar `?.` con fallback `"Sin propietario"`
- [x] 4.2 Revisar `GetAll` en `SpotsController`: el `Include(s => s.Propietario)` y la proyección deben funcionar con propietario null
- [x] 4.3 Verificar que `dotnet build` pasa sin errores tras los cambios de nullability

## 5. Frontend — Campos de nomenclatura en ParkingActual y servicio

- [x] 5.1 Añadir `prefijoPlaza`, `separadorPlaza`, `digitosPlaza` a la interfaz `ParkingActual` en `admin.service.ts`
- [x] 5.2 Añadir métodos al servicio: `previewBulk(desde, hasta, planta?)` y `crearBulk(desde, hasta, planta?)`

## 6. Frontend — Sección "Plazas" en `/admin/configuracion`

- [x] 6.1 Añadir sub-sección "Nomenclatura de plazas" en `configuracion.component.ts`: formulario inline con `prefijoPlaza`, `separadorPlaza`, `digitosPlaza` y preview en tiempo real calculado con `computed()`
- [x] 6.2 Añadir sub-sección "Generar plazas": formulario con `desde`, `hasta`, `planta` (select con las plantas del parking)
- [x] 6.3 Implementar botón "Previsualizar": llama a `previewBulk()` y muestra chips con los números generados + aviso de colisiones en banner amarillo
- [x] 6.4 Implementar botón "Confirmar y crear": llama a `crearBulk()`, muestra resultado ("✓ N creadas, M ya existían") y resetea el formulario
- [x] 6.5 Adaptar la tarjeta de plaza en `plazas.component.ts`: si `nombrePropietario` está vacío o null, mostrar "Sin propietario" sin enlace clickable
- [x] 6.6 Añadir edición de plantas en la tarjeta "Datos del parking": chips removibles + input para añadir, guardado vía `PATCH /api/v1/parkings/current` (gap detectado en revisión)
