## 1. Backend — Cambio AdminId → AdminEmail en creación de parking

- [x] 1.1 Modificar `CreateParkingRequest` en `ParkingDtos.cs` para reemplazar `AdminId` por `AdminEmail` (string)
- [x] 1.2 Modificar `ParkingsController.CreateParking`: crear parking con `AdminId = null`, crear `InvitacionRegistro` con `rolDestino = ADMIN` y enviar email de invitación vía SendGrid
- [x] 1.3 Actualizar `ParkingResponse` añadiendo los campos `AdminEmail: string?` y `AdminInvitacionPendiente: bool`
- [x] 1.4 Modificar `ParkingsController.GetParkings` para computar `AdminEmail` e `AdminInvitacionPendiente` por cada parking (join con `InvitacionesRegistro` y `AspNetUsers`)

## 2. Backend — Actualizar AdminId al aceptar invitación ADMIN

- [x] 2.1 Modificar `InvitationsController.AcceptInvitation` (o el servicio que gestiona el accept): cuando `rolDestino = ADMIN`, actualizar `parking.AdminId` con el `userId` recién asignado

## 3. Angular — Scaffold del portal superadmin

- [x] 3.1 Crear `SuperAdminService` (`plazahub-web/src/app/superadmin/superadmin.service.ts`) con métodos: `getParkings()`, `createParking(body)`, `activarModulo(parkingId, modulo)`, `desactivarModulo(parkingId, modulo)`
- [x] 3.2 Crear shell `SuperAdminShellComponent` con `MatSidenav` (side/over según breakpoint), ítems de navegación Dashboard y Parkings, y outlet `<router-outlet>`
- [x] 3.3 Añadir ruta lazy-loaded `/superadmin` en `app.routes.ts` con guard `SUPER_ADMIN` (reutilizando el `roleGuard` existente), con redirección a `/superadmin/dashboard`

## 4. Angular — Dashboard de plataforma

- [x] 4.1 Crear `DashboardSuperadminComponent` (`plazahub-web/src/app/superadmin/dashboard/`): obtener la lista de parkings desde `SuperAdminService.getParkings()` y calcular KPIs localmente (total parkings, activos, invitaciones pendientes, total módulos activos)
- [x] 4.2 Mostrar los KPIs como `MatCard` con icono y número grande

## 5. Angular — Listado de parkings y módulos

- [x] 5.1 Crear `ParkingsSuperadminComponent` (`plazahub-web/src/app/superadmin/parkings/`) con tabla/listado de parkings: slug, plan, estado admin (badge "Activo" / "Invitación pendiente"), email del admin y chips de módulos activos
- [x] 5.2 Añadir `MatSlideToggle` por módulo (FLEX, BARRERAS, REPORTING_AVANZADO) en cada fila de parking; llamar a `activarModulo` o `desactivarModulo` al cambiar el toggle
- [x] 5.3 Añadir botón "Nuevo parking" que abre el formulario de creación (misma página, expansión o dialog)

## 6. Angular — Formulario de creación de parking

- [x] 6.1 Crear `CrearParkingComponent` (inline en `ParkingsSuperadminComponent` o como `MatDialog`): campos slug, adminEmail, plan (selector ESTANDAR/PREMIUM), dominioCustom (opcional)
- [x] 6.2 Al enviar, llamar a `SuperAdminService.createParking()` y refrescar el listado; mostrar snackbar de éxito con mención al email de invitación enviado
- [x] 6.3 Gestionar el error HTTP 422 de slug duplicado mostrando el mensaje de error junto al campo slug

## 7. Verificación en navegador

- [x] 7.1 Arrancar servicios con `dev-up` y verificar en browser que `/superadmin` redirige al login para roles no SUPER_ADMIN
- [x] 7.2 Autenticarse como `superadmin@parkinghub.com` / `SuperAdmin123!`, navegar a `/superadmin/dashboard` y confirmar que los KPIs se muestran
- [x] 7.3 En `/superadmin/parkings`, verificar el listado de parkings con estado de admin y módulos
- [x] 7.4 Crear un nuevo parking de prueba (slug único, adminEmail válido) y confirmar que aparece en el listado con "Invitación pendiente"
- [x] 7.5 Activar y desactivar un módulo premium via toggle y confirmar el cambio visual inmediato
