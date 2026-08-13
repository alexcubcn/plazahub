## Context

El Change 4 dejó el ciclo de venta incompleto: las plazas pueden estar EN_VENTA con un `AnuncioVenta` activo, pero no existe mecanismo para capturar leads de compradores ni para ejecutar la transferencia administrativa de titularidad. Este change cierra ese ciclo con dos flujos diferenciados:

1. **Flujo de interés público** — cualquier persona ve el catálogo (Change 6) y envía sus datos de contacto. El propietario recibe un email y gestiona el contacto fuera de la plataforma.
2. **Flujo de transferencia** — el ADMIN registra el resultado de la negociación (siempre externa a la plataforma) y reasigna la plaza al nuevo propietario.

Restricción clave: no hay pasarela de pagos en el MVP. Toda la negociación económica ocurre offline.

## Goals / Non-Goals

**Goals:**
- Capturar `ContactoInteresCompra` sin requerir cuenta al interesado
- Notificar al propietario vía SendGrid por cada contacto recibido
- Dar al ADMIN control total sobre la transferencia de titularidad (venta interna y venta externa)
- Mantener el historial de anuncios con el estado `VENDIDA` correcto
- Onboarding automático del nuevo propietario vía invitación si no tiene cuenta

**Non-Goals:**
- Negociación o contratos dentro de la plataforma
- Pasarela de pago para la compra de la plaza
- Flujo de compra guiado para el interesado (eso es Change 6 / portal público)
- Gestión de escrituras o notaría

## Decisions

### 1. `ContactoInteresCompra` vinculado a `AnuncioVenta`, no a `PlazaParking`

**Decisión**: FK a `AnuncioVenta.Id`, no a `PlazaParking.Id`.

**Motivo**: el interesado responde a un anuncio concreto (con su precio y descripción), no a la plaza en abstracto. Si el propietario cancela el anuncio y lo vuelve a publicar con otro precio, los contactos del anuncio anterior deben quedar asociados a ese anuncio histórico. Esto preserva la trazabilidad.

**Alternativa descartada**: FK directa a `PlazaParking` — pierde el contexto del precio al que se mostró el anuncio.

### 2. Endpoint de transferencia como acción sobre la plaza, no sobre el anuncio

**Decisión**: `POST /api/v1/spots/{id}/transferencia`.

**Motivo**: la plaza es la entidad raíz de negocio. La transferencia implica cambiar `PlazaParking.PropietarioId`; el cierre del anuncio es un efecto secundario. Modelarlo desde la plaza hace la API más legible y consistente con el resto del dominio.

**Alternativa descartada**: `POST /api/v1/anuncios-venta/{anuncioId}/vender` — confunde el anuncio como entidad primaria, cuando en realidad el cambio crítico está en la plaza.

### 3. La transferencia acepta `nuevo_propietario_id` OR datos inline, nunca los dos

**Decisión**: si se envía `nuevo_propietario_id`, se usa el `PropietarioProfile` existente. Si se envían datos inline (`nuevo_propietario`), se crea uno nuevo. Los dos campos son mutuamente excluyentes; el servidor devuelve HTTP 400 si se envían ambos.

**Motivo**: simplifica la validación y evita ambigüedad. El ADMIN siempre sabe si el nuevo propietario ya está registrado o no.

### 4. No eliminar al propietario saliente automáticamente

**Decisión**: tras la transferencia el `PropietarioProfile` saliente permanece intacto. Si queda sin plazas, el ADMIN lo puede eliminar manualmente.

**Motivo**: el ADMIN puede querer conservar el historial del antiguo propietario (IBAN para liquidaciones pendientes, notas, etc.). La eliminación automática podría destruir información relevante. El endpoint `DELETE /api/v1/propietarios/{id}` ya valida que no tenga plazas, así que el flujo de limpieza es seguro cuando el ADMIN lo decida.

### 5. Notificación al propietario: email directo sin cola en MVP

**Decisión**: llamada directa a `IEmailService.SendAsync` en el handler del endpoint, sin cola de mensajes.

**Motivo**: el volumen de contactos de interés por plaza es bajo (pocos al día como máximo). Una cola de mensajes añade complejidad innecesaria en el MVP. Si el email falla, el contacto ya está guardado en BD y el ADMIN puede notificar manualmente.

## Risks / Trade-offs

- **Spam de contactos**: cualquier anónimo puede enviar contactos sin límite → Mitigación: añadir rate limiting por IP en el endpoint público (configurable en middleware ASP.NET Core). No implementado en MVP pero el endpoint está aislado y es fácil de proteger.
- **Email de notificación fallido**: si SendGrid devuelve error, el contacto está en BD pero el propietario no se entera → Mitigación: log de error en servidor; en el futuro se puede reintentar con Hangfire o similar. Aceptable en MVP.
- **Propietario saliente sin plazas queda huérfano**: el ADMIN puede olvidar limpiarlo → Riesgo cosmético; no afecta datos ni seguridad. El panel de ADMIN puede mostrar un aviso cuando un propietario tiene 0 plazas.

## Migration Plan

1. Crear migración EF Core `AddBuyerInterestAndOwnershipTransfer` con tabla `ContactosInteresCompra`.
2. No hay cambios en tablas existentes (solo se añade un estado `VENDIDA` que ya estaba en el enum de `AnuncioVenta`).
3. El endpoint de transferencia es nuevo; no rompe ningún cliente existente.
4. Despliegue: `dotnet ef database update` en Coolify antes de subir la nueva imagen de la API.
