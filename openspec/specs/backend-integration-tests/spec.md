## Purpose

Tests de integración del backend .NET usando `WebApplicationFactory<Program>` con Testcontainers para un contenedor PostgreSQL efímero. Cubren los módulos Auth, Turnos, Pagos, Garita e Incidencias.

## Requirements

### Requirement: Infraestructura de tests de integración con WebApplicationFactory y Testcontainers
El proyecto `ParkingHub.Tests.Integration` SHALL configurar una `WebApplicationFactory<Program>` que levante la API completa con un contenedor PostgreSQL efímero (Testcontainers.PostgreSql), aplique las migraciones EF Core y ejecute un seed de datos mínimo antes de los tests.

#### Scenario: Suite de integración arranca sin configuración manual
- **WHEN** se ejecuta `dotnet test` en un entorno con Docker disponible
- **THEN** Testcontainers levanta el contenedor PostgreSQL, aplica migraciones y ejecuta todos los tests de integración sin intervención del desarrollador

#### Scenario: Seed contiene todos los roles necesarios
- **WHEN** el seed se ejecuta antes de los tests
- **THEN** existen en la base de datos: 1 parking de test, 1 ADMIN, 1 GESTOR, 1 PROPIETARIO, 1 INQUILINO, 1 VIGILANTE, 1 plaza alquilada, 1 contrato activo

### Requirement: Tests de integración del módulo Auth
El proyecto SHALL incluir tests de integración para los 4 endpoints de autenticación.

#### Scenario: Login con credenciales válidas
- **WHEN** POST /api/v1/auth/login con email y contraseña correctos del seed
- **THEN** responde HTTP 200 con access_token no vacío

#### Scenario: Login con credenciales inválidas
- **WHEN** POST /api/v1/auth/login con contraseña incorrecta
- **THEN** responde HTTP 401

#### Scenario: Forgot-password con email existente
- **WHEN** POST /api/v1/auth/forgot-password con email del seed
- **THEN** responde HTTP 200 con mensaje genérico (nunca 404)

#### Scenario: Forgot-password con email inexistente
- **WHEN** POST /api/v1/auth/forgot-password con email no registrado
- **THEN** responde HTTP 200 con el mismo mensaje genérico

#### Scenario: Reset-password con token válido
- **WHEN** se genera un PasswordResetToken en la BD y se llama POST /api/v1/auth/reset-password con él
- **THEN** responde HTTP 200 y el token queda marcado como usado

#### Scenario: Change-password autenticado con contraseña correcta
- **WHEN** usuario autenticado llama POST /api/v1/auth/change-password con currentPassword correcta
- **THEN** responde HTTP 200

### Requirement: Tests de integración del módulo Turnos
El proyecto SHALL incluir tests de integración para los endpoints de gestión de turnos.

#### Scenario: Apertura de turno exitosa
- **WHEN** GESTOR autenticado llama POST /api/v1/turnos y no hay turno activo
- **THEN** responde HTTP 201 con el turno creado

#### Scenario: Doble apertura rechazada
- **WHEN** ya hay un turno ACTIVO y se llama POST /api/v1/turnos de nuevo
- **THEN** responde HTTP 422

#### Scenario: Cierre de turno con cuadre de caja
- **WHEN** GESTOR llama PATCH /api/v1/turnos/{id}/cierre con EfectivoCobrado y EfectivoEntregadoPropietarios
- **THEN** responde HTTP 200 y el turno queda en estado CERRADO

#### Scenario: INQUILINO no puede abrir turno
- **WHEN** INQUILINO autenticado llama POST /api/v1/turnos
- **THEN** responde HTTP 403

### Requirement: Tests de integración del módulo Pagos
El proyecto SHALL incluir tests de integración para los endpoints de pagos.

#### Scenario: Creación de pago por GESTOR en plaza delegada
- **WHEN** GESTOR llama POST /api/v1/pagos con contratoId activo
- **THEN** responde HTTP 201 con el pago en estado PENDIENTE

#### Scenario: Transición EFECTIVO a EN_GARITA
- **WHEN** GESTOR llama PATCH /api/v1/pagos/{id}/estado con estado=EN_GARITA sobre pago EFECTIVO PENDIENTE
- **THEN** responde HTTP 200 y el estado cambia a EN_GARITA

#### Scenario: INQUILINO no puede ver pagos de otro inquilino
- **WHEN** INQUILINO A llama GET /api/v1/pagos/{id} sobre un pago de INQUILINO B
- **THEN** responde HTTP 404

### Requirement: Tests de integración del módulo Garita
El proyecto SHALL incluir tests de integración para los endpoints de disponibilidad y visitas de garita.

#### Scenario: Admin crea día de disponibilidad
- **WHEN** ADMIN llama POST /api/v1/garita/dias con fecha futura y array de franjas válido
- **THEN** responde HTTP 201 con el día creado

#### Scenario: Fecha duplicada rechazada
- **WHEN** ADMIN intenta crear un segundo DiaGarita para la misma fecha
- **THEN** responde HTTP 409

#### Scenario: Inquilino marca visita en franja disponible
- **WHEN** INQUILINO llama POST /api/v1/garita/visitas con una franja dentro del límite de antelación
- **THEN** responde HTTP 201 con la visita en estado PROGRAMADA

#### Scenario: Inquilino cancela su visita
- **WHEN** INQUILINO llama DELETE /api/v1/garita/visitas/{id} sobre una visita propia futura
- **THEN** responde HTTP 204

### Requirement: Tests de integración del módulo Incidencias
El proyecto SHALL incluir tests de integración para los endpoints de incidencias.

#### Scenario: INQUILINO crea incidencia
- **WHEN** INQUILINO autenticado llama POST /api/v1/incidencias con título, descripción y categoría válidos
- **THEN** responde HTTP 201 con la incidencia creada

#### Scenario: ADMIN lista todas las incidencias del parking
- **WHEN** ADMIN llama GET /api/v1/incidencias
- **THEN** responde HTTP 200 con todas las incidencias del parking

#### Scenario: INQUILINO solo ve sus propias incidencias
- **WHEN** INQUILINO llama GET /api/v1/incidencias
- **THEN** responde HTTP 200 con solo las incidencias creadas por ese inquilino
