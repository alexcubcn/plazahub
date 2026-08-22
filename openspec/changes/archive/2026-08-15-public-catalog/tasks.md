## 1. Backend — Endpoint GET /api/v1/parkings/current

- [x] 1.1 Añadir DTO `ParkingCurrentResponse` en `PlazaHub.Application/Contracts/ParkingDtos.cs` con campos: `Id`, `Slug`, `Nombre`, `ModulosActivos` (string[])
- [x] 1.2 Añadir acción `GetCurrent` en `ParkingsController` (`[AllowAnonymous]`, `[HttpGet("current")]`) que lee `ICurrentParkingContext`, proyecta datos y devuelve `ParkingCurrentResponse`
- [x] 1.3 Configurar CORS en `Program.cs` para permitir `http://localhost:4200` en desarrollo

## 2. Proyecto Angular — Scaffold

- [x] 2.1 Crear proyecto Angular standalone en `src/PlazaHub.Web/` con `ng new plazahub-web --standalone --routing --style=scss`
- [x] 2.2 Añadir Angular Material (`ng add @angular/material`) con tema personalizado básico
- [x] 2.3 Configurar `provideHttpClient(withFetch())` en `app.config.ts`
- [x] 2.4 Crear estructura de carpetas: `core/`, `public/layout/`, `public/catalog/alquiler/`, `public/catalog/comprar/`, `public/aparcar-ahora/`, `shared/`

## 3. Shell — Core services y layout

- [x] 3.1 Crear `ParkingService` en `core/` que consume `GET /api/v1/parkings/current` y cachea el resultado
- [x] 3.2 Crear `FeatureService` en `core/` con método `isActive(modulo: string): boolean` que delega en `ParkingService`
- [x] 3.3 Configurar `APP_INITIALIZER` para llamar a `ParkingService` antes del primer render
- [x] 3.4 Crear `HeaderComponent` en `public/layout/` con nombre del parking, enlaces de navegación y lógica condicional para "Aparcar ahora" (oculto si FLEX inactivo)
- [x] 3.5 Crear `FooterComponent` en `public/layout/` con contenido básico
- [x] 3.6 Crear `PublicLayoutComponent` que encapsula header + `<router-outlet>` + footer
- [x] 3.7 Configurar rutas raíz en `app.routes.ts`: `/` redirige a `/plazas/alquiler`; rutas `/plazas/alquiler`, `/plazas/comprar` y `/aparcar-ahora` con lazy loading

## 4. Shared components

- [x] 4.1 Crear `SpotCardAlquilerComponent` en `shared/` — muestra foto, número, planta, iconos de tipos de vehículo, dimensiones; es clickable y emite evento de navegación
- [x] 4.2 Crear `SpotCardComprarComponent` en `shared/` — extiende la card de alquiler añadiendo precio (o "Consultar precio")
- [x] 4.3 Crear `GaleriaComponent` en `shared/` — muestra la foto principal de la plaza o imagen placeholder si no hay foto
- [x] 4.4 Crear `FiltrosListadoComponent` en `shared/` — selects de tipo de vehículo y planta; emite cambios como query params de URL

## 5. Listados de plazas

- [x] 5.1 Crear `AlquilerListadoComponent` en `public/catalog/alquiler/` — consume `GET /api/v1/spots?estado=DISPONIBLE`, aplica filtros de URL, renderiza `SpotCardAlquilerComponent` por plaza, muestra mensaje vacío si no hay resultados
- [x] 5.2 Crear `ComprarListadoComponent` en `public/catalog/comprar/` — consume `GET /api/v1/spots?estado=EN_VENTA`, aplica filtros de URL, renderiza `SpotCardComprarComponent` por plaza
- [x] 5.3 Establecer título SEO y metaetiquetas `og:title` / `og:description` en cada componente de listado usando el servicio `Meta` de Angular

## 6. Fichas de detalle

- [x] 6.1 Crear `AlquilerFichaComponent` en `public/catalog/alquiler/` — consume `GET /api/v1/spots/{id}`, layout con galería + características + formulario placeholder
- [x] 6.2 Crear `ComprarFichaComponent` en `public/catalog/comprar/` — consume `GET /api/v1/spots/{id}` y `GET /api/v1/spots/{id}/anuncio-venta` para obtener el `anuncioId`, layout con galería + características + formulario `ContactoInteresCompra`
- [x] 6.3 Implementar formulario de `ContactoInteresCompra` en `ComprarFichaComponent`: campos `nombre`, `email`, `telefono`, `mensaje`; `POST /api/v1/anuncios-venta/{anuncioId}/contactos`; mensaje de éxito tras envío; mensaje de error en caso de fallo
- [x] 6.4 Añadir manejo de plaza no encontrada (HTTP 404) en ambas fichas: redirigir o mostrar error con enlace a listado
- [x] 6.5 Establecer `<title>`, `og:title`, `og:description` y `og:image` en ambas fichas usando datos de la plaza

## 7. Página Aparcar ahora placeholder

- [x] 7.1 Crear `AparcarAhoraComponent` en `public/aparcar-ahora/` con mensaje placeholder "Próximamente — Aparcar ahora"

## 8. Verificación

- [x] 8.1 Verificar que `GET /api/v1/parkings/current` devuelve datos correctos en local
- [x] 8.2 Verificar que el header oculta "Aparcar ahora" cuando FLEX no está activo en el parking de seed
- [x] 8.3 Verificar que el listado de alquiler muestra plazas y los filtros funcionan
- [x] 8.4 Verificar que el listado de compra muestra precio o "Consultar precio" correctamente
- [x] 8.5 Verificar que el formulario de interés de compra envía correctamente y muestra el mensaje de confirmación
