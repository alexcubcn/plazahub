## Context

El proyecto usa .NET 9, EF Core con PostgreSQL y ASP.NET Core. No existe ningún proyecto de tests en la solución. La lógica de negocio está en `ParkingHub.Domain` y `ParkingHub.Application`; la infraestructura (EF Core, email, Identity) en `ParkingHub.Infrastructure`; los endpoints en `ParkingHub.Api`. El dominio usa entidades que encapsulan reglas de negocio (máquinas de estado, validaciones). Los tests de integración deben ejecutarse contra una base de datos PostgreSQL real para detectar problemas en las queries EF Core y en los filtros multi-tenant.

## Goals / Non-Goals

**Goals:**
- Tests unitarios de las reglas de dominio sin dependencias de infraestructura (en memoria, sin BD)
- Tests de integración de los endpoints más críticos usando `WebApplicationFactory<Program>` y PostgreSQL real
- Suite ejecutable con `dotnet test` sin configuración manual adicional (Testcontainers levanta el contenedor automáticamente)
- Seed compartido y reutilizable entre todos los tests de integración

**Non-Goals:**
- Tests de Angular / frontend (scope de un change separado)
- Cobertura del 100% de la superficie de la API — se priorizan los flujos críticos de negocio
- Tests de rendimiento o carga
- Mocking del servicio de email en integración (NullEmailService ya lo maneja)

## Decisions

### Decisión 1: Testcontainers vs. base de datos `plazahub_test` manual
**Elegido**: Testcontainers.PostgreSql  
**Alternativa descartada**: crear la base `plazahub_test` a mano en `dev-up.sh`  
**Razón**: Testcontainers levanta un contenedor PostgreSQL efímero en cada ejecución de tests, garantiza aislamiento completo y no requiere que Docker Compose esté corriendo ni configuración adicional en el entorno CI. Los tests de integración pueden ejecutarse en cualquier máquina con Docker.

### Decisión 2: Un proyecto de integración con `WebApplicationFactory<Program>`
**Elegido**: Un solo proyecto `ParkingHub.Tests.Integration` con una clase `IntegrationTestBase` que mantiene el `WebApplicationFactory` y el `HttpClient` compartidos entre tests de un mismo módulo.  
**Alternativa descartada**: Factory separada por módulo  
**Razón**: Reutilizar la misma instancia del servidor de test entre tests del mismo módulo reduce el tiempo de ejecución (levantar `WebApplicationFactory` es costoso).

### Decisión 3: Autenticación en tests de integración
**Elegido**: Generar un JWT válido dentro del test invocando primero `POST /api/v1/auth/login` con credenciales del seed, o bien añadir un helper `GetTokenAsync(rol)` que haga el login y devuelva el token.  
**Alternativa descartada**: Reemplazar el middleware de autenticación con un stub  
**Razón**: Usar el flujo real de login valida también la autenticación end-to-end. Si falla, el problema es evidente. Un stub oculta posibles regresiones en el middleware JWT.

### Decisión 4: Estructura del seed de integración
**Elegido**: Un `IntegrationSeed` estático que crea, en cada test run: 1 parking de test, 1 usuario ADMIN, 1 GESTOR, 1 PROPIETARIO, 1 INQUILINO, 1 VIGILANTE, 1 plaza, 1 contrato activo. Se ejecuta con `EF Core ApplyMigrationsAsync` antes de los tests.  
**Razón**: El seed mínimo cubre todos los roles sin duplicar lógica. Se limpia la base entre tests con `Database.EnsureDeletedAsync` + `EnsureCreatedAsync` o por transacción.

### Decisión 5: Librería de aserciones
**Elegido**: `FluentAssertions` para todos los tests  
**Razón**: Mejora la legibilidad de los mensajes de error y hace los tests más expresivos. La curva de aprendizaje es baja.

## Risks / Trade-offs

- **[Riesgo] Testcontainers requiere Docker en la máquina del desarrollador** → Mitigation: documentar en README que `docker` debe estar disponible; en CI (GitHub Actions) Docker viene de serie.
- **[Riesgo] Los tests de integración son lentos al levantar el contenedor** → Mitigation: `ICollectionFixture` de xUnit para compartir el contenedor entre toda la colección de tests de integración, no solo por clase.
- **[Trade-off] Solo se cubren los flujos críticos, no todos los endpoints** → El incremento de cobertura futuro puede hacerse change a change según el acuerdo de memoria.

## Migration Plan

1. Crear proyectos .NET y añadirlos a la solución
2. Configurar Testcontainers y `WebApplicationFactory` en `IntegrationTestBase`
3. Escribir seed compartido
4. Implementar tests unitarios de dominio (sin BD)
5. Implementar tests de integración módulo a módulo
6. Verificar `dotnet test` limpio
