# Credenciales de prueba — Aparkio

Acceso a la aplicación desplegada: **https://aparkio-web.onrender.com**

> Las cuentas de demostración pertenecen al parking **"Barcelona"** (datos de seed).
> El primer arranque en Render puede tardar ~30 segundos en responder (plan gratuito, el servicio hiberna).

---

## Roles y accesos

### ADMIN — Administrador del parking

| Campo       | Valor                  |
|-------------|------------------------|
| Email       | `admin1@example.com`   |
| Contraseña  | `Admin123!`            |
| Portal      | Panel de administración del parking Barcelona |

Puede gestionar propietarios, plazas, contratos, pagos, comunicados, incidencias, configuración y reporting.

---

### GESTOR — Gestor de garita

| Campo       | Valor                   |
|-------------|-------------------------|
| Email       | `gestor1@example.com`   |
| Contraseña  | `Gestor123!`            |
| Portal      | Portal de garita |

Puede abrir/cerrar turnos, registrar cobros, gestionar incidencias y consultar el calendario de visitas.

---

### PROPIETARIO — Propietario de plaza (×3)

| Nombre           | Email                        | Contraseña        | Plazas asignadas        |
|------------------|------------------------------|-------------------|-------------------------|
| Joan Puig Roca   | `joan.puig@example.com`      | `Propietario123!` | A-01, A-02, A-03, A-04  |
| Marta Solà Ferrer| `marta.sola@example.com`     | `Propietario123!` | B-01, B-02, B-03, B-04  |
| Carles Vidal Mas | `carles.vidal@example.com`   | `Propietario123!` | C-01, C-02, C-03, C-04  |

Pueden consultar sus plazas, contratos, pagos y participar en la comunidad.

---

### INQUILINO — Arrendatario

| Campo       | Valor                      |
|-------------|----------------------------|
| Email       | `inquilino1@example.com`   |
| Contraseña  | `Inquilino123!`            |
| Nombre      | Pere Garriga Font          |
| Contrato    | Plaza A-04 · 120 €/mes · activo desde 01/09/2025 |

Puede consultar su contrato, pagos, comunicados e incidencias. También puede reservar citas de garita.

---

## Datos de demo incluidos en el seed

- **Parking**: Barcelona · 3 plantas (-2, -1, 0)
- **12 plazas** con estados variados: Disponible, En venta, Alquilada, Uso propio, Mantenimiento
- **3 anuncios de venta** activos (plazas A-03, B-03, C-03)
- **1 contrato activo** (plaza A-04 · inquilino Pere Garriga)
- **Configuración de comunidad**, categorías de gasto y planos de planta incluidos
