# Design: parking-fisica

## Backend

- `Parking.cs`: añadir `AlturaMaximaMetros (decimal?)` y `AnchoMaximoMetros (decimal?)`
- `ParkingConfiguration.cs`: `HasPrecision(4, 2)` para ambos
- `ParkingDtos.cs`: ampliar `ParkingCurrentResponse` con ambos campos; nuevo `UpdateParkingFisicaRequest`
- `ParkingsController.cs`: actualizar `GetCurrent`; nuevo `PATCH /current` [ADMIN]
- Migración: `AddParkingFisica`

## Frontend

- `ParkingInfo` interface en `parking.service.ts`: añadir ambos campos
- `ParkingActual` interface en `admin.service.ts`: añadir ambos campos + método `updateParkingFisica()`
- `configuracion.component.ts`: sección "Características físicas" con vista + formulario inline de edición
- Catálogo público: banner de restricciones en `alquiler-listado`, `comprar-listado`, `alquiler-ficha`, `comprar-ficha`
