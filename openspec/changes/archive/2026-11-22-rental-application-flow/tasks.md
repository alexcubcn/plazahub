# Tasks: rental-application-flow

## 1. Backend — Fix URL de invitación

- [x] 1.1 Añadir `"Frontend:BaseUrl": "https://aparkio.com"` en `src/ParkingHub.Api/appsettings.json`
- [x] 1.2 Añadir `"Frontend:BaseUrl": "http://localhost:4200"` en `src/ParkingHub.Api/appsettings.Development.json`

## 2. Angular — Formulario público en ficha de alquiler

- [x] 2.1 En `alquiler-ficha.component.ts`: sustituir el `mat-card` placeholder "Próximamente" por un formulario reactivo con campos nombre, email, teléfono (requeridos) y mensaje (opcional) usando el mismo patrón visual que `comprar-ficha.component.ts`
- [x] 2.2 Añadir lógica de envío: `POST /api/v1/spots/{id}/solicitudes-alquiler`, estado `enviado` que muestra confirmación, estado `enviando` que deshabilita el botón, y manejo de error con mensaje en el formulario

## 3. Angular — Portal Propietario: sección Solicitudes

- [x] 3.1 Crear `plazahub-web/src/app/propietario/solicitudes/solicitudes.component.ts` con el mismo patrón que `SolicitudesAdminComponent`: listado de solicitudes PENDIENTE con acciones Aprobar / Rechazar usando `HttpClient` directo
- [x] 3.2 Registrar la ruta `solicitudes` en `propietario.routes.ts`
- [x] 3.3 Añadir entrada "Solicitudes" (icon: `assignment`, route: `solicitudes`) en el array `navItems` de `propietario-shell.ts`

## 4. Verificación en browser

- [x] 4.1 Verificar formulario público: acceder a una ficha de alquiler y enviar una solicitud; confirmar que aparece el estado de éxito
- [x] 4.2 Verificar portal Admin: entrar como ADMIN y confirmar que "Solicitudes" en el sidenav muestra la solicitud recién enviada con botones Aprobar/Rechazar funcionales
- [x] 4.3 Verificar portal Propietario: entrar como PROPIETARIO y confirmar que "Solicitudes" aparece en el sidenav y muestra sus solicitudes pendientes
- [x] 4.4 Verificar portal Gestor: entrar como GESTOR y confirmar que "Solicitudes" muestra solo solicitudes de plazas delegadas
