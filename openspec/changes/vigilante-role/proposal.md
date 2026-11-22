## Why

El modelo actual de roles solo contempla al GESTOR como perfil operativo presencial, pero un parking con personal de vigilancia separado (guardas nocturnos, vigilantes de fin de semana, o personal de seguridad externo) necesita un rol propio con acceso mínimo: sin acceso a caja, cobros ni datos financieros, pero con capacidad para registrar lo que ocurre en su turno. Añadir un flag al GESTOR contaminaría el modelo de permisos y expondría datos sensibles a personal que no debe verlos.

## What Changes

- Nuevo rol `VIGILANTE` registrado en ASP.NET Identity (6.º rol del sistema).
- Portal Angular `/vigilante/*` minimalista: turno, incidencias de seguridad, visitas de garita (lectura) y comunicados (lectura).
- Turno simplificado para VIGILANTE: puede abrir y cerrar turno, pero el cierre **no requiere cuadre de caja** (los campos financieros quedan a cero / nulos).
- Nueva categoría de incidencia `SEGURIDAD` accesible a todos los roles existentes pero creada principalmente por VIGILANTE. Incluye campo opcional `zona` (texto libre, ej: "Planta -2, acceso norte") y tratamiento de notificación equivalente a urgencia ALTA por defecto.
- VIGILANTE puede ver las visitas de garita del día (solo lectura) para verificar accesos autorizados.
- VIGILANTE recibe comunicados del parking en modo lectura.
- VIGILANTE **no** tiene acceso a: pagos, contratos, propietarios, solicitudes de alquiler, cuotas, gastos, configuración del parking, ni módulos premium.
- Seed de roles actualizado: 6 roles en total.
- Notificaciones a ADMIN y GESTOR cuando VIGILANTE registra incidencia con urgencia ALTA o URGENTE.

## Capabilities

### New Capabilities

- `vigilante-portal`: Portal Angular `/vigilante/*` con sidenav propio. Secciones: turno activo, incidencias, visitas garita (lectura), comunicados (lectura).
- `vigilante-shifts`: Apertura y cierre de turno por el VIGILANTE sin cuadre de caja. Reutiliza la entidad `Turno` existente; el cierre no requiere importes financieros.

### Modified Capabilities

- `role-based-access-control`: Añadir `VIGILANTE` como 6.º rol en el seed de ASP.NET Identity y en la matriz de acceso de portales.
- `gestor-shifts`: Los endpoints de turno (`POST /turnos`, `GET /turnos/activo`, `PATCH /turnos/{id}/cierre`) añaden `VIGILANTE` a sus guards; el cierre de turno por VIGILANTE no valida campos financieros.
- `community-incidents`: Añadir categoría `SEGURIDAD` al enum de categorías de incidencia. Añadir campo `zona` (string?, max 200) a la entidad y DTOs. Permitir al rol VIGILANTE crear y comentar incidencias.

## Impact

- **Backend**: `DatabaseSeeder.cs` (seed de roles), `ApplicationRole` (si se usa), todos los `[Authorize(Roles = "...")]` de endpoints de turno e incidencias, `Incidencia` entity + migration, `IncidenciasService`, `TurnosController`.
- **Frontend**: Nueva ruta `/vigilante` en `app.routes.ts`, nuevo `VigilanteShellComponent`, nuevos componentes de turno/incidencias/garita para el portal vigilante (pueden reutilizar lógica del portal gestor).
- **Auth**: El JWT seguirá incluyendo el `parking_id` claim; el VIGILANTE tendrá `ParkingId != null` como el GESTOR.
- **No breaking**: Los portales existentes (gestor, admin, propietario, inquilino) no cambian de comportamiento.
