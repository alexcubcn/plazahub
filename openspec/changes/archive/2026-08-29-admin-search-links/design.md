## Context

El portal de administración tiene dos vistas de listado: `/admin/plazas` y `/admin/propietarios`. Ambas cargan todos los datos al inicio (no paginadas) lo que hace que el filtrado client-side sea suficiente para el MVP (350–500 plazas). La navegación entre entidades es inexistente: no hay forma de ir desde una plaza al propietario ni desde el propietario a sus plazas.

El backend ya soporta `?propietarioId=` en `GET /api/v1/spots` pero el frontend no lo usa. El backend devuelve `SpotSummaryResponse` sin datos del inquilino activo, aunque `ContratoAlquiler` existe con la relación.

## Goals / Non-Goals

**Goals:**
- Buscador client-side por número de plaza en `/admin/plazas`
- Buscador client-side por nombre en `/admin/propietarios`
- Filtro por propietario en plazas (query param `?propietarioId=`) aplicado al cargar si viene en la URL
- Chip "N plazas" del propietario navega a `/admin/plazas?propietarioId=xxx`
- Nombre del propietario en la tarjeta de plaza es un enlace a `/admin/propietarios/:id`
- Nueva página `/admin/propietarios/:id` con ficha completa (datos personales + plazas)
- Plaza ALQUILADA muestra nombre del inquilino con link a `/admin/contratos?plazaId=xxx`
- Enriquecer `GET /api/v1/spots` con `InquilinoId?` y `NombreInquilino?` (join con contrato activo)

**Non-Goals:**
- Paginación server-side (suficiente con client-side para MVP)
- Búsqueda full-text con Postgres (client-side es suficiente)
- Ficha de inquilino (no existe portal admin de inquilino, el link va a contratos)
- Nuevo endpoint específico para ficha de propietario (ya existe `GET /api/v1/propietarios/{id}`)

## Decisions

### 1. Filtrado client-side vs server-side
Los datos ya están en memoria al cargar el componente. El buscador usa `computed()` de Angular signals para filtrar el array en tiempo real, sin llamadas HTTP adicionales. Suficiente para 500 plazas.

### 2. Filtro por propietarioId via query param
Al cargar `plazas.component.ts`, se lee `ActivatedRoute.snapshot.queryParams.propietarioId`. Si existe, se pre-aplica el filtro. La URL persiste mientras el usuario navega dentro de la vista. Al borrar el filtro de texto, se limpia también el query param usando `Router.navigate`.

### 3. Enriquecimiento del DTO en backend
`SpotSummaryResponse` añade dos campos opcionales: `InquilinoId: Guid?` y `NombreInquilino: string?`. El método `GetAll` en `SpotsController` incluye un join LEFT con `ContratoAlquiler` donde `Estado = "ACTIVO"`. Sin breaking change (campos opcionales, null por defecto).

```csharp
// JOIN añadido al query:
var spotsQuery = dbContext.PlazasParking
    .AsNoTracking()
    .Include(s => s.Propietario)
    .Where(s => s.ParkingId == parkingId);

// Proyección con subquery LEFT JOIN:
var spots = await spotsQuery
    .Select(s => new {
        Spot = s,
        Contrato = dbContext.ContratosAlquiler
            .Where(c => c.PlazaId == s.Id && c.Estado == "ACTIVO")
            .Select(c => new { c.InquilinoId, NombreInquilino = c.Inquilino.UserName })
            .FirstOrDefault()
    })
    .OrderBy(x => x.Spot.NumeroPlaza)
    .ToListAsync(ct);
```

> **Nota**: `NombreInquilino` se obtiene de `ApplicationUser.UserName` o del profile del inquilino. Si no existe profile separado de inquilino, usar el `Email` del `ApplicationUser` como fallback.

### 4. Navegación propietario → plazas
El chip usa `[routerLink]="['/admin/plazas']" [queryParams]="{ propietarioId: prop.id }"`. Angular Router actualiza la URL sin recarga de página. `plazas.component` lee el query param en `ngOnInit`.

### 5. Ficha de propietario (`/admin/propietarios/:id`)
Nuevo componente `PropietarioFichaComponent` standalone. Carga:
- `GET /api/v1/propietarios/:id` — datos del propietario (ya existe)
- `GET /api/v1/spots?propietarioId=:id` — plazas asignadas (ya existe)

La ficha muestra: datos personales, IBAN, notas, y una tabla de sus plazas con estado y acciones de navegación.

### 6. Link a contratos desde plaza ALQUILADA
El enlace `[routerLink]="['/admin/contratos']" [queryParams]="{ plazaId: plaza.id }"` asume que la vista de contratos soporta el filtro `?plazaId=`. Si no lo soporta actualmente, el enlace navega al listado sin filtro (no es bloqueante).

## Risks / Trade-offs

- **Join en `GetAll`**: añadir el subquery LEFT JOIN puede impactar levemente la performance en parkings con muchos contratos históricos. Mitigación: añadir índice en `ContratoAlquiler(PlazaId, Estado)` si no existe.
- **NombreInquilino**: los inquilinos son `ApplicationUser` y pueden no tener un profile de inquilino separado. Se usa `Email` como fallback, que siempre existe.
- **Ficha de propietario**: la ruta `/admin/propietarios/:id` puede colisionar con rutas futuras bajo `/admin/propietarios/`. Solución: ordenar las rutas correctamente en `admin.routes.ts` (rutas estáticas antes que las dinámicas).
