# Tasks: parking-fisica

## 1. Backend

- [x] 1.1 Añadir `AlturaMaximaMetros (decimal?)` y `AnchoMaximoMetros (decimal?)` a `Parking.cs`
- [x] 1.2 Configurar `HasPrecision(4, 2)` en `ParkingConfiguration.cs`
- [x] 1.3 Ampliar `ParkingCurrentResponse` con ambos campos; añadir `UpdateParkingFisicaRequest`
- [x] 1.4 Actualizar `GET /api/v1/parkings/current` para devolver los nuevos campos
- [x] 1.5 Añadir `PATCH /api/v1/parkings/current` [ADMIN] que guarda altura y ancho e invalida caché
- [x] 1.6 Crear y aplicar migración `AddParkingFisica`

## 2. Frontend

- [x] 2.1 Añadir `alturaMaximaMetros` y `anchoMaximoMetros` a `ParkingInfo` en `parking.service.ts`
- [x] 2.2 Añadir ambos campos a `ParkingActual` en `admin.service.ts` y método `updateParkingFisica()`
- [x] 2.3 Añadir sección "Características físicas" en `configuracion.component.ts`: vista + formulario inline edición
- [x] 2.4 Mostrar banner de restricciones en `alquiler-listado.component.ts` y `comprar-listado.component.ts`
- [x] 2.5 Mostrar badge de restricciones en `alquiler-ficha.component.ts` y `comprar-ficha.component.ts`
