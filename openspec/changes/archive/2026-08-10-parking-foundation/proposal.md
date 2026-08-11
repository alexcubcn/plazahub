## Why

PlazaHub no tiene ninguna estructura de proyecto. Antes de construir cualquier funcionalidad de dominio es necesario establecer los cimientos: la solución .NET organizada como modular monolith, la conectividad con PostgreSQL mediante EF Core, la infraestructura de API con Swagger, y los servicios transversales de email (SendGrid) y logging. Este change habilita todos los changes posteriores.

## What Changes

- Nueva solución .NET 9 con estructura de proyectos organizada por dominio (modular monolith)
- Configuración de Entity Framework Core (Code First) con PostgreSQL vía Npgsql
- Pipeline de migraciones de base de datos
- API REST con ASP.NET Core Web API, versionado `/api/v1/`, middleware de errores global, CORS
- Documentación automática de API con Swagger/OpenAPI
- Integración de SendGrid como servicio de email con abstracción `IEmailService`
- Configuración de logging estructurado
- Proyecto Angular inicial con Angular Material y estructura de rutas base
- Docker Compose para desarrollo local (PostgreSQL)
- Pipeline CI/CD básico para Coolify (Hetzner)

## Capabilities

### New Capabilities

- `dotnet-solution`: Estructura de la solución .NET — proyectos, dependencias entre capas, convenciones de nombrado y organización por módulos de dominio
- `database-infrastructure`: Configuración de EF Core, DbContext, migrations, connection string, seeding inicial
- `api-infrastructure`: ASP.NET Core Web API con Swagger, versionado, CORS, middleware global de errores y respuestas estandarizadas
- `email-infrastructure`: Abstracción `IEmailService` sobre SendGrid SDK con soporte de cola para envíos masivos
- `angular-shell`: Proyecto Angular con Angular Material, estructura de rutas base por rol, guards vacíos y layout shell

### Modified Capabilities

## Impact

- Crea la estructura de directorios y proyectos que todos los changes posteriores usarán
- Define las convenciones de código que se aplicarán en toda la plataforma
- No afecta sistemas externos existentes (proyecto nuevo desde cero)
- Dependencias nuevas: `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `SendGrid`, `Swashbuckle.AspNetCore`, `Serilog`
