# Tasks: manager-interface

## 1. Shell y routing

- [x] 1.1 Reescribir `gestor-shell.ts` con `MatSidenav` responsive (BreakpointObserver side/over), navItems completos, placeholder Flex con `FeatureService`, botón de logout
- [x] 1.2 Rellenar `gestor.routes.ts` con rutas lazy-loaded para todas las secciones (dashboard, turno, turnos, plazas, cobros, solicitudes, incidencias, comunicados); redirigir `''` → `dashboard`

## 2. Servicio del gestor

- [x] 2.1 Crear `gestor/services/gestor.service.ts` con métodos: `getTurnoActivo()`, `abrirTurno()`, `cerrarTurno(id, body)`, `getHistorialTurnos()`, `getPlazasDelegadas()`, `getSolicitudesPendientes()`, `aprobarSolicitud(id)`, `rechazarSolicitud(id, motivo)`

## 3. Dashboard

- [x] 3.1 Crear `gestor/dashboard/dashboard.component.ts` (`DashboardGestorComponent`): `forkJoin` turno activo + pagos pendientes + plazas delegadas + solicitudes pendientes; KPIs con CTAs para cada sección; aviso prominente "Abrir turno" si no hay turno activo

## 4. Turno activo e historial

- [x] 4.1 Crear `gestor/turno/turno.component.ts` (`TurnoGestorComponent`): muestra turno activo con tiempo transcurrido (intervalo de 1 segundo); formulario de cierre con `EfectivoCobrado` y `EfectivoEntregadoPropietarios`, cálculo en tiempo real del saldo en caja; `MatDialog` de confirmación antes de cerrar; botón "Abrir turno" si no hay activo
- [x] 4.2 Crear `gestor/turnos/turnos.component.ts` (`HistorialTurnosComponent`): lista de turnos cerrados del gestor con fecha, duración, efectivo cobrado y saldo en caja

## 5. Plazas delegadas

- [x] 5.1 Crear `gestor/plazas/plazas.component.ts` (`PlazasDelegadasComponent`): lista de plazas con `delegada_a_gestor = true`, mostrando número de plaza, estado, propietario e inquilino activo (o "Sin inquilino" si no hay contrato)

## 6. Cobros en garita

- [x] 6.1 Crear `gestor/cobros/cobros.component.ts` (`CobrosGariteComponent`): lista de pagos pendientes/notificados de plazas delegadas; botón "Cobrado en garita" (EFECTIVO PENDIENTE → EN_GARITA); botón "Confirmar Bizum" (NOTIFICADO_POR_INQUILINO → CONFIRMADO); botón descarga recibo PDF para pagos confirmados; `MatSnackBar` para feedback

## 7. Solicitudes de alquiler

- [x] 7.1 Crear `gestor/solicitudes/solicitudes.component.ts` (`SolicitudesGestorComponent`): lista de solicitudes PENDIENTE de plazas delegadas; botón "Aprobar"; botón "Rechazar" con input de motivo (inline o dialog); actualiza lista tras cada acción

## 8. Incidencias

- [x] 8.1 Crear `gestor/incidencias/incidencias.component.ts` (`IncidenciasGestorComponent`): lista de incidencias del parking ordenadas por urgencia y fecha; enlace a formulario de nueva incidencia
- [x] 8.2 Crear `gestor/incidencias/nueva-incidencia.component.ts` (`NuevaIncidenciaGestorComponent`): formulario con tipo, urgencia, descripción; navega a `/gestor/incidencias` al guardar

## 9. Comunicados

- [x] 9.1 Crear `gestor/comunicados/comunicados.component.ts` (`ComunicadosGestorComponent`): lista de comunicados del parking, lectura única (sin acciones de edición)

## 10. Verificación

- [x] 10.1 Crear usuario gestor de prueba vía Swagger (`POST /api/v1/auth/register` o seed) con email `gestor1@example.com` / `Gestor123!`, rol GESTOR, asignado al parking barcelona
- [x] 10.2 Levantar entorno dev (`./scripts/dev-up.sh`), hacer login como gestor, navegar por todas las secciones y verificar en browser que funcionan correctamente
