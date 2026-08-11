# PlazaHub

Plataforma SaaS para gestión integral de comunidades de propietarios de plazas de parking.

## Requisitos

- .NET 8 SDK
- Node.js 22+
- Docker Desktop

## Setup local

### 1. Base de datos

```bash
docker compose up -d
```

PostgreSQL disponible en `localhost:5432` con credenciales:
- Base de datos: `plazahub_dev`
- Usuario: `plazahub`
- Contraseña: `plazahub_dev`

### 2. API .NET

```bash
dotnet restore
dotnet run --project src/PlazaHub.Api
```

API disponible en `http://localhost:5001`.
Swagger en `http://localhost:5001/swagger` (solo en Development).

### 3. Frontend Angular

```bash
cd plazahub-web
npm install
npx ng serve
```

Angular disponible en `http://localhost:4200`.

## Migrations EF Core

```bash
# Crear nueva migration
dotnet ef migrations add <NombreDeLaMigration> \
  --project src/PlazaHub.Infrastructure \
  --startup-project src/PlazaHub.Api \
  --output-dir Persistence/Migrations

# Aplicar migrations
dotnet ef database update \
  --project src/PlazaHub.Infrastructure \
  --startup-project src/PlazaHub.Api
```

## Variables de entorno (producción)

| Variable | Descripción |
|---|---|
| `ConnectionStrings__Default` | Cadena de conexión PostgreSQL |
| `Email__SendGridApiKey` | API Key de SendGrid |
| `Email__FromAddress` | Dirección remitente (default: noreply@plazahub.com) |
| `Cors__AllowedOrigins__0` | Origen permitido para CORS |

## Estructura del proyecto

```
PlazaHub.sln
├── src/
│   ├── PlazaHub.Api/           # ASP.NET Core Web API
│   ├── PlazaHub.Application/   # Casos de uso, interfaces, DTOs
│   ├── PlazaHub.Domain/        # Entidades y lógica de dominio
│   ├── PlazaHub.Infrastructure/# EF Core, SendGrid, repositorios
│   └── PlazaHub.SharedKernel/  # Result<T>, BaseEntity, tipos compartidos
├── tests/
│   ├── PlazaHub.UnitTests/
│   └── PlazaHub.IntegrationTests/
└── plazahub-web/               # Angular frontend
```
