## 1. Repositorio y solución .NET

- [x] 1.1 Crear repositorio git con `.gitignore` para .NET y Angular
- [x] 1.2 Crear solución `PlazaHub.sln` con `dotnet new sln`
- [x] 1.3 Crear proyecto `PlazaHub.SharedKernel` (classlib)
- [x] 1.4 Crear proyecto `PlazaHub.Domain` (classlib) con referencia a SharedKernel
- [x] 1.5 Crear proyecto `PlazaHub.Application` (classlib) con referencia a Domain y SharedKernel
- [x] 1.6 Crear proyecto `PlazaHub.Infrastructure` (classlib) con referencia a Application y Domain
- [x] 1.7 Crear proyecto `PlazaHub.Api` (webapi) con referencia a Application e Infrastructure
- [x] 1.8 Crear proyectos `PlazaHub.UnitTests` y `PlazaHub.IntegrationTests` (xunit)
- [x] 1.9 Añadir `.editorconfig` con convenciones de código C# en la raíz

## 2. SharedKernel — tipos base

- [x] 2.1 Implementar `BaseEntity<TId>` con `Id`, `CreatedAt`, `UpdatedAt`
- [x] 2.2 Implementar `AuditableEntity` extendiendo `BaseEntity<Guid>` con `CreatedBy` y `UpdatedBy`
- [x] 2.3 Implementar `Result` y `Result<T>` con métodos `Success()`, `Failure(string)`, `IsSuccess`, `Error`
- [x] 2.4 Implementar `PagedResult<T>` con `Items`, `TotalCount`, `Page`, `PageSize`

## 3. Infraestructura de base de datos

- [x] 3.1 Instalar paquetes NuGet: `Microsoft.EntityFrameworkCore`, `Npgsql.EntityFrameworkCore.PostgreSQL`, `Microsoft.EntityFrameworkCore.Design`
- [x] 3.2 Crear `AppDbContext` en `Infrastructure/Persistence/` heredando de `IdentityDbContext` (preparado para Change 2)
- [x] 3.3 Sobrescribir `SaveChangesAsync` en `AppDbContext` para auto-poblar `CreatedAt` y `UpdatedAt` en entidades `AuditableEntity`
- [x] 3.4 Registrar `AppDbContext` en DI con connection string desde `ConnectionStrings:Default`
- [x] 3.5 Crear migration inicial vacía (`InitialCreate`) con `dotnet ef migrations add`
- [x] 3.6 Crear `docker-compose.yml` en raíz con servicio PostgreSQL 16 (`plazahub_dev`, usuario `plazahub`, contraseña `plazahub_dev`, puerto 5432)
- [x] 3.7 Añadir `appsettings.Development.json` con connection string apuntando a Docker local
- [x] 3.8 Configurar aplicación de migrations automática en startup (solo en Development)

## 4. Infraestructura de API

- [x] 4.1 Instalar `Asp.Versioning.Mvc` y configurar versionado por ruta con versión por defecto 1.0
- [x] 4.2 Crear clase `ApiResponse<T>` con campos `Success`, `Data`, `Error` para el envelope estándar
- [x] 4.3 Crear `GlobalExceptionMiddleware` que capture excepciones no controladas, las loguee y devuelva `ApiResponse` con HTTP 500 en español
- [x] 4.4 Registrar `GlobalExceptionMiddleware` en el pipeline de ASP.NET Core
- [x] 4.5 Configurar CORS: `http://localhost:4200` en Development, `Cors:AllowedOrigins` en Production
- [x] 4.6 Instalar `Swashbuckle.AspNetCore` y configurar Swagger UI en `/swagger` solo para Development
- [x] 4.7 Habilitar XML comments en `PlazaHub.Api.csproj` para documentación Swagger
- [x] 4.8 Crear `HealthController` con `GET /api/v1/health` que verifique conectividad PostgreSQL
- [x] 4.9 Instalar `Serilog.AspNetCore` y configurar sinks Console (Development) y File JSON (Production)

## 5. Infraestructura de email

- [x] 5.1 Instalar paquete NuGet `SendGrid`
- [x] 5.2 Crear `EmailMessage` record en `Application/Contracts/` con `To`, `Subject`, `HtmlBody`, `PlainTextBody?`, `ReplyTo?`
- [x] 5.3 Crear interfaz `IEmailService` en `Application/Contracts/` con `SendAsync` y `SendBulkAsync`
- [x] 5.4 Implementar `SendGridEmailService` en `Infrastructure/Email/` usando el SDK de SendGrid
- [x] 5.5 Implementar `NullEmailService` en `Infrastructure/Email/` que loguea los emails sin enviarlos
- [x] 5.6 Implementar `SendBulkAsync` con envío secuencial y delay de 100ms entre emails, capturando errores individuales sin lanzar excepción
- [x] 5.7 Registrar `SendGridEmailService` si `Email:SendGridApiKey` está configurado, `NullEmailService` en caso contrario
- [x] 5.8 Añadir sección `Email` a `appsettings.json` con `SendGridApiKey`, `FromAddress` y `FromName`

## 6. Proyecto Angular

- [x] 6.1 Crear proyecto Angular con `ng new plazahub-web --standalone --routing --style=scss` dentro del repositorio
- [x] 6.2 Instalar Angular Material con `ng add @angular/material` y configurar tema personalizado (primary `#1E3A5F`, accent `#00B4D8`)
- [x] 6.3 Crear estructura de carpetas: `core/`, `shared/`, `public/`, `auth/`, `propietario/`, `inquilino/`, `gestor/`, `admin/`, `superadmin/`
- [x] 6.4 Configurar rutas lazy loading en `app.routes.ts` para cada portal con sus rutas base
- [x] 6.5 Crear layout shell component para cada portal (toolbar + sidebar vacíos)
- [x] 6.6 Crear guards vacíos `authGuard`, `roleGuard` y `featureGuard` que retornan `true` (stubs para Change 2)
- [x] 6.7 Aplicar `authGuard` a rutas de portales privados (`/propietario/*`, `/inquilino/*`, `/gestor/*`, `/admin/*`, `/superadmin/*`)
- [x] 6.8 Configurar `HttpClient` con interceptor que prepende `environment.apiUrl` a rutas relativas
- [x] 6.9 Crear `proxy.conf.json` redirigiendo `/api/**` a `http://localhost:5001` y configurar `angular.json` para usarlo en `ng serve`
- [x] 6.10 Crear `environment.ts` (dev) y `environment.prod.ts` con `apiUrl`

## 7. CI y configuración de despliegue

- [x] 7.1 Crear `.github/workflows/ci.yml` con jobs: build .NET, tests .NET, build Angular
- [x] 7.2 Crear `Dockerfile` multi-stage para `PlazaHub.Api` (build + runtime con .NET 8 Alpine)
- [x] 7.3 Crear `Dockerfile` para `plazahub-web` (build Angular + nginx Alpine para servir estáticos)
- [x] 7.4 Añadir `README.md` con instrucciones de setup local (prerrequisitos, docker compose, comandos de inicio)
