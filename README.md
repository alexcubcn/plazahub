# Aparkio

Plataforma SaaS multi-tenant para la gestión integral de comunidades de propietarios de plazas de parking. Permite a administradores, gestores, propietarios e inquilinos gestionar contratos, pagos, turnos, incidencias, comunicados y el catálogo público de plazas desde portales dedicados por rol.

> Proyecto desarrollado como TFM del programa de ingeniería con IA de LIDR.

---

## Demo en producción

| Recurso | URL |
|---|---|
| Aplicación web | **https://aparkio-web.onrender.com** |
| API REST | https://aparkio-api.onrender.com |

Las credenciales de prueba para cada rol están en [`CREDENCIALES_PRUEBA.md`](./CREDENCIALES_PRUEBA.md).

> El plan gratuito de Render hiberna los servicios tras 15 minutos de inactividad. La primera petición puede tardar ~30 segundos en responder.

---

## Índice

1. [Arquitectura](#arquitectura)
2. [Stack tecnológico](#stack-tecnológico)
3. [Funcionalidades principales](#funcionalidades-principales)
4. [Requisitos previos](#requisitos-previos)
5. [Setup local](#setup-local)
6. [Credenciales de prueba](#credenciales-de-prueba)
7. [Verificación del funcionamiento](#verificación-del-funcionamiento)
8. [Suite de tests](#suite-de-tests)
9. [Estructura del proyecto](#estructura-del-proyecto)
10. [Variables de entorno (producción)](#variables-de-entorno-producción)

---

## Arquitectura

**Monolito modular** con separación clara de capas (Domain / Application / Infrastructure / API) siguiendo los principios de Clean Architecture.

**Multi-tenancy por subdominio:** cada parking tiene su propio subdominio (`{slug}.aparkio.com`). Un middleware de ASP.NET Core resuelve el `parking_id` a partir del `Host` header y lo inyecta en el contexto de cada request; todos los datos se filtran automáticamente por `parking_id`.

```
                ┌─────────────────────────────────┐
                │   Angular 22 (SPA)              │
                │   5 portales por rol            │
                └──────────────┬──────────────────┘
                               │ HTTP / JWT
                ┌──────────────▼──────────────────┐
                │   ASP.NET Core Web API (.NET 8)  │
                │   • TenantResolutionMiddleware   │
                │   • JWT Auth + 6 roles           │
                │   • Módulos premium (feature     │
                │     flags por parking)           │
                └──────────────┬──────────────────┘
                               │ EF Core
                ┌──────────────▼──────────────────┐
                │   PostgreSQL                     │
                │   (una BD, aislamiento por       │
                │    parking_id en cada tabla)     │
                └─────────────────────────────────┘
```

### Roles (6)

| Rol | Acceso |
|---|---|
| `SUPER_ADMIN` | Panel global: crea parkings, activa módulos premium |
| `ADMIN` | Panel del parking: usuarios, contratos, pagos, comunicados, configuración |
| `GESTOR` | Portal de garita: turnos con cuadre de caja, cobros, aforo |
| `VIGILANTE` | Portal de vigilancia: turnos de vigilancia, incidencias de seguridad |
| `PROPIETARIO` | Portal propietario: plazas, contratos, pagos, comunidad |
| `INQUILINO` | Portal inquilino: contrato, pagos, comunidad, citas de garita |

---

## Stack tecnológico

| Capa | Tecnología |
|---|---|
| Backend | .NET 8 · ASP.NET Core Web API |
| ORM | Entity Framework Core 8 (Code First) · Npgsql |
| Base de datos | PostgreSQL 16 |
| Frontend | Angular 22 · Angular Material M3 |
| Autenticación | ASP.NET Identity · JWT + Refresh Tokens |
| Email | SendGrid |
| PDF | QuestPDF |
| Excel | ClosedXML |
| Gráficas | Chart.js / ng2-charts |
| Tests backend | xUnit · Testcontainers (PostgreSQL real en tests) |
| Contenedores | Docker Compose (desarrollo local) · Docker (producción) |
| Hosting MVP | Render.com (PostgreSQL gestionado + Web Service + Static Site) |

---

## Funcionalidades principales

### 1. Flujo completo de alquiler de plaza

Desde la solicitud pública hasta el contrato activo y el cobro mensual:

- Catálogo público de plazas disponibles con filtros (planta, tipo de vehículo, precio)
- Formulario de solicitud de alquiler (anónimo o autenticado)
- Aprobación por ADMIN con generación automática de invitación de registro para el inquilino
- Creación del contrato con fecha de inicio, precio mensual y fianza
- Registro de pagos mensuales: efectivo (`PENDIENTE → EN_GARITA → ENTREGADO_PROPIETARIO`) y Bizum manual (`PENDIENTE → NOTIFICADO → CONFIRMADO`)
- Generación de recibos en PDF descargables

### 2. Turnos del gestor con cuadre de caja

El gestor abre y cierra turnos de trabajo; cada cierre registra el balance económico del turno:

- Apertura de turno con marca de tiempo
- Registro de cobros en efectivo durante el turno
- Cierre con cuadre: efectivo cobrado total, importe entregado a propietarios, saldo pendiente en caja
- Historial de turnos y cierres accesible para el ADMIN
- Configuración del comportamiento de turnos por parking (habilitado/deshabilitado, notas)

### 3. Gestión de incidencias comunitarias

Sistema de incidencias multirol con categorías y ciclo de vida completo:

- Creación por PROPIETARIO, INQUILINO, ADMIN o VIGILANTE
- Categorías configurables: avería, limpieza, seguridad (exclusiva de VIGILANTE), sugerencia, otro
- Estados: `ABIERTA → EN_PROCESO → RESUELTA / CERRADA`
- Campo `zona` adicional para incidencias de seguridad (rol VIGILANTE)
- Vista filtrada por categoría y estado en cada portal

### 4. Comunicados y documentos de comunidad

Comunicación centralizada entre ADMIN y los miembros de la comunidad:

- Publicación de comunicados con fecha y categoría
- Convocatoria de reuniones con fecha, lugar y orden del día; actas adjuntas tras celebración
- Repositorio de documentos comunitarios: estatutos, reglamento, actas, otros
- Acceso diferenciado por rol (propietarios e inquilinos ven distintos conjuntos)

### 5. Fotos de plaza y catálogo público

Gestión completa del ciclo de vida de imágenes de cada plaza:

- Upload de imágenes (JPEG, PNG, WebP, máx. 10 MB) desde portales Admin y Propietario
- Almacenamiento local en servidor con servicio de estáticos (`/uploads/`)
- Galería con reordenación y eliminación; límite de 10 fotos por plaza
- Las fotos aparecen automáticamente en el catálogo público y en las fichas de alquiler/venta

---

## Requisitos previos

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para PostgreSQL en desarrollo)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 22+](https://nodejs.org/)

---

## Setup local

### Inicio rápido (recomendado)

El script `dev-up.sh` levanta toda la infraestructura en un solo comando:

```bash
./scripts/dev-up.sh
```

Esto hace, en orden:
1. Levanta PostgreSQL con Docker Compose
2. Aplica migraciones EF Core
3. Arranca la API .NET en background (puerto `5001`)
4. Instala dependencias npm si es necesario
5. Arranca Angular dev server en background (puerto `4200`)
6. Ejecuta smoke tests (Swagger, login, Angular)

Para parar todos los servicios:

```bash
./scripts/dev-down.sh
```

Los logs se escriben en `.dev/logs/`.

---

### Setup manual paso a paso

#### 1. Base de datos

```bash
docker compose up -d
```

PostgreSQL en `localhost:5432`:
- Base de datos: `parkinghub_dev`
- Usuario: `parkinghub`
- Contraseña: `parkinghub_dev`

#### 2. API .NET

```bash
# Aplicar migraciones
dotnet ef database update \
  --project src/ParkingHub.Infrastructure \
  --startup-project src/ParkingHub.Api

# Arrancar API
dotnet run --project src/ParkingHub.Api --urls http://localhost:5001
```

API disponible en `http://localhost:5001`.  
Swagger UI en `http://localhost:5001/swagger` (solo en entorno `Development`).

#### 3. Frontend Angular

```bash
cd plazahub-web
npm install
npx ng serve
```

Angular disponible en `http://localhost:4200`.  
El proxy de desarrollo redirige `/api/**` y `/uploads/**` al backend en `localhost:5001`.

---

## Credenciales de prueba

El seed del entorno de desarrollo crea un usuario SUPER_ADMIN y un parking de demo con datos de ejemplo.

### SUPER_ADMIN (panel global)

| Campo | Valor |
|---|---|
| Email | `superadmin@parkinghub.com` |
| Contraseña | `SuperAdmin123!` |
| Portal | `http://localhost:4200` → login → panel Superadmin |

### ADMIN del parking de demo

Tras hacer login como SUPER_ADMIN, puedes crear un parking y un usuario ADMIN desde el panel global. Alternativamente, el seed incluye un parking demo con slug `demo` y un ADMIN predefinido:

| Campo | Valor |
|---|---|
| Email | `admin@demo.com` |
| Contraseña | `Admin123!` |
| Portal | `http://localhost:4200` → login → panel Admin |

> **Nota:** Si el parking demo no está en el seed, créalo desde el panel de SUPER_ADMIN en 2 pasos: "Nuevo parking" → activar módulos → invitar ADMIN.

---

## Verificación del funcionamiento

### Flujo 1 — Catálogo público y solicitud de alquiler

1. Abre `http://localhost:4200` (sin autenticación)
2. Haz clic en "Ver plazas disponibles" → se muestra el catálogo con filtros
3. Selecciona una plaza disponible → ficha de detalle con fotos y características
4. Pulsa "Solicitar alquiler" → formulario de solicitud → envío → confirmación

### Flujo 2 — Aprobación de solicitud y activación de contrato (ADMIN)

1. Login como ADMIN
2. Panel Admin → "Solicitudes" → aprueba la solicitud recibida
3. Se envía email de invitación al inquilino (capturado en los logs de desarrollo)
4. El inquilino registra su cuenta con el enlace de invitación
5. Panel Admin → "Contratos" → el contrato aparece activo

### Flujo 3 — Turno del gestor y cobro

1. Login como GESTOR
2. Portal Gestor → "Turno" → "Abrir turno"
3. "Cobros" → registra un pago en efectivo para una plaza alquilada
4. "Cerrar turno" → introduce el importe entregado → se guarda el cuadre de caja

### Flujo 4 — Incidencia de un propietario

1. Login como PROPIETARIO
2. Portal Propietario → "Incidencias" → "Nueva incidencia"
3. Selecciona categoría, describe el problema → envío
4. Login como ADMIN → "Incidencias" → cambia estado a `EN_PROCESO` y luego `RESUELTA`

### Verificación de la API (Swagger)

```bash
curl -s http://localhost:5001/swagger/index.html | grep -o "Swagger UI"
# → Swagger UI

curl -s -X POST http://localhost:5001/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"superadmin@parkinghub.com","password":"SuperAdmin123!"}' \
  | grep -o '"success":true'
# → "success":true
```

---

## Suite de tests

### Ejecutar todos los tests

```bash
dotnet test
```

### Tests unitarios (23 tests)

Ubicación: `src/ParkingHub.Tests.Unit/`

Cubren la lógica de dominio puro sin dependencias externas:

| Clase de test | Qué verifica |
|---|---|
| `PagoAlquilerEstadosTests` | Transiciones de estado de pagos (efectivo y Bizum) |
| `TurnoTests` | Apertura/cierre de turno, cálculo de cuadre de caja |
| `PasswordResetTokenTests` | Expiración y validez de tokens de recuperación |
| `VisitaGaritaTests` | Reglas de antelación y límite de visitas por franja |

```bash
dotnet test src/ParkingHub.Tests.Unit
```

### Tests de integración (21 tests)

Ubicación: `src/ParkingHub.Tests.Integration/`

Usan **Testcontainers** para levantar una instancia real de PostgreSQL en Docker por cada ejecución. Prueban la pila completa (HTTP → controlador → EF Core → base de datos real):

| Módulo | Qué verifica |
|---|---|
| `AuthTests` | Registro, login, refresh token, recuperación de contraseña |
| `TurnosTests` | Apertura, cobros, cierre con cuadre, validaciones de estado |
| `PagosTests` | Creación de pagos, transiciones de estado, generación de recibo |
| `GaritaTests` | Creación de visitas, límites de franja, notificaciones |
| `IncidenciasTests` | Creación por distintos roles, cambios de estado, filtros |

```bash
# Requiere Docker en ejecución
dotnet test src/ParkingHub.Tests.Integration
```

---

## Estructura del proyecto

```
aparkio/
├── src/
│   ├── ParkingHub.Api/              # ASP.NET Core Web API: controllers, middleware, Program.cs
│   ├── ParkingHub.Application/      # Interfaces, DTOs, contratos de servicios
│   ├── ParkingHub.Domain/           # Entidades, lógica de dominio, value objects
│   ├── ParkingHub.Infrastructure/   # EF Core, Identity, SendGrid, QuestPDF, Storage
│   ├── ParkingHub.SharedKernel/     # BaseEntity, tipos compartidos entre capas
│   ├── ParkingHub.Tests.Unit/       # Tests unitarios (xUnit)
│   └── ParkingHub.Tests.Integration/# Tests de integración (xUnit + Testcontainers)
├── plazahub-web/                    # Angular 22 frontend
│   └── src/app/
│       ├── admin/                   # Portal administrador del parking
│       ├── gestor/                  # Portal gestor / garita
│       ├── vigilante/               # Portal vigilante
│       ├── propietario/             # Portal propietario
│       ├── inquilino/               # Portal inquilino
│       ├── superadmin/              # Panel global SUPER_ADMIN
│       ├── public/                  # Catálogo público (sin autenticación)
│       ├── auth/                    # Login, registro, recuperación de contraseña
│       └── shared/                  # Componentes compartidos (spinner, header, etc.)
├── openspec/                        # Artefactos OpenSpec (proposals, designs, tasks, specs)
│   ├── changes/archive/             # Changes archivados (histórico de desarrollo)
│   └── specs/                       # Especificaciones de capabilities sincronizadas
├── scripts/
│   ├── dev-up.sh                    # Levanta el entorno local completo
│   └── dev-down.sh                  # Para todos los servicios locales
└── docker-compose.yml               # PostgreSQL para desarrollo local
```

---

## Variables de entorno (producción)

| Variable | Descripción | Ejemplo |
|---|---|---|
| `ConnectionStrings__Default` | Cadena de conexión PostgreSQL | `Host=db;Database=aparkio;...` |
| `Jwt__Secret` | Secreto para firmar JWT (mín. 256 bits) | cadena aleatoria segura |
| `SuperAdmin__Email` | Email del superadmin inicial | `admin@aparkio.com` |
| `SuperAdmin__Password` | Contraseña del superadmin inicial | contraseña segura |
| `Email__SendGridApiKey` | API Key de SendGrid | `SG.xxxxx` |
| `Email__FromAddress` | Dirección remitente de emails | `noreply@aparkio.com` |
| `Cors__AllowedOrigins__0` | Origen Angular permitido para CORS | `https://app.aparkio.com` |
| `FileStorage__BasePath` | Ruta base para almacenar uploads | `/data/uploads` |
| `Frontend__BaseUrl` | URL base del frontend (para emails) | `https://app.aparkio.com` |
