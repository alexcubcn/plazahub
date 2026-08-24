## Context

El portal del inquilino (`/inquilino/*`) existe como shell vacío desde el change `auth-identity-rbac`. Todos los endpoints de backend que necesita el inquilino ya están implementados en changes anteriores: contratos, pagos, comunicados, reuniones, documentos, directorio, incidencias y sugerencias. El único elemento nuevo de backend es el endpoint `GET /api/v1/inquilino/mi-contrato`, conveniente para que el inquilino obtenga su contrato activo sin saber el ID previo.

La arquitectura es idéntica a `owner-portal`: shell con `MatSidenav`, rutas lazy-loaded por sección, servicios Angular por dominio.

## Goals / Non-Goals

**Goals:**
- Implementar el shell con sidebar responsive (side/over según breakpoint)
- Rutas lazy-loaded: dashboard, contrato, pagos, comunicados, reuniones, documentos, directorio, incidencias, sugerencias
- Endpoint backend `GET /api/v1/inquilino/mi-contrato`
- Flujo de notificación Bizum desde el portal (`PATCH /api/v1/pagos-alquiler/{id}/notificar`)
- Comunidad estrictamente en modo lectura (sin botones de creación de comunicados/reuniones)
- Reutilizar los servicios Angular ya disponibles de `owner-portal` cuando aplique (comunicados, reuniones, documentos, directorio, incidencias, sugerencias son los mismos endpoints)

**Non-Goals:**
- Gestión de plazas (el inquilino no posee plazas)
- Pago online o integración con pasarela de pago (fuera del MVP)
- Chat en tiempo real o notificaciones push
- Creación de comunicados o documentos (rol lectura)

## Decisions

**Reutilización de servicios del portal propietario**
Los servicios `ComunidadService`, `IncidenciasPortalService` y `PagosService` son genéricos (no tienen lógica específica del propietario). Se importan directamente desde el módulo `propietario/services/` sin duplicar. Solo se crean servicios nuevos para el contrato del inquilino (`InquilinoService`) y los pagos del inquilino si requieren endpoints distintos.

**Nuevo endpoint `GET /api/v1/inquilino/mi-contrato`**
El inquilino no conoce el ID de su contrato al acceder al portal. Añadir este endpoint en un controlador dedicado `InquilinoController` es más limpio que modificar `ContratosAlquilerController`. Devuelve el contrato activo filtrando por `InquilinoUserId == userId && Estado == "ACTIVO"`.

**Flujo notificación Bizum**
El endpoint `PATCH /api/v1/pagos-alquiler/{id}/notificar` ya existe desde el change `payment-control`. El inquilino lo invoca desde su panel de pagos cuando ha realizado el Bizum manualmente. El botón se muestra solo cuando `metodoPago == "TRANSFERENCIA"` y `estado == "PENDIENTE"`.

**Seed de usuario INQUILINO para pruebas**
El `DatabaseSeeder` debe crear un usuario con rol INQUILINO vinculado a uno de los contratos de alquiler seeded. Se añade al método `SeedDefaultPropietariosAsync` el mismo patrón que los propietarios.

## Risks / Trade-offs

- [Riesgo] El inquilino puede no tener contrato activo → el dashboard y la sección "Mi contrato" muestran estado vacío claro, sin errores
- [Riesgo] Los endpoints de comunidad devuelven datos de todos los roles; el inquilino ve lo mismo que el propietario en lectura → aceptable, el backend ya filtra por `ParkingId` del token
- [Trade-off] Reutilizar servicios del propietario crea acoplamiento de rutas de importación → a cambio, zero duplicación de código en 6 servicios idénticos

## Migration Plan

1. Añadir `InquilinoController.cs` con endpoint `mi-contrato`
2. Crear usuario INQUILINO de prueba en el seeder
3. Implementar shell y rutas Angular
4. Implementar componentes por sección (reutilizando servicios existentes donde sea posible)
5. Actualizar `app.routes.ts` con `loadChildren` para `/inquilino`
6. `ng build` sin errores
