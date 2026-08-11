## Context

PlazaHub es un proyecto nuevo sin código existente. Este change establece la estructura completa del proyecto: solución .NET 9 como modular monolith, proyecto Angular, infraestructura de base de datos con EF Core + PostgreSQL, servicios transversales (email, logging) y entorno de desarrollo local con Docker. Es la única pieza que no tiene dependencias previas y de la que dependen todos los demás changes.

## Goals / Non-Goals

**Goals:**
- Crear la solución .NET con proyectos organizados por dominio
- Configurar EF Core con PostgreSQL y pipeline de migraciones
- Exponer una API REST con Swagger, versionado y middleware de errores
- Integrar SendGrid como servicio de email con abstracción testeable
- Crear el proyecto Angular con shell de rutas y Angular Material
- Docker Compose para PostgreSQL en local
- Pipeline CI básico compatible con Coolify

**Non-Goals:**
- Ninguna entidad de dominio de negocio (Parking, Usuario, Plaza) — eso es Change 2+
- Autenticación o autorización — Change 2
- Lógica de negocio de ningún módulo
- Configuración de dominios o SSL en producción

## Decisions

### 1. Estructura de la solución .NET — Modular Monolith por dominio

```
PlazaHub.sln
├── src/
│   ├── PlazaHub.Api/              # ASP.NET Core Web API — punto de entrada, controllers, middleware
│   ├── PlazaHub.Domain/           # Entidades, enums, interfaces de repositorio, domain events
│   ├── PlazaHub.Application/      # Casos de uso, DTOs, interfaces de servicios, validaciones
│   ├── PlazaHub.Infrastructure/   # EF Core, repositorios, SendGrid, servicios externos
│   └── PlazaHub.SharedKernel/     # Result<T>, BaseEntity, AuditableEntity, tipos compartidos
└── tests/
    ├── PlazaHub.UnitTests/
    └── PlazaHub.IntegrationTests/
```

**Por qué esta estructura sobre Clean Architecture clásica:** mantiene la separación de responsabilidades sin sobre-ingeniería prematura. Los módulos de dominio son carpetas dentro de cada proyecto (ej: `Domain/Parking/`, `Domain/Community/`), no proyectos separados. Esto facilita refactorizar a microservicios en el futuro si fuera necesario, sin el overhead de N proyectos desde el inicio.

**Alternativa descartada:** un proyecto por módulo de negocio — añade complejidad de referencias y builds sin beneficio tangible en esta fase.

### 2. EF Core Code First con migrations versionadas

- `PlazaHub.Infrastructure` contiene el `AppDbContext` con todos los `DbSet<T>`
- Migrations en `PlazaHub.Infrastructure/Persistence/Migrations/`
- `AppDbContext` hereda de `IdentityDbContext` (preparado para Change 2)
- Seeding inicial: datos mínimos de sistema (enums, configuración base)
- Comando estándar: `dotnet ef migrations add <name> --project Infrastructure --startup-project Api`

**Por qué Code First sobre Database First:** el modelo de dominio es la fuente de verdad. Las migraciones son versionables en git y reproducibles en cualquier entorno.

### 3. Respuestas de API estandarizadas con Result<T>

Todas las respuestas del API siguen el mismo envelope:

```json
{
  "success": true,
  "data": { },
  "error": null
}
```

`Result<T>` en `SharedKernel` encapsula éxito/error sin lanzar excepciones para flujos de negocio. El middleware global de errores captura excepciones no controladas y las convierte al mismo formato.

**Por qué:** consistencia para el cliente Angular. Evita que el frontend gestione múltiples formatos de error.

### 4. Versionado de API por ruta

Prefijo `/api/v1/` en todos los controllers. Implementado con `Asp.Versioning` NuGet package.

**Por qué por ruta y no por header:** más visible en Swagger, más fácil de probar manualmente, compatible con caches HTTP estándar.

### 5. IEmailService con implementación SendGrid + implementación null para tests

```csharp
public interface IEmailService
{
    Task SendAsync(EmailMessage message, CancellationToken ct = default);
    Task SendBulkAsync(IEnumerable<EmailMessage> messages, CancellationToken ct = default);
}
```

`SendGridEmailService` implementa contra el SDK oficial. `NullEmailService` para entornos de test. La cola de envíos masivos se implementa en Change 12 (community-communications); aquí solo se establece la abstracción y envío directo.

### 6. Logging con Serilog

Serilog con sinks: Console (desarrollo) y File (producción). Formato JSON en producción para compatibilidad con herramientas de observabilidad futuras. Configurado desde `appsettings.json`.

### 7. Angular — proyecto standalone con lazy loading por portal

```
plazahub-web/
├── src/app/
│   ├── core/           # Guards vacíos, interceptors HTTP, modelos base
│   ├── shared/         # Componentes compartidos, Angular Material setup
│   ├── public/         # Módulo lazy: / y /plazas y /aparcar-ahora
│   ├── auth/           # Módulo lazy: /auth/login, /auth/invite/:token
│   ├── propietario/    # Módulo lazy: /propietario/*
│   ├── inquilino/      # Módulo lazy: /inquilino/*
│   ├── gestor/         # Módulo lazy: /gestor/*
│   ├── admin/          # Módulo lazy: /admin/*
│   └── superadmin/     # Módulo lazy: /superadmin/*
```

Cada portal es un módulo lazy con un `layout` shell propio. Los guards (`AuthGuard`, `RoleGuard`, `FeatureGuard`) se crean vacíos y se implementan en Change 2.

**Por qué lazy loading desde el inicio:** el bundle inicial es solo el shell. Cada portal descarga su código cuando el usuario navega a él. Con 5 portales distintos, esto es crítico para rendimiento.

### 8. Docker Compose para desarrollo local

```yaml
services:
  postgres:
    image: postgres:16-alpine
    environment:
      POSTGRES_DB: plazahub_dev
      POSTGRES_USER: plazahub
      POSTGRES_PASSWORD: plazahub_dev
    ports:
      - "5432:5432"
```

Un único `docker-compose.yml` en la raíz del repositorio. El developer ejecuta `docker compose up -d` y tiene PostgreSQL listo. No requiere PostgreSQL instalado localmente.

### 9. Estructura del repositorio

Monorepo con backend .NET y frontend Angular en el mismo repositorio:

```
/
├── src/                    # Proyectos .NET
├── tests/                  # Tests .NET
├── plazahub-web/           # Proyecto Angular
├── docker-compose.yml
├── .github/workflows/      # CI
└── PlazaHub.sln
```

**Por qué monorepo:** en esta fase simplifica el CI, el versionado conjunto y la navegación del código. Si el equipo crece se puede separar.

## Risks / Trade-offs

- **Modular monolith vs microservicios desde el inicio** → El monolith acelera el desarrollo inicial. Si PlazaHub escala a 50+ parkings con equipos separados, se extrae cada módulo. La separación por dominio en carpetas lo facilita.
- **AppDbContext único** → Con muchas entidades puede crecer. Mitigación: separar en `AppDbContext` (dominio) e `IdentityDbContext` si el tamaño lo justifica en el futuro.
- **Angular standalone components vs NgModules** → Se usa la API de standalone components (Angular 17+) que es el estándar actual. Menos boilerplate, mejor tree-shaking.
- **SendGrid sin cola en este change** → Los envíos masivos (comunicados a 180 propietarios) no tienen cola todavía. Mitigación: el método `SendBulkAsync` en la interfaz está preparado; la implementación con cola llega en Change 12.

## Migration Plan

Este change es greenfield — no hay migración de datos existentes. El orden de ejecución para un entorno nuevo:

1. `docker compose up -d` — levanta PostgreSQL local
2. `dotnet ef database update` — aplica migrations iniciales (schema vacío base)
3. `dotnet run --project src/PlazaHub.Api` — API disponible en `https://localhost:5001`
4. `cd plazahub-web && ng serve` — Angular en `http://localhost:4200`

## Open Questions

- Ninguna — este change no tiene dependencias de decisiones externas pendientes.
