# Registro de IA — Aparkio

Documentación del uso de inteligencia artificial en el desarrollo de Aparkio, tal como se define en los requisitos del programa LIDR. Cubre herramientas, modelos, contexto avanzado, flujo de trabajo, prompts representativos y criterio humano aplicado en cada fase.

---

## 1. Herramientas y modelos utilizados

| Herramienta | Uso principal |
|---|---|
| **Claude Code** (CLI de Anthropic) | Herramienta principal de desarrollo: generación de código, refactoring, diseño de arquitectura, escritura de tests y revisión de implementaciones |
| **Claude Sonnet 4.6** | Modelo base durante todo el proyecto. Usado directamente desde Claude Code |
| **OpenSpec** | Framework de workflow spec-driven construido sobre Claude Code: gestiona el ciclo propose → design → apply → archive |

**Contexto persistente entre sesiones:**  
Se mantuvo un archivo `CLAUDE.md` en la raíz del repositorio con instrucciones de arquitectura, decisiones de diseño, secuencia de changes y convenciones del proyecto. Este archivo fue leído automáticamente por Claude Code al inicio de cada sesión, eliminando la necesidad de reintroducir contexto en cada conversación.

---

## 2. Contexto avanzado

### CLAUDE.md como fuente de verdad del proyecto

Desde el primer change, `CLAUDE.md` documentó:

- Stack tecnológico y decisiones de arquitectura irrevocables
- Los 6 roles del sistema y su jerarquía
- Los estados válidos de cada entidad y sus transiciones permitidas
- La secuencia de 20+ changes ordenada por dependencias de dominio
- Reglas operativas para Claude: "nunca ejecutar `/opsx:apply` sin confirmación explícita", "siempre usar SendGrid, nunca Resend", "verificar en browser antes de marcar una tarea de UI como completada"

Esto permitió que el modelo tomase decisiones de implementación coherentes con el diseño global sin necesidad de reexplicarlo en cada sesión.

### Sistema de memoria persistente

Claude Code mantiene un directorio de memoria (`~/.claude/projects/.../memory/`) con ficheros Markdown que persisten entre conversaciones:

- `user_profile.md` — perfil del desarrollador y preferencias de trabajo
- `project_plazahub.md` — estado actual del proyecto, decisiones tomadas
- `feedback_*.md` — correcciones de comportamiento acumuladas (ej: "responder siempre en español", "nunca Resend", "verificar en browser obligatoriamente")
- `project_*.md` — acuerdos específicos (estrategia de tests, dominio y rebrand, despliegue)

### OpenSpec — workflow spec-driven

Cada funcionalidad del proyecto pasó por un ciclo estructurado de cuatro artefactos antes de que se escribiese una línea de código:

```
/opsx:propose  →  proposal.md  (qué y por qué)
                   design.md    (cómo: entidades, endpoints, componentes Angular)
                   tasks.md     (checklist implementable, task a task)
                   specs/*.md   (especificaciones formales de capability)

/opsx:apply    →  implementación task a task, marcando [x] al completar cada una
/opsx:archive  →  mueve el change a archivo histórico + sync de specs + commit + push
```

Todos los artefactos de los 35 changes están en `openspec/changes/archive/`.

---

## 3. Flujo de trabajo

El proyecto se desarrolló en **35 changes OpenSpec** organizados en fases, desde la infraestructura base hasta las mejoras visuales finales. El flujo típico de cada change:

1. **Propuesta**: descripción en lenguaje natural de qué construir y por qué, incluyendo contexto de dependencias con changes anteriores
2. **Design**: el modelo generaba la arquitectura detallada (entidades EF Core, endpoints REST, contratos Angular), que se revisaba y ajustaba antes de implementar
3. **Apply**: implementación task a task con confirmación explícita antes de empezar; pausas ante ambigüedades o decisiones no cubiertas por el diseño
4. **Archive**: una vez verificado en browser (para cambios de UI) o mediante tests (para lógica de negocio), se archivaba el change con commit convencional y push

**Principio clave:** el modelo nunca implementaba sin un design aprobado, y nunca archivaba sin verificación. Estos guardrails estaban codificados en `CLAUDE.md` y se aplicaban consistentemente.

---

## 4. Prompts representativos

Se presentan 5 prompts o descripciones de change que capturan las fases más relevantes del desarrollo. Se han extraído de los artefactos `proposal.md` archivados.

---

### Prompt 1 — Arquitectura base (`parking-foundation`)

**Fase:** Infraestructura · **Fecha:** agosto 2026

**Descripción dada a OpenSpec:**

> *"PlazaHub no tiene ninguna estructura de proyecto. Antes de construir cualquier funcionalidad de dominio es necesario establecer los cimientos: la solución .NET organizada como modular monolith, la conectividad con PostgreSQL mediante EF Core, la infraestructura de API con Swagger, y los servicios transversales de email (SendGrid) y logging. Este change habilita todos los changes posteriores."*

**Qué generó el modelo:**
- Estructura de solución en 6 proyectos (Api / Application / Domain / Infrastructure / SharedKernel / Tests)
- `AppDbContext` con configuración EF Core y convenciones de nombrado snake_case
- Middleware global de errores con respuestas JSON estandarizadas `ApiResponse<T>`
- Integración de SendGrid con abstracción `IEmailService`
- `docker-compose.yml` para PostgreSQL en desarrollo

**Criterio humano aplicado:**  
La decisión de usar un monolito modular (en lugar de microservicios) fue del desarrollador, basada en el contexto: un MVP para un único parking. El modelo propuso la separación en capas y las convenciones de código; el desarrollador validó que se ajustaban a las restricciones de hosting (Coolify en Hetzner) antes de aprobar el design.

---

### Prompt 2 — Identidad, roles y sistema de invitaciones (`auth-identity-rbac`)

**Fase:** Dominio · **Fecha:** agosto 2026

**Descripción dada a OpenSpec:**

> *"Sin autenticación, ningún endpoint de la API puede identificar quién hace la llamada ni qué puede hacer. Los cinco portales (propietario, inquilino, gestor, admin, superadmin) requieren un usuario autenticado con un rol específico. Este change establece la capa de identidad completa — prerequisito bloqueante para toda la lógica de negocio posterior."*

**Qué generó el modelo:**
- `ApplicationUser` extendiendo ASP.NET Identity con `full_name`, `parking_id` y rol activo
- JWT Bearer con refresh tokens rotativos persistidos en base de datos
- 5 roles (`SUPER_ADMIN`, `ADMIN`, `GESTOR`, `PROPIETARIO`, `INQUILINO`) con guards en endpoints
- Sistema de invitaciones (`InvitacionRegistro`) con token UUID y expiración de 72h
- Guards de Angular (`authGuard`, `roleGuard`) y HTTP interceptor para refresco automático

**Criterio humano aplicado:**  
El modelo propuso inicialmente almacenar el refresh token en `localStorage`. El desarrollador rechazó esto por motivos de seguridad (XSS) y lo redirigió a cookie HttpOnly. También fue el desarrollador quien definió el modelo de delegación gestor-por-plaza (en lugar de gestor-por-parking global), que era una decisión de producto no obvia.

---

### Prompt 3 — Pagos de alquiler con doble flujo de estados (`payment-control`)

**Fase:** Dominio financiero · **Fecha:** agosto 2026

**Descripción dada a OpenSpec:**

> *"Con los contratos de alquiler activos y los turnos del gestor operativos, el siguiente paso crítico es registrar y controlar el flujo de pagos mensuales: el sistema necesita saber qué inquilinos han pagado, cómo, cuándo, y que el propietario ha recibido ese dinero. Sin esto no hay trazabilidad financiera ni base para recibos."*

**Qué generó el modelo:**
- Entidad `PagoAlquiler` con dos máquinas de estado separadas según método:
  - Efectivo: `PENDIENTE → EN_GARITA → ENTREGADO_PROPIETARIO`
  - Bizum manual: `PENDIENTE → NOTIFICADO_POR_INQUILINO → CONFIRMADO`
- Índice único parcial `(contrato_id, periodo)` para evitar pagos duplicados
- Generación de recibo PDF con QuestPDF (`GET /api/v1/pagos/{id}/recibo`)
- Campo `stripe_payment_id` nullable reservado para integración futura

**Criterio humano aplicado:**  
La decisión de no integrar Stripe en el MVP fue del desarrollador (reducir complejidad y tiempo de desarrollo). El modelo implementó la arquitectura preparada para Stripe (`stripe_payment_id` reservado, flujo de estados compatible) siguiendo esa restricción. El desarrollador también definió los estados de Bizum: el modelo propuso solo dos estados y el desarrollador añadió `NOTIFICADO_POR_INQUILINO` como estado intermedio explícito, que refleja el flujo real del parking.

---

### Prompt 4 — Suite de tests antes del despliegue (`backend-testing`)

**Fase:** Calidad · **Fecha:** noviembre 2026

**Descripción dada a OpenSpec:**

> *"El proyecto lleva 19 changes implementados sin ninguna cobertura de tests automatizados, lo que hace que el enum refactor, el rebrand y el despliegue al MVP tengan un riesgo de regresión no controlado. Añadir tests unitarios de dominio y tests de integración de endpoints antes de esas operaciones garantiza que los invariantes de negocio críticos (máquinas de estado de pagos, validaciones de turno, flujo de recuperación de contraseña) quedan documentados y protegidos."*

**Qué generó el modelo:**
- `ParkingHub.Tests.Unit`: 23 tests unitarios de lógica de dominio puro (sin dependencias externas)
- `ParkingHub.Tests.Integration`: 21 tests de integración con `WebApplicationFactory<Program>` y Testcontainers (PostgreSQL real)
- Infraestructura de tests: `IntegrationTestBase` con seed de datos reutilizable, `AuthHelper` para tokens de prueba por rol, aislamiento por base de datos de test (`plazahub_test`)

**Criterio humano aplicado:**  
La decisión de hacer los tests en este punto del proyecto (change 20, no desde el principio) fue del desarrollador, con la justificación de que el dominio era volátil durante las primeras fases. El desarrollador priorizó los tests sobre las máquinas de estado de pagos y los invariantes de turno por ser los más críticos para el negocio. El modelo propuso inicialmente usar SQLite in-memory para los tests de integración; el desarrollador insistió en Testcontainers con PostgreSQL real para garantizar paridad con producción.

---

### Prompt 5 — Mejoras visuales y animaciones (`ui-polish` + `spot-photos`)

**Fase:** UX / Frontend · **Fecha:** noviembre 2026

**Descripción dada a OpenSpec (ui-polish):**

> *"Los portales de Aparkio son funcionales pero visualmente estáticos: las tarjetas no reaccionan al hover, las transiciones entre estados son instantáneas y la experiencia de usuario no llega al nivel de la referencia acordada (JustPark.com). La aplicación usa Angular Material M3 casi sin modificaciones sobre los tokens de marca, lo que da un aspecto genérico que no transmite la confianza y modernidad que el producto necesita para el MVP."*

**Qué generó el modelo:**
- Tokens CSS de movimiento (`--ph-transition-*`, `--ph-easing-*`) en el design system global
- Micro-interacciones: elevación + `translateY` al hover en tarjetas, animaciones de entrada en listas (stagger)
- Spinner SVG personalizado con icono de coche/garaje animado
- Portal header con slideshow Ken Burns: fotografías reales del parking con transición suave (12s por imagen, 2.5s de fade, zoom `scale(1.08)→scale(1.00)`)
- Layout de sidenav con flex column (corrección del bug de solapamiento del footer)

**Criterio humano aplicado (sesión real):**  
Durante la implementación, el desarrollador rechazó en tiempo real varias propuestas del modelo mediante capturas de pantalla y feedback directo:
- *"Se ve demasiado cuadrado sin ningún estilo atractivo"* → ajuste de `border-radius: 16px` y margin tipo card en el header
- *"Las imágenes no se ven correctamente"* → revert del zoom inicial de `scale(0.93)` que distorsionaba las fotos
- *"La velocidad de la animación es demasiado rápida"* → ajuste de 8s a 20s en la animación Ken Burns

Este ciclo de feedback visual es representativo del trabajo en fases de UX: el modelo genera una primera aproximación funcional, el desarrollador evalúa en browser y ajusta iterativamente.

---

## 5. Criterio humano

A lo largo del proyecto, el desarrollador tomó las siguientes decisiones que el modelo no podría haber tomado por sí solo:

| Decisión | Razonamiento |
|---|---|
| **Monolito modular** (vs microservicios) | Escala correcta para un MVP; complejidad operacional justificada solo en fases posteriores |
| **Multi-tenancy por subdominio** (vs base de datos separada) | Coste de infraestructura reducido; suficiente aislamiento para el MVP |
| **Sin Stripe en MVP** | Eliminar dependencia de pasarela de pago en la fase de validación; los pagos en efectivo son la realidad del cliente actual |
| **Bizum manual** (no automático) | El parking opera con Bizum de persona a persona; no existe una API de Bizum empresarial viable en España para el MVP |
| **Rol VIGILANTE** añadido como 6º rol | Requerimiento real del parking de Barcelona que emergió durante el desarrollo; no estaba en el diseño inicial |
| **Tests con Testcontainers** (vs SQLite in-memory) | Garantizar paridad con PostgreSQL en producción; decisión de calidad sobre comodidad |
| **Rebrand a Aparkio** | Decisión de marca tomada a mitad del proyecto; el nombre ParkingHub era demasiado genérico |
| **Dominio aparkio.com** | Registrado en Namecheap; disponible y alineado con el posicionamiento del producto |
| **OpenSpec como workflow** | Decisión de adoptar un framework spec-driven desde el primer change para mantener coherencia a lo largo de 35 cambios a lo largo de varios meses |

---

## 6. Reflexión sobre el proceso

El valor diferencial de este enfoque no fue usar IA para generar código más rápido, sino usar IA para **mantener la coherencia arquitectónica** a lo largo de un proyecto de larga duración con múltiples sesiones de trabajo.

Sin el `CLAUDE.md` y el sistema de memoria persistente, cada sesión empezaría desde cero y el modelo tomaría decisiones incongruentes con las anteriores. Con ellos, el modelo actuó como un colaborador técnico que "recordaba" las decisiones de diseño, las restricciones del negocio y los acuerdos de sesiones anteriores.

El criterio humano fue determinante en dos tipos de momentos:

1. **Decisiones de producto** (qué construir, qué dejar para post-MVP, cómo funcionan las reglas de negocio reales): el modelo no tiene acceso al cliente ni al contexto de mercado.

2. **Validación visual e iterativa** (cómo se siente la experiencia en el browser): las herramientas de IA no pueden ver la pantalla ni percibir si un componente "se siente bien" — eso requirió capturas, feedback concreto y ciclos de ajuste.
