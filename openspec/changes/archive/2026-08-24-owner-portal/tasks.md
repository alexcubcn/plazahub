## 1. Shell y routing

- [x] 1.1 Ampliar `propietario-shell.ts` con layout `MatSidenav` + `MatToolbar`: sidebar con enlaces a todas las secciones, `BreakpointObserver` para modo over/side, entrada FLEX condicional con `FeatureService`
- [x] 1.2 Rellenar `propietario.routes.ts` con rutas hijas lazy-loaded: `dashboard`, `plazas`, `contratos`, `pagos`, `comunicados`, `reuniones`, `documentos`, `directorio`, `incidencias`, `sugerencias`, redirect `'' → dashboard`
- [x] 1.3 Actualizar `app.routes.ts` para añadir `loadChildren` a la ruta `/propietario` apuntando a `propietario.routes.ts`

## 2. Servicios Angular

- [x] 2.1 Crear `propietario/services/propietario-api.service.ts`: `getMisPlazas()`, `setDelegacion(plazaId, delegada)`
- [x] 2.2 Crear `propietario/services/contratos.service.ts`: `getMisContratos()`, `getContrato(id)`
- [x] 2.3 Crear `propietario/services/pagos.service.ts`: `getPagosAlquiler()`, `getPagosComunidad()`, `descargarRecibo(pagoId)`
- [x] 2.4 Crear `propietario/services/comunidad.service.ts`: `getComunicados()`, `getComunicado(id)`, `marcarLeido(id)`, `getReuniones()`, `confirmarAsistencia(reunionId, estado)`, `getDocumentos()`, `descargarDocumento(id, nombre)`, `getDirectorio()`
- [x] 2.5 Crear `propietario/services/incidencias-portal.service.ts`: `getMisIncidencias(filtros?)`, `getIncidencia(id)`, `crearIncidencia(req)`, `getMisSugerencias()`, `crearSugerencia(req)`

## 3. Dashboard

- [x] 3.1 Crear `propietario/dashboard/dashboard.component.ts`: tarjetas de resumen (plazas, contratos activos, pagos pendientes, comunicados no leídos), llama a los servicios en paralelo con `forkJoin`, estado vacío con mensaje contextual

## 4. Mis plazas

- [x] 4.1 Crear `propietario/plazas/plazas.component.ts`: listado de plazas con `StatusBadgeComponent`, toggle de delegación, estado vacío

## 5. Mis contratos

- [x] 5.1 Crear `propietario/contratos/contratos.component.ts`: listado agrupado por estado (ACTIVO primero), con datos de inquilino y fechas
- [x] 5.2 Crear `propietario/contratos/contrato-detalle.component.ts`: detalle de contrato con información completa y estado de pagos

## 6. Mis pagos

- [x] 6.1 Crear `propietario/pagos/pagos.component.ts`: lista unificada de pagos de alquiler + cuotas de comunidad, ordenada por fecha, con badge de estado y botón de descarga de recibo para pagos confirmados

## 7. Comunicados

- [x] 7.1 Crear `propietario/comunicados/comunicados.component.ts`: listado con badge leído/no leído, ordenado por fecha
- [x] 7.2 Crear `propietario/comunicados/comunicado-detalle.component.ts`: detalle que llama a `marcarLeido()` en `ngOnInit`, renderiza cuerpo HTML con `[innerHTML]`

## 8. Reuniones

- [x] 8.1 Crear `propietario/reuniones/reuniones.component.ts`: listado con fecha, lugar, modalidad y badge de asistencia (PENDIENTE/CONFIRMADA/RECHAZADA), botones de confirmar/rechazar

## 9. Documentos

- [x] 9.1 Crear `propietario/documentos/documentos.component.ts`: listado con tipo, nombre y botón de descarga que invoca `descargarDocumento()`

## 10. Directorio de contactos

- [x] 10.1 Crear `propietario/directorio/directorio.component.ts`: listado de contactos activos ordenados por `orden`, con nombre, teléfono (enlace `tel:`), categoría y descripción opcional

## 11. Incidencias

- [x] 11.1 Crear `propietario/incidencias/incidencias.component.ts`: listado de incidencias propias con filtro por estado, badge de urgencia y estado
- [x] 11.2 Crear `propietario/incidencias/nueva-incidencia.component.ts`: formulario reactivo (título, descripción, categoría, urgencia) con validación y confirmación tras envío

## 12. Quejas y sugerencias

- [x] 12.1 Crear `propietario/sugerencias/sugerencias.component.ts`: listado de quejas/sugerencias propias con estado
- [x] 12.2 Crear `propietario/sugerencias/nueva-sugerencia.component.ts`: formulario con selector tipo (QUEJA/SUGERENCIA), textarea de contenido y checkbox anónimo

## 13. Verificación

- [x] 13.1 Ejecutar `ng build` y confirmar que compila sin errores
- [ ] 13.2 Arrancar `dev-up` y verificar manualmente en browser: login como propietario, navegación entre secciones, dashboard con datos, crear incidencia, confirmar asistencia a reunión
