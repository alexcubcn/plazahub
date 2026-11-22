## 1. Dominio y migración

- [x] 1.1 Crear entidades de dominio: `DiaGarita`, `FranjaGarita`, `VisitaGarita` en `src/ParkingHub.Domain/Garita/`
- [x] 1.2 Añadir campo `MaxDiasAntelacion` (int, default 30) a la entidad `ConfiguracionTurnos`
- [x] 1.3 Añadir configuraciones EF Core para las tres entidades nuevas en `src/ParkingHub.Infrastructure/Persistence/Configurations/`
- [x] 1.4 Registrar los DbSet en `AppDbContext` (`DiaGarita`, `FranjaGarita`, `VisitaGarita`)
- [x] 1.5 Crear migración EF Core `AddGaritaCalendar` y aplicarla

## 2. Backend — API de disponibilidad (Admin/Gestor)

- [x] 2.1 Crear `GaritaService` en `src/ParkingHub.Infrastructure/Garita/` con métodos: `CrearDiaAsync`, `ActualizarFranjasAsync`, `EliminarDiaAsync`, `GetDisponibilidadAsync`
- [x] 2.2 Crear `GaritaController` en `src/ParkingHub.Api/Controllers/` con endpoints: `GET /api/v1/garita/disponibilidad`, `POST /api/v1/garita/dias`, `PUT /api/v1/garita/dias/{id}`, `DELETE /api/v1/garita/dias/{id}`
- [x] 2.3 Crear DTOs en `src/ParkingHub.Application/Contracts/GaritaDtos.cs`: `DiaGaritaDto`, `FranjaGaritaDto`, `CrearDiaGaritaRequest`, `ActualizarFranjasRequest`, `DisponibilidadGaritaDto`
- [x] 2.4 Implementar validaciones: fecha duplicada (409), hora_fin <= hora_inicio (422), día ya pasado en PUT/DELETE (422)
- [x] 2.5 Actualizar endpoint de configuración de turnos para aceptar y devolver `max_dias_antelacion`

## 3. Backend — Notificaciones al Gestor

- [x] 3.1 Implementar `NotificarGestoresCalendarioAsync` en `GaritaService`: email a Gestores cuando Admin crea/modifica/elimina un `DiaGarita`
- [x] 3.2 Implementar `NotificarGestoresVisitaAsync` en `GaritaService`: email a Gestores cuando Inquilino crea una `VisitaGarita`

## 4. Backend — API de visitas (Inquilino)

- [x] 4.1 Añadir métodos a `GaritaService`: `MarcarVisitaAsync`, `CancelarVisitaAsync`, `GetVisitasAsync`, `GetMisVisitasAsync`
- [x] 4.2 Añadir endpoints a `GaritaController`: `POST /api/v1/garita/visitas`, `DELETE /api/v1/garita/visitas/{id}`, `GET /api/v1/garita/visitas`, `GET /api/v1/garita/visitas/mis-visitas`
- [x] 4.3 Añadir DTOs: `CrearVisitaGaritaRequest`, `VisitaGaritaDto`
- [x] 4.4 Implementar validaciones: franja fuera del límite de antelación (422), fecha pasada (422), visita duplicada del mismo inquilino (409), cancelar visita ajena (403)

## 5. Backend — Integración con turno activo

- [x] 5.1 Añadir campo `SinDisponibilidadProximos7Dias` al DTO de respuesta de turno activo
- [x] 5.2 Calcular el flag en `TurnosService.GetActivoAsync`: true si no hay `DiaGarita` en los próximos 7 días para el parking

## 6. Frontend — Portal Admin: gestión del calendario

- [x] 6.1 Crear componente `GaritaCalendarioAdminComponent` en `plazahub-web/src/app/admin/garita/`
- [x] 6.2 Implementar vista de grid de días del mes (siguiente mes visible por defecto) con estado visual: sin día (gris), día habilitado (verde), día pasado (tachado)
- [x] 6.3 Implementar panel lateral/modal para añadir/editar franjas de un día seleccionado
- [x] 6.4 Implementar eliminación de días con confirmación
- [x] 6.5 Mostrar badge con número de visitas programadas en cada día del calendario
- [x] 6.6 Crear `GaritaService` en Angular (`plazahub-web/src/app/admin/services/garita.service.ts`) con métodos para llamar a los endpoints de disponibilidad y días
- [x] 6.7 Añadir ruta `/admin/garita` y enlace en el sidenav del portal Admin

## 7. Frontend — Portal Gestor: vista de visitas y calendario

- [x] 7.1 Crear componente `GaritaGestorComponent` en `plazahub-web/src/app/gestor/garita/` con dos tabs: "Visitas de hoy" y "Gestionar disponibilidad"
- [x] 7.2 Tab "Visitas de hoy": lista de `VisitaGarita` PROGRAMADA para hoy con nombre del inquilino, franja y nota; botón para ir al pago asociado si existe
- [x] 7.3 Tab "Gestionar disponibilidad": mismo grid de días que Admin con opciones de crear/editar/eliminar
- [x] 7.4 Mostrar alerta/banner de advertencia si `sin_disponibilidad_proximos_7_dias = true` en la respuesta del turno activo
- [x] 7.5 Añadir ruta `/gestor/garita` y enlace en el sidenav del portal Gestor

## 8. Frontend — Portal Inquilino: vista y marcado de visitas

- [x] 8.1 Crear componente `GaritaInquilinoComponent` en `plazahub-web/src/app/inquilino/garita/`
- [x] 8.2 Implementar grid de días disponibles: días sin `DiaGarita` en gris claro, días con `DiaGarita` dentro del límite en verde, días más allá del límite en gris deshabilitado con tooltip explicativo
- [x] 8.3 Al seleccionar un día habilitado, mostrar las franjas disponibles y botón "Marcar visita" con campo de nota opcional
- [x] 8.4 Mostrar las visitas ya marcadas por el inquilino con opción de cancelar las futuras
- [x] 8.5 Crear `GaritaInquilinoService` Angular con métodos para `disponibilidad`, `marcarVisita`, `cancelarVisita`, `misVisitas` (reutiliza `GaritaService` existente en admin/services)
- [x] 8.6 Añadir ruta `/inquilino/garita` y enlace en el sidenav del portal Inquilino

## 9. Verificación

- [ ] 9.1 Verificar en browser: Admin crea un día con dos franjas, Gestor recibe email, Inquilino ve el día disponible en el calendario
- [ ] 9.2 Verificar en browser: Inquilino marca visita en una franja, Gestor recibe email y ve la visita en "Visitas de hoy"
- [ ] 9.3 Verificar en browser: día más allá del límite de antelación aparece deshabilitado para el Inquilino
- [ ] 9.4 Verificar en browser: banner de advertencia en turno activo cuando no hay días configurados en los próximos 7 días

## 10. Correcciones y mejoras detectadas durante verificación

- [x] 10.1 **Bug — spinner atascado al editar día existente**: `guardar()` y `eliminarDia()` no llamaban a `this.guardando.set(false)` en el path de éxito; el flag quedaba a `true` y el botón mostraba el spinner en cualquier selección posterior. Corregido añadiendo `guardando.set(false)` antes de `cargar()` en ambos callbacks `next`.
- [x] 10.2 **Bug — `POST /api/v1/turnos` no calculaba el flag de disponibilidad**: al abrir un turno, el endpoint devolvía siempre `sinDisponibilidadProximos7Dias = false` porque llamaba a `MapToResponse` sin el tercer argumento. Corregido añadiendo la llamada a `garitaService.HayDisponibilidadProximos7DiasAsync` en el handler de apertura de turno, igual que en `GET /api/v1/turnos/activo`.
- [x] 10.3 **Mejora — selección de rango de días en el calendario Admin/Gestor**: la asignación de disponibilidad solo era posible día a día. Añadido modo rango: botón "Seleccionar rango" que permite marcar inicio y fin en el calendario (con resaltado visual del intervalo) y aplicar las franjas configuradas a todos los días del rango que aún no tengan disponibilidad.
- [x] 10.4 **Mejora — notificación al Gestor cuando Inquilino cancela visita**: `CancelarVisitaAsync` no enviaba email al cancelar. Añadido `NotificarGestoresCancelacionAsync` en `GaritaService` con asunto "[ParkingHub] Visita cancelada" y los datos de inquilino, fecha y franja.
- [x] 10.5 **Mejora — botón de actualizar en tab "Visitas de hoy" del Gestor**: la lista solo se cargaba en `ngOnInit` sin posibilidad de refrescar. Añadido botón con icono `refresh` en la cabecera del tab que relanza la petición al API. La lógica de carga se extrajo a `recargarVisitas()` reutilizable desde `ngOnInit` y desde el botón.
