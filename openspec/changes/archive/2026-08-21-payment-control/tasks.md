## 1. Dependencias y paquete NuGet

- [x] 1.1 Añadir paquete QuestPDF al proyecto `PlazaHub.Api`

## 2. Dominio — Entidad PagoAlquiler y constantes

- [x] 2.1 Crear `src/PlazaHub.Domain/Spots/PagoAlquiler.cs` con campos: Id (Guid), ParkingId, ContratoId, InquilinoId (string MaxLength 450), Periodo (string "YYYY-MM"), Monto (decimal), Metodo (string), Estado (string), FechaPago (DateTime? UTC), StripePaymentId (string? nullable), Notas (string? MaxLength 1000), navegación a ContratoAlquiler
- [x] 2.2 Añadir clase estática `MetodoPago` con constantes: Efectivo, BizumPropietario, BizumParking
- [x] 2.3 Añadir clase estática `EstadoPago` con constantes: Pendiente, EnGarita, EntregadoPropietario, NotificadoPorInquilino, Confirmado

## 3. Dominio — Campo MetodoPagoConfigurado en ContratoAlquiler

- [x] 3.1 Añadir propiedad `MetodoPagoConfigurado` (string, default `MetodoPago.Efectivo`) a la entidad `ContratoAlquiler` en `src/PlazaHub.Domain/Spots/ContratoAlquiler.cs`

## 4. Infraestructura — Configuración EF Core y migraciones

- [x] 4.1 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/PagoAlquilerConfiguration.cs`: tabla `PagosAlquiler`, decimales precision(18,2), MaxLength en strings, índice compuesto IX_PagosAlquiler_ParkingId, índice único UX_PagosAlquiler_Contrato_Periodo sobre (ContratoId, Periodo), FK a ContratoAlquiler (Restrict)
- [x] 4.2 Actualizar `ContratoAlquilerConfiguration` para incluir `MetodoPagoConfigurado` (MaxLength 20, default "EFECTIVO")
- [x] 4.3 Añadir `public DbSet<PagoAlquiler> PagosAlquiler => Set<PagoAlquiler>();` en `AppDbContext`
- [x] 4.4 Crear y aplicar migración EF Core `AddPagoAlquilerAndContratoMetodo`

## 5. Contratos de aplicación — DTOs

- [x] 5.1 Crear `src/PlazaHub.Application/Contracts/PagoAlquilerDtos.cs` con: `CrearPagoRequest` (ContratoId, Periodo, Notas?), `ActualizarEstadoPagoRequest` (Estado), `PagoAlquilerResponse` (todos los campos incluyendo NombreInquilino y NumeroPlaza para UI), `ActualizarMetodoPagoRequest` (MetodoPagoConfigurado)

## 6. Generación de PDF — Recibo

- [x] 6.1 Crear `src/PlazaHub.Infrastructure/Pdf/ReciboAlquilerDocument.cs` implementando `IDocument` de QuestPDF con: nombre parking, número plaza, nombre inquilino, período, monto, método de pago, fecha de pago, estado, referencia (Id del pago)
- [x] 6.2 Registrar QuestPDF con `QuestPDF.Settings.License = LicenseType.Community` en `Program.cs`

## 7. Controlador — PagosAlquilerController

- [x] 7.1 Crear `src/PlazaHub.Api/Controllers/PagosAlquilerController.cs` con ruta `api/v{version:apiVersion}/pagos`
- [x] 7.2 Implementar `POST /pagos` [ADMIN,SUPER_ADMIN,GESTOR,PROPIETARIO]: validar contrato activo y del parking del tenant, verificar delegación si GESTOR, verificar delegación/propiedad si PROPIETARIO, verificar unicidad (ContratoId, Periodo), heredar Metodo de `ContratoAlquiler.MetodoPagoConfigurado`, crear pago con Estado=PENDIENTE → HTTP 201
- [x] 7.3 Implementar `GET /pagos` [Authorize]: filtrar por rol (ADMIN/SA todos; PROPIETARIO plazas propias; GESTOR plazas delegadas; INQUILINO solo propios), soportar query params contratoId, estado, periodo, metodo, ordenar por periodo DESC + CreatedAt DESC
- [x] 7.4 Implementar `GET /pagos/{id}` [Authorize]: mismas restricciones de acceso por rol, HTTP 404 si sin acceso
- [x] 7.5 Implementar `PATCH /pagos/{id}/estado` [Authorize]: máquina de estados por método — EFECTIVO (PENDIENTE→EN_GARITA→ENTREGADO_PROPIETARIO, solo GESTOR/ADMIN); BIZUM_PROPIETARIO (PENDIENTE→NOTIFICADO_POR_INQUILINO por INQUILINO; NOTIFICADO→CONFIRMADO por PROPIETARIO de la plaza o ADMIN); BIZUM_PARKING (PENDIENTE→NOTIFICADO_POR_INQUILINO por INQUILINO; NOTIFICADO→CONFIRMADO por GESTOR/ADMIN); registrar FechaPago al llegar al estado terminal
- [x] 7.6 Implementar `GET /pagos/{id}/recibo` [Authorize]: verificar acceso, verificar estado ∈ {EN_GARITA, ENTREGADO_PROPIETARIO, CONFIRMADO} (si no → HTTP 422), generar PDF, devolver `File(pdfBytes, "application/pdf", $"recibo-{pago.Id:N}.pdf")`

## 8. Endpoint — Cambio de método de pago en contrato

- [x] 8.1 Implementar `PATCH /api/v1/contratos/{id}/metodo-pago` [PROPIETARIO,ADMIN,SUPER_ADMIN] en `ContratosAlquilerController` (o crear controlador si no existe): validar contrato ACTIVO del parking, verificar que PROPIETARIO es dueño de la plaza, actualizar `MetodoPagoConfigurado`, devolver HTTP 200 con el contrato actualizado

## 10. Tests de integración

- [x] 10.1 Añadir paquetes al proyecto `PlazaHub.IntegrationTests`: `Microsoft.AspNetCore.Mvc.Testing`
- [x] 10.2 Crear infraestructura de tests: `PlazaHubWebApplicationFactory`, `IntegrationTestBase` con helpers de login y creación de datos de test, `public partial class Program {}` en Program.cs
- [x] 10.3 Crear `tests/PlazaHub.IntegrationTests/Payments/PagosAlquilerTests.cs` con los escenarios de la spec: creación heredando método, duplicado 422, contrato finalizado 422, flujo completo EFECTIVO, salto de estado 422, BIZUM_PARKING rechaza EN_GARITA, BIZUM_PROPIETARIO gestor no puede confirmar, recibo en PENDIENTE 422, recibo en ENTREGADO_PROPIETARIO devuelve PDF, INQUILINO solo ve sus pagos
- [x] 10.4 Ejecutar `dotnet test` y verificar que todos pasan (13/13 passing)

## 9. Verificación

- [x] 9.1 Compilar solución sin errores (`dotnet build`)
- [x] 9.2 Levantar entorno y verificar en Swagger: crear pago (verifica herencia de método), cambiar estado siguiendo cada uno de los 3 flujos, descargar recibo PDF, cambiar método de pago en contrato y verificar que el siguiente pago hereda el nuevo método
