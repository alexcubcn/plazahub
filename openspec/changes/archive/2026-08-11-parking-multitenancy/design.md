## Context

Change 2 ya dejó `ApplicationUser.ParkingId` como `Guid?` (null para `SUPER_ADMIN`), pero no existe ninguna entidad `Parking` real ni ningún mecanismo que resuelva a qué parking pertenece un request. El despliegue inicial es un único parking en Barcelona (350 plazas), pero la arquitectura debe soportar múltiples parkings por subdominio desde el día 1 (`barcelona.plazahub.com`), según `CLAUDE.md`. Todos los changes siguientes (4 en adelante) asumen que cada entidad de negocio se puede filtrar por `parking_id` — este change es el que hace eso posible.

## Goals / Non-Goals

**Goals:**
- Entidad `Parking` como raíz multi-tenant, con FK real desde `ApplicationUser.ParkingId`.
- Middleware que resuelve el `parking_id` del request a partir del subdominio, con una vía de trabajo razonable en local (sin subdominios reales).
- `SUPER_ADMIN` puede crear y listar parkings.
- Sistema de feature flags `ModuloParking` con guard reutilizable para endpoints premium.
- `ConfiguracionTurnos` como entidad de configuración (sin lógica operativa de turnos todavía).

**Non-Goals:**
- Filtrado automático (global query filters de EF Core) en entidades de negocio — no existen todavía entidades de negocio con `parking_id` propio; eso empieza en Change 4. Este change solo deja lista la infraestructura de resolución del tenant.
- Lógica operativa de turnos (`Turno`, `CierreTurno`, cuadre de caja) — Change 9.
- Dominios custom (`dominio_custom`) más allá de persistir el campo — activación real de dominio custom es un detalle de infraestructura de despliegue, fuera de alcance.
- Cualquier UI Angular — este change es puramente backend, consistente con lo ya specificado (`featureGuard` sigue stub hasta Change 12).

## Decisions

### 1. `Parking` como entidad en `PlazaHub.Domain.Parkings`

```csharp
public class Parking : AuditableEntity
{
    public Guid Id { get; set; }
    public string Slug { get; set; }          // subdominio, único, lowercase
    public string? DominioCustom { get; set; } // nullable, plan premium
    public string Plan { get; set; }           // ESTANDAR | PREMIUM
    public string AdminId { get; set; }        // FK a ApplicationUser
}
```

`ApplicationUser.ParkingId` pasa a tener FK real contra `Parking.Id` (`OnDelete: Restrict` — no se puede borrar un parking con usuarios asociados).

### 2. Resolución de tenant vía middleware + `ICurrentParkingContext` scoped

```csharp
public interface ICurrentParkingContext
{
    Guid? ParkingId { get; }
    string? Slug { get; }
}
```

Un `TenantResolutionMiddleware` se ejecuta pronto en el pipeline (antes de autorización, después de routing) y:
1. Lee el header `Host`, extrae el primer label antes del primer punto como `slug` (ignora `www`).
2. Busca `Parking` por `slug` (con cache en memoria de corta duración — los parkings cambian poco).
3. Si lo encuentra, puebla `ICurrentParkingContext` (implementación scoped) con `ParkingId`/`Slug` para el resto del request.
4. Si no lo encuentra: en producción responde 404 (tenant desconocido); las rutas de `SUPER_ADMIN` (que no pertenecen a ningún parking) están excluidas de esta resolución.

**Por qué middleware + servicio scoped, y no un claim del JWT:** el tenant se determina por el **subdominio del request**, no por el usuario autenticado — un mismo `SUPER_ADMIN` puede operar sobre distintos parkings navegando a distintos subdominios, y hay rutas públicas (catálogo, Change 6) sin usuario autenticado que también necesitan tenant. Meter el `parking_id` en el JWT (como ya existe la claim `parking_id` de Change 2 para usuarios normales) sigue siendo válido como verificación cruzada, pero la fuente de verdad del tenant es el Host, no el token.

**Alternativa descartada:** resolver el tenant en cada controller/servicio individualmente — repetitivo y propenso a olvidos de seguridad (fuga de datos entre tenants).

### 3. Resolución de tenant en desarrollo local (sin subdominios reales)

`localhost:5001` no tiene subdominio. En `Development`, el middleware:
1. Si el `Host` es `localhost` (con o sin puerto) o una IP, intenta leer el header opcional `X-Parking-Slug`.
2. Si el header no está presente, usa el slug del parking sembrado por defecto (`barcelona`, ver Migration Plan) — así Swagger y `scripts/dev-up.sh` siguen funcionando sin configuración adicional.
3. Este fallback SHALL estar deshabilitado (ignorado) fuera de `Development` — en producción el tenant siempre se resuelve por Host real.

**Por qué no exigir `/etc/hosts` o subdominios locales:** añade fricción a cada desarrollador/CI sin beneficio real; el header + seed por defecto cubre el caso de prueba multi-tenant (probar con `X-Parking-Slug: otro-parking`) sin tocar DNS local.

### 4. `ModuloParking` — feature flags con guard reutilizable

```csharp
public class ModuloParking : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid ParkingId { get; set; }
    public string Modulo { get; set; } // FLEX | BARRERAS | REPORTING_AVANZADO
    public bool Activo { get; set; }
}
```

`POST/DELETE /api/v1/parkings/{id}/modulos/{modulo}` (solo `SUPER_ADMIN`) activa/desactiva. Un `[RequireModulo("FLEX")]` action filter reutilizable consulta `ICurrentParkingContext.ParkingId` + `ModuloParking` y responde 403 si el módulo no está activo — este filter lo reutilizarán los endpoints de Change 12 (Flex) y futuros módulos premium.

### 5. `ConfiguracionTurnos` — solo persistencia por ahora

```csharp
public class ConfiguracionTurnos : AuditableEntity
{
    public Guid Id { get; set; }
    public Guid ParkingId { get; set; }
    public int NumTurnos { get; set; }
    public string HorariosJson { get; set; } // horarios por turno, formato libre hasta Change 9
}
```

CRUD simple bajo `ADMIN` (`GET/PUT /api/v1/parkings/{id}/configuracion-turnos`), sin ninguna lógica de negocio de turnos — eso es Change 9. `HorariosJson` se deja como columna JSON flexible en vez de una tabla normalizada de horarios, porque la forma exacta (franjas por día, N turnos) todavía no está definida y normalizar prematuramente forzaría una migración de esquema en Change 9 sin necesidad.

## Risks / Trade-offs

- **[Riesgo] DNS wildcard y SSL para subdominios en producción** (Hetzner + Coolify) no están configurados todavía → Mitigación: fuera de alcance de este change (es infraestructura de despliegue, no de aplicación); el middleware funciona igual una vez el wildcard DNS exista. Se documenta como pendiente para el change de despliegue.
- **[Riesgo] Cache del middleware desincronizada** si se activa/desactiva un módulo o se crea un parking y la cache tarda en refrescar → Mitigación: cache corta (ej. 60s) o invalidación explícita al crear/modificar `Parking`/`ModuloParking` desde el propio endpoint.
- **[Trade-off] `HorariosJson` como columna libre** en vez de tabla normalizada → más simple ahora, pero Change 9 tendrá que parsear/migrar ese JSON a una estructura real cuando se defina la lógica operativa de turnos.

## Migration Plan

1. Migración EF Core: crear tablas `Parkings`, `ModulosParking`, `ConfiguracionesTurnos`; añadir FK `AspNetUsers.ParkingId → Parkings.Id`.
2. Seed: crear el parking `barcelona` (slug `barcelona`, plan `ESTANDAR`) en `DatabaseSeeder`, y asignar el `SUPER_ADMIN` existente sigue con `ParkingId = null` (no pertenece a ningún parking).
3. Sin downtime esperado — tabla nueva + FK nullable-compatible (usuarios existentes seed ya tienen `ParkingId = null`, válido).

## Open Questions

- ¿El `slug` del parking se puede cambiar después de creado, o es inmutable? (Afecta URLs ya compartidas/indexadas por SEO en Change 6.) Propuesta por defecto: inmutable tras creación — a confirmar antes de implementar si hace falta lo contrario.
