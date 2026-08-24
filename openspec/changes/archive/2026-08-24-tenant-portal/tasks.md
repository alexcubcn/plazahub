## 1. Backend — endpoint mi-contrato e inquilino de prueba

- [x] 1.1 Crear `src/PlazaHub.Api/Controllers/InquilinoController.cs` con `GET /api/v1/inquilino/mi-contrato`: busca `ContratoAlquiler` activo donde `InquilinoUserId == userId`, devuelve DTO con id, plazaNumero, planta, propietarioNombre, fechaInicio, fechaFin, importeMensual, metodoPago, estado; 404 si no existe
- [x] 1.2 Añadir usuario INQUILINO de prueba en `DatabaseSeeder.cs`: `inquilino1@example.com` / `Inquilino123!` con rol `INQUILINO` y `ParkingId = parking.Id`; vincular al contrato activo de la plaza A-04 (la única `ALQUILADA` del seed)

## 2. Shell y routing Angular

- [x] 2.1 Reescribir `plazahub-web/src/app/inquilino/inquilino-shell.ts` con layout `MatSidenav` + `MatToolbar`: sidebar con enlaces a todas las secciones, `BreakpointObserver` para modo over/side, botón de logout
- [x] 2.2 Crear `plazahub-web/src/app/inquilino/inquilino.routes.ts` con rutas lazy-loaded: `dashboard`, `contrato`, `pagos`, `comunicados`, `comunicados/:id`, `reuniones`, `documentos`, `directorio`, `incidencias`, `incidencias/nueva`, `sugerencias`, `sugerencias/nueva`, redirect `'' → dashboard`
- [x] 2.3 Actualizar `app.routes.ts`: añadir `loadChildren` a la ruta `/inquilino` apuntando a `inquilino.routes.ts`

## 3. Servicio Angular del inquilino

- [x] 3.1 Crear `plazahub-web/src/app/inquilino/services/inquilino.service.ts`: `getMiContrato()`, `getPagosAlquiler()`, `getPagosComunidad()`, `notificarPagoBizum(id)`, `descargarRecibo(id, nombre)`

## 4. Dashboard

- [x] 4.1 Crear `inquilino/dashboard/dashboard.component.ts`: tarjetas de resumen — contrato activo (plaza + importe), próximo pago pendiente, comunicados no leídos; `forkJoin` para cargar en paralelo; estado vacío si sin contrato

## 5. Mi contrato

- [x] 5.1 Crear `inquilino/contrato/contrato.component.ts`: detalle completo del contrato activo (plaza, planta, propietario, fechas, importe, método de pago); estado vacío si 404

## 6. Mis pagos

- [x] 6.1 Crear `inquilino/pagos/pagos.component.ts`: lista unificada pagos alquiler + comunidad, ordenada por fecha; badge de estado coloreado; botón "He realizado el pago" para pagos TRANSFERENCIA/PENDIENTE; botón de descarga de recibo para pagos confirmados

## 7. Comunicados

- [x] 7.1 Crear `inquilino/comunicados/comunicados.component.ts`: listado con badge leído/no leído (reutiliza lógica de `owner-portal`)
- [x] 7.2 Crear `inquilino/comunicados/comunicado-detalle.component.ts`: detalle que llama a `marcarLeido()` en `ngOnInit`

## 8. Reuniones

- [x] 8.1 Crear `inquilino/reuniones/reuniones.component.ts`: listado con badge RSVP y botones confirmar/rechazar

## 9. Documentos

- [x] 9.1 Crear `inquilino/documentos/documentos.component.ts`: listado con botón de descarga

## 10. Directorio

- [x] 10.1 Crear `inquilino/directorio/directorio.component.ts`: grid de contactos del parking con búsqueda por nombre

## 11. Incidencias

- [x] 11.1 Crear `inquilino/incidencias/incidencias.component.ts`: listado de incidencias propias con badge de urgencia y estado
- [x] 11.2 Crear `inquilino/incidencias/nueva-incidencia.component.ts`: formulario reactivo (título, descripción, categoría, urgencia)

## 12. Quejas y sugerencias

- [x] 12.1 Crear `inquilino/sugerencias/sugerencias.component.ts`: listado propio con estado
- [x] 12.2 Crear `inquilino/sugerencias/nueva-sugerencia.component.ts`: formulario con tipo QUEJA/SUGERENCIA y checkbox anónimo

## 13. Verificación

- [x] 13.1 Ejecutar `ng build` y confirmar que compila sin errores
- [x] 13.2 Arrancar `dev-up` y verificar manualmente en browser: login como inquilino, ver contrato, notificar pago Bizum, crear incidencia
