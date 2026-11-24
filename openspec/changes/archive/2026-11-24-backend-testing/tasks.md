## 1. Configuración de proyectos de test

- [x] 1.1 Crear proyecto xUnit `ParkingHub.Tests.Unit` en `src/ParkingHub.Tests.Unit/`: `dotnet new xunit -n ParkingHub.Tests.Unit -o src/ParkingHub.Tests.Unit`; añadir paquetes `FluentAssertions` y `coverlet.collector`; añadir referencia de proyecto a `ParkingHub.Domain`
- [x] 1.2 Crear proyecto xUnit `ParkingHub.Tests.Integration` en `src/ParkingHub.Tests.Integration/`: añadir paquetes `FluentAssertions`, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers.PostgreSql`; añadir referencias a `ParkingHub.Api` y `ParkingHub.Infrastructure`
- [x] 1.3 Añadir ambos proyectos a la solución: `dotnet sln add src/ParkingHub.Tests.Unit/ParkingHub.Tests.Unit.csproj` y `dotnet sln add src/ParkingHub.Tests.Integration/ParkingHub.Tests.Integration.csproj`
- [x] 1.4 Verificar que `dotnet build` compila la solución completa sin errores con los nuevos proyectos

## 2. Infraestructura de tests de integración

- [x] 2.1 Crear `IntegrationTestBase.cs` en `src/ParkingHub.Tests.Integration/Infrastructure/`: clase base con `PostgreSqlContainer` de Testcontainers, `WebApplicationFactory<Program>` que sobreescribe la connection string, `HttpClient` compartido y métodos `InitializeAsync`/`DisposeAsync` para el ciclo de vida del contenedor
- [x] 2.2 Crear `IntegrationSeed.cs` en `src/ParkingHub.Tests.Integration/Infrastructure/`: método estático `SeedAsync(IServiceProvider)` que crea 1 parking de test (`slug = "test"`), 1 ADMIN, 1 GESTOR, 1 PROPIETARIO, 1 INQUILINO, 1 VIGILANTE con contraseñas conocidas, 1 plaza alquilada, 1 contrato activo
- [x] 2.3 Crear `AuthHelper.cs` en `src/ParkingHub.Tests.Integration/Infrastructure/`: método `GetTokenAsync(HttpClient, string email, string password)` que hace POST `/api/v1/auth/login` y devuelve el `access_token`; atajos `GetAdminTokenAsync()`, `GetGestorTokenAsync()`, `GetPropietarioTokenAsync()`, `GetInquilinoTokenAsync()`
- [x] 2.4 Configurar `ICollectionFixture<IntegrationTestBase>` con `[CollectionDefinition("Integration")]` para compartir el contenedor entre toda la suite de integración

## 3. Tests unitarios — PagoAlquiler

- [x] 3.1 Crear `PagoAlquilerEstadosTests.cs` en `src/ParkingHub.Tests.Unit/Domain/`: test `Efectivo_Transicion_Pendiente_A_EnGarita_Debe_Ser_Valida` que crea un PagoAlquiler EFECTIVO y verifica la transición
- [x] 3.2 Añadir test `Efectivo_Transicion_EnGarita_A_EntregadoPropietario_Registra_FechaPago`: verifica que FechaPago no es null tras la transición
- [x] 3.3 Añadir test `Efectivo_Saltar_Estado_Debe_Lanzar_Excepcion`: transición directa PENDIENTE → ENTREGADO_PROPIETARIO debe lanzar excepción de dominio
- [x] 3.4 Añadir tests para flujo BIZUM: `Bizum_Transicion_Pendiente_A_Notificado`, `Bizum_Transicion_Notificado_A_Confirmado_Registra_FechaPago`, `Bizum_Estado_EnGarita_Debe_Lanzar_Excepcion`

## 4. Tests unitarios — Turno y PasswordResetToken

- [x] 4.1 Crear `TurnoTests.cs` en `src/ParkingHub.Tests.Unit/Domain/`: test `Cerrar_Turno_Ya_Cerrado_Debe_Lanzar_Excepcion`
- [x] 4.2 Añadir test `CierreTurno_Calcula_EfectivoEnCaja_Correctamente`: EfectivoCobrado=350, EfectivoEntregado=200 → EfectivoEnCajaCierre=150
- [x] 4.3 Crear `PasswordResetTokenTests.cs` en `src/ParkingHub.Tests.Unit/Domain/`: tests `Token_Recien_Creado_Es_Valido`, `Token_Expirado_No_Es_Valido`, `Token_Usado_No_Es_Valido`

## 5. Tests unitarios — VisitaGarita

- [x] 5.1 Crear `VisitaGaritaTests.cs` en `src/ParkingHub.Tests.Unit/Domain/`: test `Visita_Con_Fecha_Pasada_No_Es_Valida` que verifica la regla de fecha
- [x] 5.2 Añadir test `Visita_Con_Fecha_Futura_Es_Valida`

## 6. Tests de integración — Auth

- [x] 6.1 Crear `AuthTests.cs` en `src/ParkingHub.Tests.Integration/Modules/`: test `Login_Con_Credenciales_Validas_Devuelve_200_Con_Token`
- [x] 6.2 Añadir test `Login_Con_Contrasena_Incorrecta_Devuelve_401`
- [x] 6.3 Añadir tests `ForgotPassword_Con_Email_Existente_Devuelve_200`, `ForgotPassword_Con_Email_Inexistente_Devuelve_200` (mismo response en ambos)
- [x] 6.4 Añadir test `ResetPassword_Con_Token_Valido_Devuelve_200_Y_Marca_Token_Usado`: crea token directamente en BD, llama al endpoint, verifica UsedAt != null
- [x] 6.5 Añadir test `ChangePassword_Autenticado_Con_Contrasena_Correcta_Devuelve_200`

## 7. Tests de integración — Turnos

- [x] 7.1 Crear `TurnosTests.cs` en `src/ParkingHub.Tests.Integration/Modules/`: test `Gestor_Puede_Abrir_Turno_Devuelve_201`
- [x] 7.2 Añadir test `Doble_Apertura_Devuelve_422`
- [x] 7.3 Añadir test `Gestor_Puede_Cerrar_Turno_Con_Cuadre_Devuelve_200`
- [x] 7.4 Añadir test `Inquilino_No_Puede_Abrir_Turno_Devuelve_403`

## 8. Tests de integración — Pagos

- [x] 8.1 Crear `PagosTests.cs` en `src/ParkingHub.Tests.Integration/Modules/`: test `Gestor_Crea_Pago_En_Plaza_Delegada_Devuelve_201`
- [x] 8.2 Añadir test `Pago_Efectivo_Transicion_A_EnGarita_Devuelve_200`
- [x] 8.3 Añadir test `Inquilino_No_Puede_Ver_Pago_Ajeno_Devuelve_404`

## 9. Tests de integración — Garita

- [x] 9.1 Crear `GaritaTests.cs` en `src/ParkingHub.Tests.Integration/Modules/`: test `Admin_Crea_Dia_Con_Franjas_Devuelve_201`
- [x] 9.2 Añadir test `Fecha_Duplicada_Devuelve_409`
- [x] 9.3 Añadir test `Inquilino_Marca_Visita_En_Franja_Disponible_Devuelve_201`
- [x] 9.4 Añadir test `Inquilino_Cancela_Su_Visita_Devuelve_204`

## 10. Tests de integración — Incidencias

- [x] 10.1 Crear `IncidenciasTests.cs` en `src/ParkingHub.Tests.Integration/Modules/`: test `Inquilino_Crea_Incidencia_Devuelve_201`
- [x] 10.2 Añadir test `Admin_Lista_Todas_Las_Incidencias_Del_Parking_Devuelve_200`
- [x] 10.3 Añadir test `Inquilino_Solo_Ve_Sus_Propias_Incidencias`

## 11. Verificación

- [x] 11.1 Ejecutar `dotnet test` desde la raíz: todos los tests pasan (verde), 0 errores, 0 warnings en test runner
- [x] 11.2 Verificar que los tests de integración se ejecutan correctamente con Docker disponible (Testcontainers levanta el contenedor y lo destruye al finalizar)
