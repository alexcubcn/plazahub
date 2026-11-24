## Purpose

Tests unitarios del dominio .NET que verifican la máquina de estados de `PagoAlquiler`, las reglas de `Turno`, la validez de `PasswordResetToken` y las validaciones de `VisitaGarita`, sin dependencias de base de datos ni infraestructura.

## Requirements

### Requirement: Tests unitarios de la máquina de estados de PagoAlquiler (EFECTIVO)
El proyecto `ParkingHub.Tests.Unit` SHALL incluir tests que verifiquen las transiciones válidas e inválidas del flujo EFECTIVO de `PagoAlquiler` sin dependencias de base de datos ni infraestructura.

#### Scenario: Transición válida PENDIENTE → EN_GARITA
- **WHEN** se intenta transicionar un pago EFECTIVO de PENDIENTE a EN_GARITA
- **THEN** la entidad acepta la transición sin lanzar excepción

#### Scenario: Transición válida EN_GARITA → ENTREGADO_PROPIETARIO
- **WHEN** se intenta transicionar un pago EFECTIVO de EN_GARITA a ENTREGADO_PROPIETARIO
- **THEN** la entidad acepta la transición y FechaPago queda registrada

#### Scenario: Transición inválida saltar estado
- **WHEN** se intenta transicionar un pago EFECTIVO de PENDIENTE a ENTREGADO_PROPIETARIO directamente
- **THEN** la entidad lanza una excepción de dominio indicando transición no permitida

### Requirement: Tests unitarios de la máquina de estados de PagoAlquiler (BIZUM)
El proyecto SHALL incluir tests para las transiciones del flujo BIZUM_PROPIETARIO y BIZUM_PARKING.

#### Scenario: Transición válida PENDIENTE → NOTIFICADO_POR_INQUILINO
- **WHEN** se intenta transicionar un pago BIZUM de PENDIENTE a NOTIFICADO_POR_INQUILINO
- **THEN** la entidad acepta la transición

#### Scenario: Transición válida NOTIFICADO_POR_INQUILINO → CONFIRMADO
- **WHEN** se intenta transicionar un pago BIZUM de NOTIFICADO_POR_INQUILINO a CONFIRMADO
- **THEN** la entidad acepta la transición y FechaPago queda registrada

#### Scenario: Estado EN_GARITA inválido para método BIZUM
- **WHEN** se intenta aplicar EN_GARITA a un pago con método BIZUM_PROPIETARIO o BIZUM_PARKING
- **THEN** la entidad lanza una excepción de dominio

### Requirement: Tests unitarios de la entidad Turno
El proyecto SHALL verificar las reglas de apertura y cierre de `Turno`.

#### Scenario: Turno no puede cerrarse si ya está cerrado
- **WHEN** se intenta cerrar un Turno que ya tiene Estado = CERRADO
- **THEN** la entidad lanza una excepción de dominio

#### Scenario: Cálculo correcto de EfectivoEnCajaCierre
- **WHEN** se cierra un Turno con EfectivoCobrado = 350 y EfectivoEntregadoPropietarios = 200
- **THEN** EfectivoEnCajaCierre es exactamente 150

### Requirement: Tests unitarios de PasswordResetToken
El proyecto SHALL verificar las propiedades derivadas `IsValid`, `IsExpired` e `IsUsed` de la entidad `PasswordResetToken`.

#### Scenario: Token recién creado es válido
- **WHEN** se crea un PasswordResetToken con ExpiresAt = UtcNow + 1h y UsedAt = null
- **THEN** IsValid es true, IsExpired es false, IsUsed es false

#### Scenario: Token expirado no es válido
- **WHEN** ExpiresAt < UtcNow
- **THEN** IsExpired es true e IsValid es false

#### Scenario: Token usado no es válido
- **WHEN** UsedAt tiene valor
- **THEN** IsUsed es true e IsValid es false

### Requirement: Tests unitarios de VisitaGarita
El proyecto SHALL verificar las reglas de validación de fecha en `VisitaGarita`.

#### Scenario: Visita en fecha futura es válida
- **WHEN** la fecha de la FranjaGarita asociada es posterior a hoy
- **THEN** la validación de fecha no lanza excepción

#### Scenario: Visita en fecha pasada no es válida
- **WHEN** la fecha de la FranjaGarita asociada ya pasó
- **THEN** la validación lanza una excepción de dominio indicando fecha inválida
