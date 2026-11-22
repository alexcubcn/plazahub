# Spec: spot-detail-pages

## Purpose

Páginas de detalle del catálogo público: ficha de plaza en alquiler con formulario placeholder, ficha de plaza en venta con formulario funcional de contacto, página placeholder de Aparcar ahora, y SEO en fichas.

---

## Requirements

### Requirement: Ficha de detalle de plaza en alquiler

El sistema SHALL disponer de una página Angular en `/plazas/alquiler/{id}` que muestre el detalle completo de una plaza disponible. El layout SHALL seguir este orden vertical: galería de fotos (o imagen placeholder), características completas (número, planta, dimensiones, tipos vehículo, descripción), y formulario funcional de solicitud de alquiler (nombre, email, teléfono, mensaje opcional).

#### Scenario: Ficha de alquiler muestra datos completos de la plaza

- **WHEN** el usuario accede a `/plazas/alquiler/{id}`
- **THEN** la página muestra la galería, las características y el formulario funcional sin errores

#### Scenario: Ficha muestra formulario de solicitud en lugar de placeholder
- **WHEN** un visitante accede a la ficha de una plaza en estado `DISPONIBLE`
- **THEN** la sección inferior muestra un formulario funcional de solicitud de alquiler (nombre, email, teléfono, mensaje opcional), no el mensaje "Próximamente"

#### Scenario: Plaza no encontrada o no disponible

- **WHEN** el usuario accede a `/plazas/alquiler/{id}` y la plaza no existe o no está en estado `DISPONIBLE`
- **THEN** la página muestra un mensaje de error amigable y un enlace para volver al listado

### Requirement: Ficha de detalle de plaza en venta

El sistema SHALL disponer de una página Angular en `/plazas/comprar/{id}` que muestre el detalle completo de una plaza en venta. El layout es idéntico al de alquiler excepto que el formulario es el de `ContactoInteresCompra` **funcional**: campos `nombre`, `email`, `telefono` (requeridos) y `mensaje` (opcional). Al enviar, el formulario hace `POST /api/v1/anuncios-venta/{anuncioId}/contactos` con los datos del interesado. Si la petición tiene éxito, muestra un mensaje de confirmación en lugar del formulario.

#### Scenario: Envío correcto del formulario de interés de compra

- **WHEN** el usuario rellena los campos obligatorios y hace click en "Enviar consulta"
- **THEN** el sistema hace `POST /api/v1/anuncios-venta/{anuncioId}/contactos`, la página muestra "Tu consulta ha sido enviada. El propietario se pondrá en contacto contigo." y el formulario desaparece

#### Scenario: Validación del formulario — email inválido

- **WHEN** el usuario introduce un email con formato inválido y hace click en "Enviar consulta"
- **THEN** el formulario muestra el error de validación en el campo email sin enviar la petición

#### Scenario: Error de servidor al enviar el formulario

- **WHEN** el servidor devuelve HTTP 4xx o 5xx al enviar el formulario
- **THEN** la página muestra un mensaje de error genérico "Ha ocurrido un error. Inténtalo de nuevo más tarde." sin reiniciar el formulario

#### Scenario: Plaza no encontrada o no en venta

- **WHEN** el usuario accede a `/plazas/comprar/{id}` y la plaza no existe o no está en estado `EN_VENTA`
- **THEN** la página muestra un mensaje de error amigable y un enlace para volver al listado

### Requirement: SEO básico en páginas de detalle

El sistema SHALL establecer `<title>`, `og:title`, `og:description` y `og:image` dinámicamente para cada ficha de detalle usando los datos de la plaza y la foto principal. El `og:image` apunta a la URL de la foto principal de la plaza (o a una imagen de placeholder del parking si no tiene foto).

#### Scenario: og:image con foto de la plaza

- **WHEN** el usuario accede a `/plazas/comprar/{id}` y la plaza tiene foto
- **THEN** la metaetiqueta `og:image` apunta a la URL de la primera foto de la plaza

#### Scenario: og:image sin foto de la plaza

- **WHEN** la plaza no tiene fotos
- **THEN** `og:image` apunta a la imagen placeholder del parking

### Requirement: Página placeholder Aparcar ahora

El sistema SHALL disponer de una página Angular en `/aparcar-ahora` que muestra únicamente un mensaje placeholder: "Próximamente — Aparcar ahora". Esta ruta es accesible directamente por URL incluso cuando el módulo FLEX no está activo, aunque el enlace del header no se muestre. La funcionalidad real se implementa en Change 12.

#### Scenario: Acceso directo a /aparcar-ahora

- **WHEN** el usuario accede directamente a `/aparcar-ahora` (independientemente del estado de FLEX)
- **THEN** la página muestra el mensaje placeholder sin errores
