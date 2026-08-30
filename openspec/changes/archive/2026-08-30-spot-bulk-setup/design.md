## Context

La entidad `Parking` ya tiene `Plantas: List<int>`, `AlturaMaximaMetros` y `AnchoMaximoMetros`. No tiene ningún campo de nomenclatura. Las plazas (`PlazaParking`) tienen `NumeroPlaza: string` libre (max 20 chars), sin validación de formato. El endpoint `POST /api/v1/spots` crea plazas de una en una. No existe bulk ni preview.

La UI de `/admin/configuracion` ya tiene secciones de "Información del parking" y "Características físicas". Es el lugar natural para añadir la configuración de nomenclatura y el generador de plazas.

## Goals / Non-Goals

**Goals:**
- Configurar nomenclatura de plazas por parking: prefijo, separador y número de dígitos
- Previsualización del rango antes de crear (sin persistencia)
- Generación masiva aditiva de plazas por rango numérico, planta opcional
- El ADMIN puede ampliar el parking ejecutando el bulk varias veces sin romper plazas existentes
- Detectar y rechazar colisiones con plazas ya existentes en la respuesta, no como error global

**Non-Goals:**
- Asignación masiva de propietarios (las plazas se crean sin propietario — `DISPONIBLE`)
- Generación con nomenclatura alfabética (A, B, C... por plazas) — solo numérica con prefijo
- Borrado masivo o reorganización de numeración existente
- Importación desde Excel

## Decisions

### 1. Campos de nomenclatura en `Parking`

Tres campos opcionales añadidos a `Parking` y expuestos en `ParkingCurrentResponse`:

```
PrefijoPlaza: string?     // ej: "A", "P1", "-1" (null = sin prefijo)
SeparadorPlaza: string?   // ej: "-", "." (null = sin separador)
DigitosPlaza: int         // ej: 3 → "001", 0 → sin padding (default: 0)
```

Ejemplos de combinaciones:
| Prefijo | Sep | Dígitos | Resultado para 1 |
|---------|-----|---------|------------------|
| null    | -   | 0       | "1"              |
| null    | -   | 3       | "001"            |
| "A"     | "-" | 3       | "A-001"          |
| "P1"    | "." | 2       | "P1.01"          |
| "-1"    | "-" | 3       | "-1-001"         |

La función de formateo es: `(prefijo ?? "") + (sep ?? "") + numero.ToString().PadLeft(digitos, '0')`

Si `DigitosPlaza = 0`, se usa el número sin padding.

### 2. Endpoint de previsualización

`GET /api/v1/spots/bulk/preview?desde=1&hasta=50&planta=-1` [ADMIN]

Devuelve:
```json
{
  "numerosGenerados": ["A-001", "A-002", ...],
  "total": 50,
  "colisiones": ["A-010", "A-025"],
  "nuevas": 48
}
```

No persiste nada. Las colisiones se muestran informando al usuario cuántas ya existen — no bloquea, el bulk simplemente las saltará.

### 3. Endpoint de generación masiva

`POST /api/v1/spots/bulk` [ADMIN]

Request:
```json
{
  "desde": 1,
  "hasta": 300,
  "planta": -1
}
```

Comportamiento:
- Genera los números de plaza aplicando la nomenclatura del parking
- Para cada número, comprueba si ya existe (`NumeroPlaza` único por parking)
- Crea solo las que no existen (salto silencioso de colisiones)
- Responde con `{ creadas: N, saltadas: M, plazas: [...SpotSummaryResponse] }`
- Las plazas se crean con `Estado = DISPONIBLE`, `PropietarioId = null` (plaza sin propietario)
- Límite: máximo 500 plazas por llamada (evitar timeouts)

> **Nota sobre `PropietarioId`:** actualmente `PlazaParking.PropietarioId` es not-nullable en el dominio. Para soportar plazas sin propietario hay que hacer el campo nullable en la entidad y en EF Core configuration. Migración requerida.

### 4. UI en `/admin/configuracion`

**Edición de plantas** (añadido durante revisión — gap detectado):

La tarjeta "Datos del parking" expone edición inline de `Parking.Plantas`:
- Chips removibles por planta existente
- Input numérico + botón "Añadir" (también Enter); se ordena automáticamente
- Soporta negativos (-1 = sótano)
- Guarda vía el mismo `PATCH /api/v1/parkings/current` con el campo `plantas`

Esta edición es necesaria para que el selector de planta en el generador bulk tenga opciones.

**Nomenclatura + generador** — nueva sección "Plazas" con dos sub-secciones:

**Nomenclatura** (inline edit, igual que "Características físicas"):
- Prefijo: input text libre
- Separador: input text (1-2 chars)
- Dígitos: number input (0–6)
- Preview en vivo: "Ejemplo: A-001"

**Generador de plazas**:
- Campos: Desde (number), Hasta (number), Planta (select con las plantas configuradas)
- Botón "Previsualizar" → llama al GET preview y muestra chips con los números generados + aviso de colisiones
- Botón "Confirmar y crear" (visible solo tras previsualizar) → llama al POST bulk
- Resultado: "✓ 50 plazas creadas, 2 ya existían"

### 5. PropietarioId nullable

Para plazas sin propietario asignado:
- `PlazaParking.PropietarioId` pasa a `Guid?`
- `PlazaParking.Propietario` pasa a nav property nullable
- EF Core: `HasOne(s => s.Propietario).WithMany(...).IsRequired(false)`
- `MapToSummary` y `GetAll` adaptan las llamadas (`.Propietario?.NombreCompleto ?? "Sin propietario"`)
- Migración EF Core necesaria

## Risks / Trade-offs

- **PropietarioId nullable**: es un cambio breaking en el dominio. Todos los lugares que acceden a `s.Propietario.NombreCompleto` deben usar `?.` para evitar null refs. Revisar todos los controladores afectados.
- **Colisiones silenciosas**: el bulk salta duplicados sin error, solo informa. Alternativa sería fallar con 422 — se elige el salto silencioso porque en un re-run de bulk el comportamiento esperado es idempotente.
- **Límite de 500**: un parking excepcionalmente grande (>500 plazas por planta) necesitaría múltiples llamadas. Aceptable para MVP.
