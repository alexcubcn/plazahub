# Spec: angular-auth

## Purpose

Angular-side authentication: reactive `AuthService`, token storage, an HTTP interceptor with automatic refresh and concurrent-401 handling, and the login / accept-invitation page components.

---

## Requirements

### Requirement: AuthService manages authentication state
`AuthService` SHALL be a singleton Angular service (`providedIn: 'root'`) with the following public API:
- `login(email: string, password: string): Observable<void>` — calls `POST /api/v1/auth/login`, stores access token, emits new user state
- `logout(): Observable<void>` — calls `POST /api/v1/auth/logout`, clears local token, navigates to `/auth/login`
- `refreshToken(): Observable<string>` — calls `POST /api/v1/auth/refresh`, returns new access token
- `currentUser$: Observable<AuthUser | null>` — BehaviorSubject emitting the decoded user (null when logged out)
- `isAuthenticated(): boolean` — synchronous check of token presence and expiry
- `hasRole(role: string): boolean` — synchronous check against current user's role

`AuthUser` interface: `{ id: string; fullName: string; email: string; role: AppRole; parkingId: string | null }`.

`AppRole` type: `'SUPER_ADMIN' | 'ADMIN' | 'GESTOR' | 'PROPIETARIO' | 'INQUILINO'`.

#### Scenario: Successful login
- **WHEN** `AuthService.login('user@test.com', 'password')` is called and the API returns HTTP 200
- **THEN** the access token SHALL be stored in `localStorage` under the key `plazahub_access_token`, `currentUser$` SHALL emit the decoded user, and the Observable SHALL complete without error.

#### Scenario: Failed login
- **WHEN** `AuthService.login('user@test.com', 'wrong')` is called and the API returns HTTP 401
- **THEN** the Observable SHALL throw an error with the Spanish error message from the API. No token SHALL be stored.

#### Scenario: isAuthenticated with expired token
- **GIVEN** an access token stored in `localStorage` with `exp` in the past
- **WHEN** `AuthService.isAuthenticated()` is called
- **THEN** it SHALL return `false` and the stored token SHALL be cleared.

### Requirement: Access token stored in localStorage
The access token SHALL be stored in `localStorage` under the key `plazahub_access_token`. The token is read from storage on `AuthService` initialization and decoded with the native `atob` / JSON.parse approach (no external JWT library). If the stored token is expired at initialization, it SHALL be removed and `currentUser$` SHALL emit `null`.

### Requirement: Auth HTTP interceptor with automatic token refresh
The existing `apiUrlInterceptor` SHALL be replaced with a new `authInterceptor` that:
1. Reads the current access token from `AuthService`
2. Adds `Authorization: Bearer {token}` header to every request matching `/api/` (not to external URLs)
3. On 401 response: calls `AuthService.refreshToken()` once, retries the original request with the new token
4. If refresh also returns 401: clears auth state and navigates to `/auth/login`
5. Serializes concurrent 401s: if a refresh is already in flight, queues subsequent requests until the refresh completes (using a `BehaviorSubject<boolean>` as a mutex)

#### Scenario: Auto-refresh on 401
- **GIVEN** a user with an expired access token but valid refresh token cookie
- **WHEN** any API call returns HTTP 401
- **THEN** the interceptor SHALL call the refresh endpoint once, obtain a new token, and retry the original request transparently without user notification.

#### Scenario: Multiple concurrent 401s
- **GIVEN** 3 parallel requests all return HTTP 401 simultaneously
- **WHEN** the interceptor handles them
- **THEN** exactly ONE refresh request SHALL be sent to the API, and all 3 original requests SHALL be retried with the new token.

#### Scenario: Refresh failure redirects to login
- **GIVEN** a user whose refresh token has expired
- **WHEN** the interceptor calls the refresh endpoint and receives HTTP 401
- **THEN** `AuthService.logout()` SHALL be called (without the API call), `localStorage` SHALL be cleared, and the router SHALL navigate to `/auth/login`.

### Requirement: Login page component
A `LoginPageComponent` SHALL exist at route `/auth/login` with:
- Email input (type=email, required)
- Password input (type=password, required, toggle visibility)
- Submit button with loading state during API call
- Error message display (from API response)
- Redirect to role-appropriate portal on success: SUPER_ADMIN → `/superadmin`, ADMIN → `/admin`, GESTOR → `/gestor`, PROPIETARIO → `/propietario`, INQUILINO → `/inquilino`
- If accessed while already authenticated, redirect to the role portal immediately

#### Scenario: Successful login redirects to portal
- **GIVEN** an authenticated ADMIN user navigates to `/auth/login`
- **THEN** the browser SHALL redirect to `/admin` without showing the login form.

### Requirement: Invitation acceptance page component
An `AcceptInvitePageComponent` SHALL exist at route `/auth/invite/:token` with:
1. On load: calls `GET /api/v1/invitations/validate/:token` — shows error screen if invalid/expired
2. Shows email (read-only, from validation response) and form fields: `fullName`, `password`, `confirmPassword`
3. On submit: calls `POST /api/v1/invitations/accept`
4. On success: stores token and redirects to role portal (same logic as login)
