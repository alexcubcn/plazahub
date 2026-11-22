## 1. Dominio y migración

- [x] 1.1 Añadir `TipoTurno: string` (default `"GESTION"`) a la entidad `Turno` en `src/ParkingHub.Domain/`
- [x] 1.2 Añadir `SEGURIDAD` al enum `CategoriaIncidencia` en el dominio
- [x] 1.3 Añadir campo `Zona: string?` (max 200) a la entidad `Incidencia`
- [x] 1.4 Crear migración EF Core `AddVigilanteRoleAndIncidentZone` y aplicarla (`dotnet ef migrations add`)

## 2. RBAC — Seed de roles

- [x] 2.1 Añadir `"VIGILANTE"` al seed de roles en `DatabaseSeeder.cs` (junto a los 5 existentes)
- [x] 2.2 Verificar que el seed sigue siendo idempotente: si el rol ya existe no falla

## 3. Backend — Turnos con soporte VIGILANTE

- [x] 3.1 Actualizar DTOs de turno (`TurnoResponse`) para incluir el campo `TipoTurno`
- [x] 3.2 Actualizar `TurnosService.AbrirAsync`: asignar `TipoTurno = GESTION` si el rol es GESTOR/ADMIN, `VIGILANCIA` si es VIGILANTE
- [x] 3.3 Actualizar `TurnosService.CerrarAsync`: si el rol del ejecutor es VIGILANTE, no validar campos financieros (asignar cero)
- [x] 3.4 Actualizar guard de `POST /api/v1/turnos` en `TurnosController`: añadir `VIGILANTE` a los roles permitidos
- [x] 3.5 Actualizar guard de `PATCH /api/v1/turnos/{id}/cierre`: añadir `VIGILANTE`
- [x] 3.6 Actualizar guard de `GET /api/v1/turnos/activo`: añadir `VIGILANTE`
- [x] 3.7 Filtrar por `TipoTurno = GESTION` en los cálculos financieros de reporting/dashboard que sumen efectivo de turnos

## 4. Backend — Incidencias con categoría SEGURIDAD y zona

- [x] 4.1 Actualizar `CrearIncidenciaRequest` DTO para incluir `Zona: string?`
- [x] 4.2 Actualizar `IncidenciaResponse` DTO para incluir `Zona: string?` y el nuevo valor de categoría `SEGURIDAD`
- [x] 4.3 Actualizar `IncidenciasService.CrearAsync` para persistir `Zona` en la entidad
- [x] 4.4 Actualizar `IncidenciasController` guard de `POST /api/v1/incidencias`: añadir `VIGILANTE` a los roles permitidos
- [x] 4.5 Actualizar `IncidenciasController` guard de `GET /api/v1/incidencias`: añadir `VIGILANTE` (listado del parking)
- [x] 4.6 Implementar notificación prioritaria `[SEGURIDAD]` en `IncidenciasService`: si `CategoriaIncidencia = SEGURIDAD` y urgencia `ALTA` o `URGENTE`, añadir prefijo al asunto del email

## 5. Backend — Garita: acceso lectura para VIGILANTE

- [x] 5.1 Actualizar guard de `GET /api/v1/garita/visitas` en `GaritaController`: añadir `VIGILANTE` a los roles permitidos (solo lectura, endpoint ya existente)

## 6. Frontend — Portal VIGILANTE

- [x] 6.1 Crear `VigilanteShellComponent` en `plazahub-web/src/app/vigilante/vigilante-shell.ts` con sidenav: Turno, Incidencias, Visitas garita, Comunicados
- [x] 6.2 Crear `vigilante.routes.ts` con las 4 rutas lazy y redirigir `/vigilante` → `/vigilante/turno`
- [x] 6.3 Registrar la ruta raíz `/vigilante` en `app.routes.ts` con guard de rol `VIGILANTE`
- [x] 6.4 Crear `VigilanteTurnoComponent` en `plazahub-web/src/app/vigilante/turno/`: muestra estado del turno activo, botón abrir/cerrar, campo nota al cerrar (sin campos de caja)
- [x] 6.5 Crear `VigilanteIncidenciasComponent` en `plazahub-web/src/app/vigilante/incidencias/`: listado del parking + formulario de creación con campo zona (visible solo si categoría = SEGURIDAD); sin controles de cambio de estado
- [x] 6.6 Crear `VigilanteGaritaComponent` en `plazahub-web/src/app/vigilante/garita/`: lista de visitas de hoy en modo lectura (reutiliza `GaritaService` existente)
- [x] 6.7 Crear `VigilanteComunicadosComponent` en `plazahub-web/src/app/vigilante/comunicados/`: listado de comunicados en lectura (reutiliza servicio existente de propietario/inquilino)

## 7. Frontend — Ajustes en portales existentes

- [x] 7.1 Actualizar el formulario de creación de incidencias en el portal Admin y Gestor para incluir el campo `zona` (visible cuando categoría = SEGURIDAD) y la opción `SEGURIDAD` en el selector de categoría
- [x] 7.2 Actualizar el listado de incidencias en Admin/Gestor para mostrar la zona cuando la categoría es SEGURIDAD
- [x] 7.3 Actualizar el portal Admin: en el listado de turnos mostrar el badge `VIGILANCIA` junto al tipo de turno cuando corresponda

## 8. Verificación

- [ ] 8.1 Verificar en browser: ADMIN crea usuario VIGILANTE → VIGILANTE inicia sesión → ve el portal `/vigilante` con las 4 secciones
- [ ] 8.2 Verificar en browser: VIGILANTE abre turno → aparece en el portal con hora de inicio → VIGILANTE cierra turno con nota → aparece en listado de Admin como tipo VIGILANCIA sin importes
- [ ] 8.3 Verificar en browser: VIGILANTE crea incidencia categoría SEGURIDAD con zona → Admin/Gestor reciben email con prefijo [SEGURIDAD] → Admin ve la zona en el detalle
- [ ] 8.4 Verificar en browser: VIGILANTE ve las visitas de garita del día en modo lectura sin controles de edición
- [ ] 8.5 Verificar que VIGILANTE NO puede acceder a `/gestor`, `/admin`, `/propietario` ni `/inquilino`
