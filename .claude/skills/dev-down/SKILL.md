---
name: dev-down
description: Para el stack local de PlazaHub levantado con /dev-up (API .NET, Angular, Postgres). Usa cuando el usuario quiera parar los servicios de la prueba local.
---

Ejecuta `scripts/dev-down.sh` desde la raíz del repo:

```bash
./scripts/dev-down.sh
```

Esto detiene el proceso de la API .NET y de Angular (vía `.dev/*.pid`, con `lsof` como red de seguridad por puerto), y hace `docker compose down` para Postgres — el volumen de datos se conserva, así que el siguiente `/dev-up` arranca con el seed ya aplicado.

Reporta al usuario lo que el script imprime (qué se detuvo). No hace falta pedir confirmación — es una operación local y reversible.
