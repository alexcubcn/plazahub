---
name: git-commit-push
description: Hace commit de todos los cambios pendientes con mensaje convencional basado en el change de OpenSpec y hace push a origin. Se invoca automáticamente al final de /opsx:archive.
---

Commit de todos los cambios del working tree pendientes tras archivar un change de OpenSpec, y push a origin.

**Input**: El nombre del change recién archivado. Se usa para construir el mensaje de commit y localizar el proposal archivado.

## Pasos

1. **Verificar que hay cambios pendientes**

   Ejecuta:
   ```bash
   git status --short
   ```

   Si no hay ningún cambio (salida vacía), informa al usuario y detente.

2. **Construir el mensaje de commit**

   Busca el proposal archivado del change para extraer una descripción breve:
   ```bash
   find openspec/changes/archive -maxdepth 2 -name "proposal.md" | grep "<change-name>" | tail -1
   ```

   Lee el fichero y extrae el primer párrafo descriptivo (después del título `#`). Úsalo como cuerpo del mensaje.

   Reglas del prefijo convencional:
   - Si hay cambios en `src/` o `plazahub-web/src/` → usa `feat(<change-name>):`
   - Si solo hay cambios en `openspec/`, `tests/` o `CLAUDE.md` → usa `chore(<change-name>):`
   - Si hay cambios mixtos (src + openspec + tests) → usa `feat(<change-name>):`

   Formato final:
   ```
   feat(<change-name>): <resumen de una línea extraído del proposal>

   Co-Authored-By: Claude Sonnet 4.6 <noreply@anthropic.com>
   ```

3. **Revisar qué se va a stagear — NO stagear ficheros sensibles**

   Antes de `git add`, comprueba con `git status --short` que no hay ficheros como:
   - `.env`, `.env.*`, `*.local`
   - `secrets.*`, `credentials.*`, `*.pem`, `*.key`

   Si aparece alguno, advierte al usuario y excluye esos ficheros del stage. No los añadas nunca.

4. **Stage de todos los cambios**

   ```bash
   git add -A
   ```

   Ejecuta `git status --short` tras el stage para confirmación visual.

5. **Commit**

   Usa HEREDOC para preservar el formato multilínea:
   ```bash
   git commit -m "$(cat <<'EOF'
   feat(<change-name>): <resumen>

   Co-Authored-By: Claude Sonnet 4.6 <noreply@anthropic.com>
   EOF
   )"
   ```

6. **Push**

   ```bash
   git push
   ```

   Si falla por rama sin upstream, ejecuta:
   ```bash
   git push -u origin main
   ```

7. **Mostrar resultado**

   Muestra:
   - Hash corto del commit
   - Número de ficheros cambiados
   - Confirmación de push (`origin/main` actualizado)

## Notas

- Esta skill se llama automáticamente desde `/opsx:archive` al finalizar el archive. No hace falta invocarla manualmente salvo para ponerse al día con commits pendientes.
- Si hay cambios de más de un change (porque se acumularon varios sin commitear), incluye todos en el commit con el nombre del change más reciente. Informa al usuario de que el commit agrupa N changes.
- El push es siempre a `origin main`. Si el proyecto usa otra rama base, el usuario debe ajustar la skill.
