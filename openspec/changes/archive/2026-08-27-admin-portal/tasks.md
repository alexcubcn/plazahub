# Tasks: admin-portal

## 1. Shell y routing

- [x] 1.1 Reescribir `admin-shell.ts` con `MatSidenav` responsive (BreakpointObserver side/over), navItems completos (Dashboard, Plazas, Propietarios, Contratos, Pagos, Solicitudes, Gestores, Turnos, Comunicados, Incidencias, Configuración), botón de logout
- [x] 1.2 Ampliar `admin.routes.ts` con todas las nuevas rutas lazy-loaded (preservar ruta dashboard existente)

## 2. Servicio del admin

- [x] 2.1 Crear `admin/services/admin.service.ts` con métodos: `getParkingActual()`, `getPropietarios()`, `invitarPropietario(email, nombre)`, `eliminarPropietario(id)`, `getContratos(filtros?)`, `crearContrato(req)`, `actualizarEstadoContrato(id, estado)`, `getConfiguracionTurnos()`, `actualizarConfiguracionTurnos(req)`, `invitarGestor(email, nombre)`

## 3. Sección Plazas

- [x] 3.1 Crear `admin/plazas/plazas.component.ts` (`PlazasAdminComponent`): tabla de plazas con columnas número, estado, propietario, delegada_a_gestor, contrato activo; dropdown inline para cambiar estado; toggle inline para delegación; filtros por estado

## 4. Sección Propietarios

- [x] 4.1 Crear `admin/propietarios/propietarios.component.ts` (`PropietariosAdminComponent`): listado de propietarios; formulario inline para invitar nuevo propietario (email, nombre); botón "Dar de baja" con confirmación

## 5. Sección Contratos

- [x] 5.1 Crear `admin/contratos/contratos.component.ts` (`ContratosAdminComponent`): listado de contratos con filtros por estado; botón "Finalizar" con confirmación para contratos activos

## 6. Sección Pagos

- [x] 6.1 Crear `admin/pagos/pagos.component.ts` (`PagosAdminComponent`): listado de pagos con filtros por estado y periodo; botón actualizar estado inline; descargar recibo PDF para pagos confirmados; `MatSnackBar` para feedback

## 7. Sección Solicitudes

- [x] 7.1 Crear `admin/solicitudes/solicitudes.component.ts` (`SolicitudesAdminComponent`): listado de solicitudes pendientes; aprobar/rechazar con mismo patrón que gestor

## 8. Sección Gestores

- [x] 8.1 Crear `admin/gestores/gestores.component.ts` (`GestoresAdminComponent`): formulario para invitar nuevo gestor (email, nombre completo); envía `POST /api/v1/invitations` con rol GESTOR; `MatSnackBar` de confirmación

## 9. Sección Turnos

- [x] 9.1 Crear `admin/turnos/turnos.component.ts` (`TurnosAdminComponent`): historial de turnos cerrados con resumen económico (mismo display que HistorialTurnosComponent del gestor); formulario editable de ConfiguracionTurnos (num_turnos, horarios)

## 10. Sección Comunicados

- [x] 10.1 Crear `admin/comunicados/comunicados.component.ts` (`ComunicadosAdminComponent`): listado de comunicados publicados; formulario de nuevo comunicado (título, tipo, destinatarios, cuerpo); `POST /api/v1/comunicados`

## 11. Sección Incidencias

- [x] 11.1 Crear `admin/incidencias/incidencias.component.ts` (`IncidenciasAdminComponent`): listado de incidencias con filtros por estado y urgencia; dropdown inline para cambiar estado; ordenación por urgencia y fecha

## 12. Sección Configuración

- [x] 12.1 Crear `admin/configuracion/configuracion.component.ts` (`ConfiguracionAdminComponent`): datos del parking (nombre, slug, plan) leídos de `GET /api/v1/parkings/current`; chips/badges de módulos premium activos (FLEX, BARRERAS, REPORTING_AVANZADO) en modo read-only; nota "La activación de módulos la realiza el Super Admin"

## 13. Verificación

- [x] 13.1 Añadir usuario admin de seed `admin1@example.com` / `Admin123!` vinculado al parking barcelona en `DatabaseSeeder.cs` (si no existe ya un admin de seed)
- [x] 13.2 Levantar entorno dev (`./scripts/dev-up.sh`), hacer login como admin, navegar por todas las secciones y verificar en browser que funcionan correctamente
