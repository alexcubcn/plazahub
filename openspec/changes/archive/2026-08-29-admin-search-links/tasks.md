## 1. Backend — Enriquecer SpotSummaryResponse con datos de inquilino

- [x] 1.1 Añadir campos `InquilinoId: Guid?` y `NombreInquilino: string?` a `SpotSummaryResponse` en `SpotDtos.cs`
- [x] 1.2 Modificar `GetAll` en `SpotsController` para hacer join LEFT con `ContratoAlquiler` activo y proyectar `InquilinoId`/`NombreInquilino` (usar email de `ApplicationUser` como fallback de nombre)
- [x] 1.3 Actualizar `MapToSummary` para incluir los nuevos campos opcionales

## 2. Frontend — Buscador en Plazas y filtro por propietario

- [x] 2.1 Añadir campos `inquilinoId` y `nombreInquilino` a la interfaz `PlazaAdmin` en `plazas.component.ts`
- [x] 2.2 Añadir campo de búsqueda de texto en el header de `/admin/plazas` (MatInput con icono search)
- [x] 2.3 Implementar `filtroTexto` signal y lógica de filtrado combinado (texto + estado + propietarioId) usando `computed()`
- [x] 2.4 Leer query param `?propietarioId=` en `ngOnInit` usando `ActivatedRoute` y pre-aplicar el filtro
- [x] 2.5 Mostrar banner/chip de "Filtrando por propietario" con botón para limpiar el filtro cuando `propietarioId` esté activo
- [x] 2.6 Hacer que el nombre del propietario en la tarjeta sea un `[routerLink]` a `/admin/propietarios/:propietarioId`
- [x] 2.7 Mostrar nombre del inquilino en tarjeta cuando `estado === 'ALQUILADA'` y `nombreInquilino` existe, con link a `/admin/contratos?plazaId=:id`

## 3. Frontend — Buscador en Propietarios y chip clickable

- [x] 3.1 Añadir campo de búsqueda de texto en el header de `/admin/propietarios` (MatInput con icono search)
- [x] 3.2 Implementar `filtroTexto` signal y `propietariosFiltrados` computed que filtre por `nombreCompleto` case-insensitive
- [x] 3.3 Cambiar el chip "N plazas" a un `[routerLink]` a `/admin/plazas?propietarioId=:id` con `MatChipSet` interactivo

## 4. Frontend — Ficha de Propietario

- [x] 4.1 Crear componente standalone `PropietarioFichaComponent` en `plazahub-web/src/app/admin/propietarios/ficha/`
- [x] 4.2 La ficha carga `GET /api/v1/propietarios/:id` y `GET /api/v1/spots?propietarioId=:id` en paralelo con `forkJoin`
- [x] 4.3 Mostrar datos personales del propietario (nombre, NIF, email, teléfono, dirección, IBAN) en tarjeta de detalle
- [x] 4.4 Mostrar tabla o grid de las plazas del propietario con estado y enlace a la vista admin de plazas
- [x] 4.5 Mostrar mensaje "Propietario no encontrado" si el endpoint devuelve 404
- [x] 4.6 Añadir ruta `/admin/propietarios/:id` en `admin.routes.ts` apuntando al nuevo componente (antes de cualquier ruta estática bajo `/propietarios/`)
