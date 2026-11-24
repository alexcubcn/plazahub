# Capability: garita-availability

## Purpose

Gestión de la disponibilidad de la garita: Admin y Gestor configuran los días y franjas horarias en que la garita está abierta para recibir pagos en efectivo, con notificaciones automáticas a Gestores cuando el calendario cambia.

## Requirements

### Requirement: Admin y Gestor pueden abrir días de disponibilidad en garita
El sistema SHALL permitir a usuarios con rol ADMIN o GESTOR crear días de disponibilidad (`DiaGarita`) para su parking, añadiendo una o más franjas horarias (`FranjaGarita`) por día (ej: mañana 09:00–13:00, tarde 16:00–20:00).

#### Scenario: Crear día con franjas
- **WHEN** Admin o Gestor envía POST `/api/v1/garita/dias` con una fecha y array de franjas (hora_inicio, hora_fin)
- **THEN** el sistema crea el `DiaGarita` y sus `FranjaGarita` asociadas, devuelve 201 con los datos creados

#### Scenario: Fecha duplicada
- **WHEN** Admin o Gestor intenta crear un `DiaGarita` para una fecha que ya existe en el mismo parking
- **THEN** el sistema devuelve 409 Conflict

#### Scenario: Franja con hora_fin <= hora_inicio
- **WHEN** Admin o Gestor envía una franja donde hora_fin es igual o anterior a hora_inicio
- **THEN** el sistema devuelve 422 Unprocessable Entity

### Requirement: Admin y Gestor pueden modificar y eliminar días de disponibilidad
El sistema SHALL permitir actualizar las franjas de un `DiaGarita` existente y eliminar días completos.

#### Scenario: Actualizar franjas de un día
- **WHEN** Admin o Gestor envía PUT `/api/v1/garita/dias/{id}` con el nuevo array de franjas
- **THEN** el sistema reemplaza todas las franjas del día y devuelve 200

#### Scenario: Eliminar un día
- **WHEN** Admin o Gestor envía DELETE `/api/v1/garita/dias/{id}`
- **THEN** el sistema elimina el `DiaGarita` y todas sus `FranjaGarita`; las `VisitaGarita` referenciadas pasan a estado CANCELADA

#### Scenario: Día ya pasado
- **WHEN** Admin o Gestor intenta modificar o eliminar un `DiaGarita` cuya fecha ya pasó
- **THEN** el sistema devuelve 422 Unprocessable Entity

### Requirement: Notificación al Gestor cuando Admin modifica el calendario
El sistema SHALL enviar un email a todos los Gestores del parking cuando un Admin crea, modifica o elimina un `DiaGarita`.

#### Scenario: Admin crea día
- **WHEN** un usuario con rol ADMIN crea un nuevo `DiaGarita`
- **THEN** el sistema envía un email a todos los Gestores del parking informando de la nueva disponibilidad (fecha y franjas)

#### Scenario: Admin elimina día
- **WHEN** un usuario con rol ADMIN elimina un `DiaGarita`
- **THEN** el sistema envía un email a todos los Gestores del parking informando de la cancelación

#### Scenario: Gestor modifica el calendario
- **WHEN** un usuario con rol GESTOR crea, modifica o elimina un `DiaGarita`
- **THEN** el sistema NO envía email (el gestor ya sabe lo que ha configurado)

### Requirement: Configuración del límite de antelación por parking
El sistema SHALL almacenar en `ConfiguracionTurnos` un campo `max_dias_antelacion` (entero, días naturales desde hoy) que determina el horizonte de disponibilidad visible para el inquilino. Tanto Admin como Gestor pueden modificarlo. El sistema SHALL registrar quién hizo el último cambio y cuándo mediante los campos `max_dias_antelacion_actualizado_por_id` y `max_dias_antelacion_actualizado_en`.

#### Scenario: Valor por defecto
- **WHEN** el parking no tiene `max_dias_antelacion` configurado
- **THEN** el sistema usa 30 días como valor por defecto

#### Scenario: Admin o Gestor actualiza el límite
- **WHEN** un Admin o Gestor envía la configuración de turnos con un nuevo `max_dias_antelacion`
- **THEN** el sistema actualiza el valor, registra el userId del solicitante en `max_dias_antelacion_actualizado_por_id` y la fecha UTC en `max_dias_antelacion_actualizado_en`, y los días más allá del nuevo límite aparecerán deshabilitados para el inquilino a partir de ese momento

#### Scenario: Admin consulta quién modificó el límite
- **WHEN** Admin consulta la configuración de turnos del parking
- **THEN** la respuesta incluye `max_dias_antelacion_actualizado_por_id` y `max_dias_antelacion_actualizado_en` para saber quién realizó el último cambio y cuándo

### Requirement: Consulta de disponibilidad
El sistema SHALL exponer GET `/api/v1/garita/disponibilidad` que devuelve todos los `DiaGarita` futuros del parking con sus franjas.

#### Scenario: Inquilino consulta disponibilidad
- **WHEN** un Inquilino autenticado llama a GET `/api/v1/garita/disponibilidad`
- **THEN** el sistema devuelve los días futuros con sus franjas y el flag `habilitado` (true si la fecha está dentro de `max_dias_antelacion`, false si no)

#### Scenario: Gestor y Admin consultan disponibilidad
- **WHEN** un Gestor o Admin llama a GET `/api/v1/garita/disponibilidad`
- **THEN** el sistema devuelve todos los días futuros con sus franjas, el número de visitas programadas por franja (`num_visitas`) y los detalles de cada visita
