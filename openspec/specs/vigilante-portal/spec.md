# Spec: vigilante-portal

## Purpose

Portal Angular del rol VIGILANTE. Expone las funciones de vigilancia del parking: gestión del turno de vigilancia, creación y consulta de incidencias de seguridad, consulta de visitas de garita en modo lectura y visualización de comunicados del parking.

## Requirements

### Requirement: Portal Angular /vigilante/* con sidenav propio
El sistema SHALL exponer una ruta raíz `/vigilante` protegida por el rol `VIGILANTE` con un shell Angular (`VigilanteShellComponent`) que incluya sidenav lateral con 4 ítems de navegación: **Turno** (`/vigilante/turno`), **Incidencias** (`/vigilante/incidencias`), **Visitas garita** (`/vigilante/garita`), **Comunicados** (`/vigilante/comunicados`). El sidenav SHALL incluir botón de cerrar sesión.

#### Scenario: VIGILANTE accede al portal
- **WHEN** un usuario con rol `VIGILANTE` navega a `/vigilante`
- **THEN** el sistema SHALL mostrar el shell con sidenav y redirigir a `/vigilante/turno`

#### Scenario: Otro rol no puede acceder al portal VIGILANTE
- **WHEN** un usuario con rol `INQUILINO` o `PROPIETARIO` navega a `/vigilante`
- **THEN** el sistema SHALL redirigir al login

### Requirement: Página de turno en el portal VIGILANTE
La ruta `/vigilante/turno` SHALL mostrar el estado del turno activo si existe (hora de apertura, duración transcurrida) o un botón "Iniciar turno de vigilancia" si no hay turno activo. Si hay turno activo propio SHALL mostrar botón "Cerrar turno" con campo de nota opcional.

#### Scenario: Sin turno activo
- **WHEN** el VIGILANTE carga `/vigilante/turno` y no hay turno activo en el parking
- **THEN** el sistema SHALL mostrar el botón "Iniciar turno de vigilancia"

#### Scenario: Con turno activo propio
- **WHEN** el VIGILANTE carga `/vigilante/turno` y existe un turno ACTIVO con su `GestorId`
- **THEN** el sistema SHALL mostrar hora de apertura, duración transcurrida y botón "Cerrar turno"

#### Scenario: Cierre de turno sin campos financieros
- **WHEN** el VIGILANTE pulsa "Cerrar turno" (con nota opcional) y confirma
- **THEN** el sistema SHALL llamar a `PATCH /api/v1/turnos/{id}/cierre` con importes a cero y mostrar confirmación de cierre

### Requirement: Página de incidencias en el portal VIGILANTE
La ruta `/vigilante/incidencias` SHALL mostrar el listado de incidencias del parking (todas, no solo las propias) con posibilidad de crear nueva incidencia. Al crear, el formulario SHALL incluir: título (requerido), descripción, categoría (con opción `SEGURIDAD` disponible), urgencia (BAJA|MEDIA|ALTA|URGENTE), zona (campo texto opcional, visible solo cuando categoría = `SEGURIDAD`). La edición de estado (EN_PROGRESO, RESUELTA, CERRADA) queda reservada a ADMIN y GESTOR.

#### Scenario: VIGILANTE crea incidencia de seguridad con zona
- **WHEN** el VIGILANTE rellena el formulario con categoría SEGURIDAD, urgencia ALTA y zona "Planta -2"
- **THEN** el sistema SHALL llamar a `POST /api/v1/incidencias` con los datos y mostrar confirmación

#### Scenario: Campo zona visible solo con categoría SEGURIDAD
- **WHEN** el VIGILANTE selecciona una categoría distinta de SEGURIDAD
- **THEN** el campo zona SHALL estar oculto en el formulario

#### Scenario: VIGILANTE no puede cambiar estado de incidencia
- **WHEN** el VIGILANTE visualiza el detalle de una incidencia
- **THEN** los controles de cambio de estado SHALL estar ocultos o deshabilitados

### Requirement: Página de visitas garita en el portal VIGILANTE (solo lectura)
La ruta `/vigilante/garita` SHALL mostrar las visitas de garita programadas para hoy (equivalente a la tab "Visitas de hoy" del portal Gestor) en modo lectura: nombre del inquilino, franja horaria y nota. No SHALL mostrar controles de edición ni gestión de disponibilidad del calendario.

#### Scenario: VIGILANTE ve visitas del día
- **WHEN** el VIGILANTE carga `/vigilante/garita`
- **THEN** el sistema SHALL mostrar la lista de visitas con estado PROGRAMADA para la fecha actual

#### Scenario: Sin visitas programadas hoy
- **WHEN** no hay visitas PROGRAMADA para hoy
- **THEN** el sistema SHALL mostrar mensaje "No hay visitas programadas para hoy"

### Requirement: Página de comunicados en el portal VIGILANTE (solo lectura)
La ruta `/vigilante/comunicados` SHALL mostrar el listado de comunicados del parking en modo lectura, equivalente al listado que ve el INQUILINO. No SHALL permitir crear ni editar comunicados.

#### Scenario: VIGILANTE ve comunicados del parking
- **WHEN** el VIGILANTE carga `/vigilante/comunicados`
- **THEN** el sistema SHALL mostrar los comunicados del parking ordenados por fecha descendente
