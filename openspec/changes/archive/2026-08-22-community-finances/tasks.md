## 1. Dominio — Entidades y constantes

- [x] 1.1 Crear `src/PlazaHub.Domain/Community/ConceptoComunidad.cs`: campos `Id` (Guid), `ParkingId`, `Titulo` (string max 200), `Descripcion` (string? max 1000), `Tipo` (string — CUOTA_PERIODICA|DERRAMA), `Periodicidad` (string? — MENSUAL|TRIMESTRAL|ANUAL), `Importe` (decimal), `FechaInicio` (DateTime UTC), `FechaFin` (DateTime? UTC), `Estado` (string — ACTIVO|INACTIVO). Añadir clases estáticas `TipoConcepto` y `PeriodicidadConcepto` con constantes.
- [x] 1.2 Crear `src/PlazaHub.Domain/Community/PagoComunidad.cs`: campos `Id` (Guid), `ParkingId`, `ConceptoId` (Guid, FK), `PropietarioId` (Guid, FK a `PropietarioProfile`), `Periodo` (string? "YYYY-MM" para cuotas, null para derramas), `Importe` (decimal), `Estado` (string — PENDIENTE|PAGADA|MOROSO), `FechaVencimiento` (DateTime UTC), `FechaPago` (DateTime? UTC). Añadir clase estática `EstadoPagoComunidad` con constantes. Navegaciones a `ConceptoComunidad` y `PropietarioProfile`.
- [x] 1.3 Crear `src/PlazaHub.Domain/Community/ConfiguracionComunidad.cs`: campos `Id` (Guid), `ParkingId`, `DiasGraciaMoroso` (int, default 5), `IbanComunidad` (string? max 34). Navegación a `Parking`.

## 2. Infraestructura — Configuración EF Core

- [x] 2.1 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/ConceptoComunidadConfiguration.cs`: tabla `ConceptosComunidad`, precision(18,2) para `Importe`, MaxLength en strings, índice `IX_ConceptosComunidad_ParkingId`, FK a `Parking` (Cascade).
- [x] 2.2 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/PagoComunidadConfiguration.cs`: tabla `PagosComunidad`, precision(18,2), índice `IX_PagosComunidad_ParkingId`, índice único `UX_PagosComunidad_Concepto_Propietario_Periodo` sobre `(ConceptoId, PropietarioId, Periodo)` con filtro `WHERE Periodo IS NOT NULL`, índice único adicional `UX_PagosComunidad_Concepto_Propietario_Sin_Periodo` sobre `(ConceptoId, PropietarioId)` con filtro `WHERE Periodo IS NULL`, FK a `ConceptoComunidad` (Restrict), FK a `PropietarioProfile` (Restrict).
- [x] 2.3 Crear `src/PlazaHub.Infrastructure/Persistence/Configurations/ConfiguracionComunidadConfiguration.cs`: tabla `ConfiguracionComunidad`, índice único `UX_ConfiguracionComunidad_ParkingId` (1:1 con Parking), FK a `Parking` (Cascade).
- [x] 2.4 Añadir `DbSet<ConceptoComunidad>`, `DbSet<PagoComunidad>`, `DbSet<ConfiguracionComunidad>` a `AppDbContext`.
- [x] 2.5 Crear y aplicar migración EF Core `AddCommunityFinances`.
- [x] 2.6 Actualizar `DatabaseSeeder` para crear `ConfiguracionComunidad` con `DiasGraciaMoroso = 5` e `IbanComunidad = null` al seed del parking "barcelona" si no existe aún.

## 3. Contratos de aplicación — DTOs

- [x] 3.1 Crear `src/PlazaHub.Application/Contracts/ComunidadDtos.cs` con: `CrearConceptoRequest` (Titulo, Tipo, Importe, FechaInicio, Descripcion?, Periodicidad?, FechaFin?), `ConceptoComunidadResponse` (todos los campos + conteo de pagos generados), `PagoComunidadResponse` (todos los campos + NombrePropietario + TituloConcepto), `ActualizarEstadoPagoComunidadRequest` (Estado), `ConfiguracionComunidadResponse` (DiasGraciaMoroso, IbanComunidad), `ActualizarConfiguracionComunidadRequest` (DiasGraciaMoroso, IbanComunidad?), `MorosoResumenResponse` (PropietarioId, NombrePropietario, TotalAdeudado, Pagos: lista de PagoComunidadResponse morosos).

## 4. Servicio de dominio — Generación de pagos

- [x] 4.1 Crear `src/PlazaHub.Infrastructure/Community/ComunidadFinanzasService.cs` con métodos internos: `GenerarPagosParaConcepto(ConceptoComunidad, List<PropietarioProfile>, AppDbContext)` — crea `PagoComunidad` para todos los propietarios activos del primer periodo, calculando `FechaVencimiento` y `Periodo` según el tipo y la periodicidad. `CalcularSiguientePeriodo(string periodoActual, string periodicidad)` → string. `CalcularFechaVencimiento(DateTime fechaInicio, string? periodicidad, string tipo)` → DateTime.

## 5. BackgroundService — Generación periódica y marcado de morosos

- [x] 5.1 Crear `src/PlazaHub.Infrastructure/Community/ComunidadFinanzasBackgroundService.cs` implementando `BackgroundService`. Loop: ejecutar al arrancar + delay de 24 horas. En cada ejecución: (a) para cada concepto `CUOTA_PERIODICA ACTIVO`, detectar si el periodo actual necesita un nuevo `PagoComunidad` y crearlo si no existe; (b) marcar como `MOROSO` todos los `PagoComunidad` en `PENDIENTE` con `FechaVencimiento + DiasGraciaMoroso < UTC now`; (c) para cada nuevo `MOROSO`, encolar notificación email via `IEmailService`.
- [x] 5.2 Registrar `ComunidadFinanzasBackgroundService` con `builder.Services.AddHostedService<ComunidadFinanzasBackgroundService>()` en `Program.cs` / `ServiceCollectionExtensions`.

## 6. Notificaciones email

- [x] 6.1 Añadir método `SendMorosoNotificationAsync(string toEmail, string nombrePropietario, string tituloConcepto, decimal importe, DateTime fechaVencimiento)` al servicio de email existente (`IEmailService` / `SendGridEmailService`). Template: asunto "Pago de comunidad en mora — [TituloConcepto]", cuerpo con importe, fecha de vencimiento y datos de contacto ADMIN.

## 7. Controlador — ComunidadFinanzasController

- [x] 7.1 Crear `src/PlazaHub.Api/Controllers/ComunidadFinanzasController.cs` con ruta `api/v{version:apiVersion}/comunidad`.
- [x] 7.2 Implementar `GET /comunidad/configuracion` [ADMIN,SUPER_ADMIN]: devolver `ConfiguracionComunidad` del parking.
- [x] 7.3 Implementar `PUT /comunidad/configuracion` [ADMIN,SUPER_ADMIN]: actualizar `DiasGraciaMoroso` e `IbanComunidad`, devolver HTTP 200.
- [x] 7.4 Implementar `POST /comunidad/conceptos` [ADMIN,SUPER_ADMIN]: validar campos (periodicidad requerida si CUOTA_PERIODICA), crear `ConceptoComunidad`, llamar a `ComunidadFinanzasService.GenerarPagosParaConcepto` para todos los `PropietarioProfile` activos del parking, devolver HTTP 201 con el concepto y recuento de pagos generados.
- [x] 7.5 Implementar `GET /comunidad/conceptos` [ADMIN,SUPER_ADMIN]: listar todos los conceptos del parking ordenados por `FechaInicio` DESC.
- [x] 7.6 Implementar `GET /comunidad/pagos` [Authorize]: filtrar por rol — ADMIN/SUPER_ADMIN ven todos; PROPIETARIO ve los suyos. Soportar query params `conceptoId`, `estado`, `propietarioId` (solo ADMIN). Ordenar por `FechaVencimiento` ASC.
- [x] 7.7 Implementar `PATCH /comunidad/pagos/{id}/estado` [ADMIN,SUPER_ADMIN,GESTOR]: validar que la transición es a `PAGADA` (única transición manual permitida), registrar `FechaPago = UTC now`, devolver HTTP 200.
- [x] 7.8 Implementar `GET /comunidad/morosos` [ADMIN,SUPER_ADMIN]: agrupar `PagoComunidad` en `MOROSO` por `PropietarioId`, calcular total adeudado, incluir detalle de conceptos, ordenar por total DESC.

## 8. Tests de integración

- [x] 8.1 Crear `tests/PlazaHub.IntegrationTests/Community/ComunidadFinanzasTests.cs` con escenarios: crear cuota periódica mensual genera pagos para propietarios, crear derrama genera un pago por propietario, cuota sin periodicidad devuelve 422, PROPIETARIO no puede crear conceptos (403), ADMIN confirma pago (PENDIENTE → PAGADA), transición inválida desde PAGADA devuelve 422, PROPIETARIO solo ve sus pagos, vista de morosos devuelve propietarios con deuda, actualizar configuración (DiasGraciaMoroso).
- [x] 8.2 Ejecutar `dotnet test` y verificar que todos pasan.

## 9. Verificación

- [x] 9.1 Compilar solución sin errores (`dotnet build`).
- [x] 9.2 Levantar entorno y verificar en Swagger: crear concepto cuota periódica, consultar pagos generados, marcar un pago como PAGADA, consultar morosos (ninguno inicialmente), actualizar configuración.
