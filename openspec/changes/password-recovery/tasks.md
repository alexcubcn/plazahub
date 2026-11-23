## 1. Dominio y migración

- [ ] 1.1 Crear entidad `PasswordResetToken` en `src/ParkingHub.Domain/Auth/`: campos `Id`, `UserId`, `TokenHash`, `ExpiresAt`, `UsedAt?`, `CreatedAt`
- [ ] 1.2 Añadir `DbSet<PasswordResetToken> PasswordResetTokens` a `AppDbContext`
- [ ] 1.3 Configurar entidad en `AppDbContext.OnModelCreating`: índice en `TokenHash`, FK a `AspNetUsers`
- [ ] 1.4 Crear migración EF Core `AddPasswordResetTokens` y aplicarla

## 2. Backend — Endpoints de recuperación

- [ ] 2.1 Añadir `POST /api/v1/auth/forgot-password` (AllowAnonymous) en `AuthController`: busca usuario por email, invalida tokens anteriores, crea `PasswordResetToken` (hash con `tokenService.HashToken`), envía email via `IEmailService`, siempre devuelve HTTP 200
- [ ] 2.2 Crear `PasswordResetEmailBuilder` en `src/ParkingHub.Infrastructure/Email/`: construye `EmailMessage` con asunto "Recupera tu contraseña — PlazaHub" y cuerpo HTML con el link `{Frontend:BaseUrl}/auth/reset-password?token={raw}`
- [ ] 2.3 Añadir `POST /api/v1/auth/reset-password` (AllowAnonymous) en `AuthController`: valida coincidencia de contraseñas, busca token por hash, verifica no expirado ni usado, usa `userManager.GeneratePasswordResetTokenAsync` + `userManager.ResetPasswordAsync`, marca `UsedAt`, devuelve 200 o 400 con mensaje en español

## 3. Backend — Endpoint de cambio de contraseña

- [ ] 3.1 Añadir `POST /api/v1/auth/change-password` (Authorize) en `AuthController`: valida coincidencia de contraseñas, usa `userManager.ChangePasswordAsync` con `currentPassword`, devuelve 200 o 400 con mensaje en español
- [ ] 3.2 Añadir DTOs en `AuthController`: `ForgotPasswordRequest`, `ResetPasswordRequest`, `ChangePasswordRequest`

## 4. Frontend — Páginas de autenticación

- [ ] 4.1 Crear `ForgotPasswordComponent` en `plazahub-web/src/app/auth/forgot-password/`: formulario de email, llama `POST /api/v1/auth/forgot-password`, muestra mensaje de confirmación
- [ ] 4.2 Crear `ResetPasswordComponent` en `plazahub-web/src/app/auth/reset-password/`: lee `token` del query param, formulario de nueva contraseña + confirmación, llama `POST /api/v1/auth/reset-password`, muestra confirmación o error
- [ ] 4.3 Crear `ChangePasswordComponent` en `plazahub-web/src/app/auth/change-password/`: formulario de tres campos, llama `POST /api/v1/auth/change-password`, muestra confirmación
- [ ] 4.4 Registrar las tres rutas en `auth.routes.ts`: `forgot-password`, `reset-password`, `change-password` (esta última con `authGuard`)
- [ ] 4.5 Añadir enlace "¿Olvidaste tu contraseña?" en `LoginComponent` apuntando a `/auth/forgot-password`

## 5. Frontend — Enlace en portales

- [ ] 5.1 Añadir enlace a "Cambiar contraseña" (`/auth/change-password`) en el sidenav o menú de usuario del portal **propietario** (`propietario-shell.ts`)
- [ ] 5.2 Añadir enlace a "Cambiar contraseña" en el sidenav del portal **inquilino** (`inquilino-shell.ts`)
- [ ] 5.3 Añadir enlace a "Cambiar contraseña" en el sidenav del portal **gestor** (`gestor-shell.ts`)
- [ ] 5.4 Añadir enlace a "Cambiar contraseña" en el sidenav del portal **vigilante** (`vigilante-shell.ts`)
- [ ] 5.5 Añadir enlace a "Cambiar contraseña" en el sidenav del portal **admin** (`admin-shell.ts`)

## 6. Verificación

- [ ] 6.1 Verificar en browser: flujo completo forgot-password → email (simular token en logs API o Swagger) → reset-password → login con nueva contraseña
- [ ] 6.2 Verificar en browser: change-password desde portal propietario → confirmación → login con nueva contraseña
- [ ] 6.3 Verificar que token expirado devuelve error legible en la página reset-password
- [ ] 6.4 Verificar que enlace "¿Olvidaste tu contraseña?" aparece en la página de login
