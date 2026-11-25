# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**ParkingHub** es una plataforma SaaS multi-tenant para gestión integral de comunidades de propietarios de plazas de parking. Desarrollo guiado por el workflow **OpenSpec spec-driven** (propose → design → implement).

Stack: .NET 9 + ASP.NET Core Web API + Entity Framework Core + PostgreSQL + Angular + SendGrid.
Arquitectura: modular monolith. Hosting MVP: Hetzner VPS + Coolify.

## Build commands

### Entorno local completo
```bash
./scripts/dev-up.sh          # Levanta Postgres + API .NET (puerto 5001) + Angular (puerto 4200)
./scripts/dev-up.sh --once   # Idem pero para todo al finalizar (smoke test / CI)
./scripts/dev-down.sh        # Para todos los servicios locales
```

Logs en `.dev/logs/`. Credenciales del superadmin de seed: `superadmin@parkinghub.com` / `SuperAdmin123!`.

### Backend (.NET)
```bash
dotnet build                                                        # Compilar solución completa
dotnet run --project src/ParkingHub.Api                              # Arrancar API (puerto 5001)
dotnet ef database update \
  --project src/ParkingHub.Infrastructure \
  --startup-project src/ParkingHub.Api                              # Aplicar migraciones EF Core
dotnet ef migrations add <Nombre> \
  --project src/ParkingHub.Infrastructure \
  --startup-project src/ParkingHub.Api                              # Crear nueva migración
```

### Frontend (Angular)
```bash
cd plazahub-web
npm install                  # Instalar dependencias (primera vez o tras cambios en package.json)
ng serve                     # Dev server (puerto 4200, proxy → localhost:5001)
ng build                     # Build de producción
```

## Architecture

### Multi-tenancy
`Parking` es la entidad raíz. Todos los datos se filtran por `parking_id`. El tenant se identifica por subdominio en el Host header (`barcelona.parkinghub.com`). Un middleware .NET inyecta el `parking_id` en el contexto de cada request.

### Roles (5)
`SUPER_ADMIN` → `ADMIN` → `GESTOR` | `PROPIETARIO` | `INQUILINO` + usuarios anónimos.
- **SUPER_ADMIN**: propietario de la plataforma. Crea parkings, activa módulos premium.
- **ADMIN**: administrador de un parking. Configura usuarios, cuotas, turnos, comunicados.
- **GESTOR**: persona en garita. Turnos con cuadre de caja, cobros, aforo.
- **PROPIETARIO**: dueño de N plazas. Puede delegar gestión al gestor por plaza individual.
- **INQUILINO**: arrendatario. Acceso de lectura al módulo de comunidad.

### Módulos premium
Feature flags por parking activados solo por SUPER_ADMIN (`ModuloParking`).
Módulos: `FLEX` | `BARRERAS` | `REPORTING_AVANZADO`.
Backend: guard en endpoints. Angular: `FeatureGuard` en rutas.

### Estados de plaza
`DISPONIBLE` | `EN_VENTA` | `ALQUILADA` | `USO_PROPIO` | `OCUPADA_FLEX` | `MANTENIMIENTO`
`flex_habilitada: bool` es configuración independiente del estado (no un estado en sí mismo).
`EN_VENTA` es mutuamente exclusivo con `DISPONIBLE`. Cuando está EN_VENTA existe un `AnuncioVenta` asociado.

### Pagos
- Efectivo: `PENDIENTE → EN_GARITA → ENTREGADO_PROPIETARIO`
- Digital (Bizum manual): `PENDIENTE → NOTIFICADO_POR_INQUILINO → CONFIRMADO`
- Sin pasarela en MVP. Campo `stripe_payment_id` reservado para futuro.
- Recibos solo digitales (PDF desde portal).

### Turnos del gestor (Nivel 2)
Gestor abre/cierra turno. `CierreTurno` registra: efectivo cobrado, entregado a propietarios, pendiente en caja. Configurable por parking.

## OpenSpec Workflow

Todo el desarrollo pasa por changes de OpenSpec. El schema activo es `spec-driven` (genera `proposal.md`, `design.md`, `tasks.md` antes de implementar).

### Comandos CLI

```bash
openspec new change "<name>"
openspec list
openspec status --change "<name>" --json
openspec instructions <artifact> --change "<name>" --json
openspec instructions apply --change "<name>" --json
```

### Slash commands

| Comando | Propósito |
|---|---|
| `/opsx:propose` | Crear un change y generar todos los artefactos en un paso |
| `/opsx:apply`   | Implementar las tasks de un change activo |
| `/opsx:explore` | Explorar un problema antes de crear un change |
| `/opsx:sync`    | Sincronizar specs del change a `openspec/specs/` |
| `/opsx:archive` | Archivar un change completado |

### Reglas de confirmación obligatoria

**NUNCA ejecutes estas acciones sin confirmación explícita del usuario:**
- `/opsx:apply` — antes de implementar cualquier task
- `/opsx:archive` — antes de mover un change al archivo

### Flujo típico

1. `/opsx:propose` — describe qué construir → genera proposal + design + tasks
2. `/opsx:apply` — implementa task a task (`[ ]` → `[x]`)
3. `/opsx:sync` — promueve specs a `openspec/specs/`
4. `/opsx:archive` — mueve el change a `openspec/changes/archive/`

### Reglas de artefactos

- `context` y `rules` de `openspec instructions` son restricciones para Claude, no contenido a copiar en los artefactos
- Leer siempre los artefactos dependientes antes de crear uno nuevo
- Escribir artefactos en `resolvedOutputPath` devuelto por el CLI
- Marcar tasks completadas inmediatamente (`- [ ]` → `- [x]`)

### Secuencia de changes (19 de dominio + 2 transversales)

Leyenda: ✅ archivado | 🔲 pendiente

```
FASE 0 — TRANSVERSALES (fuera de secuencia de dominio)
  ✅ design-system        → Design tokens CSS, tema Angular Material M3, componentes compartidos
  ✅ ui-polish            → Hover enriquecido, skeleton screens, animaciones de entrada, hero del
                             catálogo, sidenav con barra activa, chip urgente con pulso, transiciones
                             de ruta. Tokens de movimiento y elevación añadidos.

FASE 1 — INFRAESTRUCTURA
  ✅ 1. parking-foundation       → Solución .NET, EF Core, PostgreSQL, SendGrid, Swagger
  ✅ 2. auth-identity-rbac       → ASP.NET Identity, JWT, 5 roles, invitaciones, delegación

FASE 2 — CORE DOMAIN
  ✅ 3. parking-multitenancy     → Entidad Parking, middleware subdominio, módulos premium, plantas configurables
  ✅ 4. owner-profiles-spots     → Propietarios, plazas, fotos, estados, delegación gestor

FASE 3 — CATÁLOGO, ALQUILER Y VENTA
  ✅ 5. public-catalog           → Angular: shell público, catálogo alquiler/comprar, filtros, SEO
  ✅ 6. spot-sale-flow           → AnuncioVenta, ContactoInteresCompra, transferencia de titularidad
  ✅ 7. rental-request-flow      → SolicitudAlquiler, aprobación, InvitacionRegistro
  ✅ 8. rental-contracts         → ContratoAlquiler, activación inquilino

FASE 4 — PAGOS Y TURNOS
  ✅ 9. gestor-shifts            → Turno, CierreTurno, cuadre de caja
  ✅ 10. payment-control         → PagoAlquiler (efectivo + Bizum), estados, recibos PDF
  ✅ 11. community-finances      → Cuotas, derramas, morosos (configurables por parking)

FASE 4B — TRANSVERSAL (fuera de secuencia de dominio)
  ✅ reporting-dashboard        → Endpoints de datos agregados, exportación Excel (ClosedXML),
                                   gráficas Angular (Chart.js / ng2-charts): fondo económico,
                                   morosos, ocupación de plazas, resumen de turnos
  ✅ community-expenses         → Gastos de la comunidad (luz, reparaciones, mantenimiento, etc.)
                                   con categorías configurables por ADMIN. Entidades: CategoriaGasto,
                                   GastoComunidad. KPI de gastos y saldo del fondo en el dashboard.
                                   Integridad financiera: edición/borrado solo en mes en curso.
  ✅ parking-fisica             → Altura y ancho máximo de acceso configurables por ADMIN.
                                   Visibles en catálogo público (listados y fichas).
  ✅ password-recovery          → Recuperación de contraseña por email (token 1h) y cambio de
                                   contraseña autenticado. Enlace en login. Páginas Angular:
                                   /auth/forgot-password, /auth/reset-password, /auth/change-password.
                                   Accesible desde el sidenav de todos los portales.
  ✅ vigilante-role             → Rol VIGILANTE (6º rol): portal propio, turno de VIGILANCIA,
                                   gestión de incidencias con categoría SEGURIDAD y campo zona,
                                   acceso solo a secciones autorizadas.
  ✅ rental-application-flow    → Flujo extendido de solicitud de alquiler (archivado 2026-11-22).
  ✅ garita-visit-calendar      → Calendario de disponibilidad de garita: DiaGarita + FranjaGarita,
                                   marcado de visitas por Inquilino, notificaciones a Gestores,
                                   configuración de límite de antelación, panel de visitas de hoy
                                   en turno activo.
  ✅ backend-testing            → Suite de tests .NET: 23 tests unitarios (PagoAlquiler, Turno,
                                   PasswordResetToken, VisitaGarita) + 21 tests de integración
                                   (Auth, Turnos, Pagos, Garita, Incidencias) con Testcontainers.
  ✅ spot-photos                → Upload de fotos de plaza (multipart/form-data), servicio de
                                   estáticos /uploads/, SpotFotosComponent con grid/subida/orden/
                                   delete, integrado en portales Admin y Propietario.

FASE 5 — COMUNIDAD
  ✅ 12. community-communications → Comunicados, reuniones, actas, documentos, estatutos
  ✅ 13. community-incidents      → Incidencias, quejas, sugerencias

FASE 6 — PORTALES
  ✅ 14. owner-portal            → Portal propietario completo
  ✅ 15. tenant-portal           → Portal inquilino completo
  ✅ 16. manager-interface       → Portal gestor completo
  ✅ 17. admin-portal            → Panel admin del parking
  ✅ 18. superadmin-portal       → Panel global SUPER_ADMIN

FASE 7 — MÓDULO FLEX (premium, post-MVP)
  🔲 19. flex-parking            → SesionParking, anónimos, session_token, comisión, liquidación
                                   ⚠️ Los portales deben incluir placeholder/guard para secciones
                                      flex (flag FLEX en ModuloParking), activables sin rediseño
```
