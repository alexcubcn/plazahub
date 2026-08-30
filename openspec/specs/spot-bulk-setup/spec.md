# Capability: spot-bulk-setup

## Purpose

Permite al ADMIN configurar la nomenclatura de plazas del parking y generar cientos de plazas en bulk desde `/admin/configuracion`, eliminando la necesidad de crear plazas una a una durante el onboarding.

## Requirements

### Requirement: Configuración de nomenclatura de plazas

El sistema SHALL permitir al ADMIN configurar el patrón de numeración de plazas del parking mediante `PATCH /api/v1/parkings/current` con los campos opcionales `prefijoPlaza: string?` (max 10), `separadorPlaza: string?` (max 2) y `digitosPlaza: int` (0–6, default 0). La nomenclatura generada para el número N es: `(prefijo ?? "") + (separador ?? "") + N.PadLeft(digitos, '0')`. Estos campos SHALL devolverse en `GET /api/v1/parkings/current`. Si no están configurados, el número de plaza se usa tal cual (string libre).

#### Scenario: ADMIN configura nomenclatura con prefijo y padding
- **WHEN** un ADMIN llama a `PATCH /api/v1/parkings/current` con `{ prefijoPlaza: "A", separadorPlaza: "-", digitosPlaza: 3 }`
- **THEN** el sistema SHALL guardar la configuración y devolverla en `GET /api/v1/parkings/current`; el número 1 generaría "A-001"

#### Scenario: ADMIN configura nomenclatura solo numérica
- **WHEN** un ADMIN llama a `PATCH /api/v1/parkings/current` con `{ prefijoPlaza: null, separadorPlaza: null, digitosPlaza: 0 }`
- **THEN** el número 1 generaría "1", el número 300 generaría "300"

#### Scenario: Preview en tiempo real en configuración
- **WHEN** el ADMIN edita los campos de nomenclatura en `/admin/configuracion`
- **THEN** la UI SHALL mostrar un ejemplo en tiempo real del formato resultante (ej: "Ejemplo: A-001")

---

### Requirement: Previsualización de generación masiva

El sistema SHALL exponer `GET /api/v1/spots/bulk/preview?desde=<int>&hasta=<int>&planta=<int?>` [ADMIN] que devuelva sin persistir: `numerosACrear: string[]` (números del rango que no existen aún), `colisiones: string[]` (los que ya existen). El rango SHALL estar limitado a máximo 500 plazas.

#### Scenario: ADMIN previsualiza rango sin colisiones
- **GIVEN** un parking con nomenclatura "A-###" y 0 plazas existentes
- **WHEN** un ADMIN llama a `GET /api/v1/spots/bulk/preview?desde=1&hasta=50`
- **THEN** el sistema SHALL devolver `colisiones: [], numerosACrear: ["A-001"..."A-050"]`

#### Scenario: ADMIN previsualiza rango con colisiones
- **GIVEN** un parking donde ya existen "A-010" y "A-025"
- **WHEN** un ADMIN llama a `GET /api/v1/spots/bulk/preview?desde=1&hasta=50`
- **THEN** el sistema SHALL devolver `colisiones: ["A-010","A-025"], numerosACrear` con los 48 restantes

#### Scenario: Rango mayor de 500 rechazado
- **WHEN** un ADMIN llama a preview con `desde=1&hasta=600`
- **THEN** el sistema SHALL devolver HTTP 422 indicando que el rango máximo es 500 plazas

---

### Requirement: Generación masiva de plazas

El sistema SHALL exponer `POST /api/v1/spots/bulk` [ADMIN] con body `{ desde: int, hasta: int, planta: int? }` que genere en base de datos todas las plazas del rango que no existan ya. Las plazas se crean con `Estado = DISPONIBLE` y sin propietario asignado (`PropietarioId = null`). La respuesta SHALL incluir `{ creadas: int, saltadas: int }`. Las colisiones se saltan silenciosamente. El rango máximo es 500 plazas por llamada.

#### Scenario: ADMIN genera 300 plazas en onboarding
- **GIVEN** un parking vacío con nomenclatura "A-###"
- **WHEN** un ADMIN llama a `POST /api/v1/spots/bulk` con `{ desde: 1, hasta: 300 }`
- **THEN** el sistema SHALL crear 300 plazas ("A-001" a "A-300") con estado DISPONIBLE y devolver `{ creadas: 300, saltadas: 0 }`

#### Scenario: Ampliación aditiva del parking
- **GIVEN** un parking con plazas "A-001" a "A-300" ya creadas
- **WHEN** un ADMIN llama a `POST /api/v1/spots/bulk` con `{ desde: 301, hasta: 350 }`
- **THEN** el sistema SHALL crear 50 nuevas plazas y devolver `{ creadas: 50, saltadas: 0 }`

#### Scenario: Re-ejecución idempotente salta duplicados
- **GIVEN** un parking con "A-001" a "A-050" ya creadas
- **WHEN** un ADMIN llama a `POST /api/v1/spots/bulk` con `{ desde: 1, hasta: 60 }`
- **THEN** el sistema SHALL crear solo "A-051" a "A-060" y devolver `{ creadas: 10, saltadas: 50 }`

---

### Requirement: Plazas sin propietario

El sistema SHALL soportar plazas con `PropietarioId = null`. Una plaza sin propietario tiene estado DISPONIBLE y no puede tener contrato de alquiler activo. En la vista `/admin/plazas`, las plazas sin propietario SHALL mostrarse con el texto "Sin propietario" sin enlace clickable.

#### Scenario: Plaza bulk creada sin propietario
- **WHEN** una plaza se crea via `POST /api/v1/spots/bulk`
- **THEN** `PlazaParking.PropietarioId` SHALL ser null y el estado SHALL ser DISPONIBLE

#### Scenario: Vista admin muestra plazas sin propietario
- **WHEN** el ADMIN accede a `/admin/plazas` y existen plazas sin propietario
- **THEN** la tarjeta de plaza SHALL mostrar "Sin propietario" (sin enlace) en lugar del nombre del propietario

---

### Requirement: UI de setup de plazas en configuración

El sistema SHALL incluir en `/admin/configuracion`:

1. **Edición de plantas** en la tarjeta "Datos del parking": chips removibles por planta + input para añadir nuevas (soporta negativos: -1 = sótano). Guarda vía `PATCH /api/v1/parkings/current`.

2. **Nomenclatura de plazas**: formulario editable inline con prefijo, separador y dígitos mínimos. Preview en tiempo real calculado en cliente.

3. **Generador de plazas**: formulario con `desde`, `hasta`, `planta` (select con las plantas configuradas). Botón "Previsualizar" muestra chips con números a crear y banner amarillo con colisiones. Botón "Confirmar y crear" ejecuta el bulk y muestra resultado.

#### Scenario: ADMIN ve preview antes de crear
- **WHEN** el ADMIN completa el formulario con desde=1, hasta=50 y hace click en "Previsualizar"
- **THEN** la UI SHALL mostrar los números de plaza a crear y, si hay colisiones, un aviso con cuántas ya existen

#### Scenario: ADMIN confirma la creación
- **WHEN** el ADMIN hace click en "Confirmar y crear" tras previsualizar
- **THEN** la UI SHALL ejecutar el bulk y mostrar el resultado "✓ N plaza(s) creadas, M ya existían"

#### Scenario: ADMIN edita plantas
- **WHEN** el ADMIN añade o elimina una planta en "Datos del parking" y guarda
- **THEN** el selector de planta en el generador bulk SHALL reflejar las plantas actualizadas
