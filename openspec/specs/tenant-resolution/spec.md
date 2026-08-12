# Capability: tenant-resolution

## Purpose

Defines how the current tenant (parking) is resolved on every incoming request. A middleware reads the `Host` header subdomain to identify the parking and populates a scoped context (`ICurrentParkingContext`) for use throughout the request pipeline. A local-development fallback using an `X-Parking-Slug` header is also specified.

## Requirements

### Requirement: Tenant resolved from subdomain via middleware
A `TenantResolutionMiddleware` SHALL run early in the ASP.NET Core pipeline (after routing, before authorization) and resolve the current `Parking` from the `Host` request header: it SHALL extract the first label before the first dot (ignoring a leading `www`) as the `slug`, look up the matching `Parking`, and populate a scoped `ICurrentParkingContext` (`ParkingId`, `Slug`) for the remainder of the request. Routes under `/api/v1/parkings` and other `SUPER_ADMIN`-only, tenant-independent routes SHALL be excluded from tenant resolution.

#### Scenario: Request resolves known tenant
- **GIVEN** a `Parking` with `slug: "barcelona"` exists
- **WHEN** a request arrives with `Host: barcelona.plazahub.com`
- **THEN** `ICurrentParkingContext.ParkingId` SHALL be set to that parking's `id` for the duration of the request.

#### Scenario: Request with unknown subdomain in production
- **GIVEN** no `Parking` with `slug: "desconocido"` exists
- **WHEN** a request arrives with `Host: desconocido.plazahub.com` in the `Production` environment
- **THEN** the response SHALL be HTTP 404.

#### Scenario: SUPER_ADMIN routes bypass tenant resolution
- **WHEN** a request arrives for `POST /api/v1/parkings`
- **THEN** the middleware SHALL NOT require a resolved tenant, regardless of the `Host` header.

### Requirement: Local development fallback without real subdomains
When running in the `Development` environment and the `Host` header is `localhost` (with or without port) or an IP address, the middleware SHALL read an optional `X-Parking-Slug` header to resolve the tenant. If the header is absent, it SHALL fall back to a default seeded parking with `slug: "barcelona"`. This fallback SHALL be ignored outside `Development` — in all other environments the tenant SHALL always be resolved from the real `Host` header.

#### Scenario: Local request without X-Parking-Slug header
- **GIVEN** the API runs in `Development` and a `Parking` with `slug: "barcelona"` was seeded
- **WHEN** a request arrives with `Host: localhost:5001` and no `X-Parking-Slug` header
- **THEN** `ICurrentParkingContext.ParkingId` SHALL resolve to the seeded `barcelona` parking.

#### Scenario: Local request with explicit X-Parking-Slug header
- **GIVEN** the API runs in `Development` and a second `Parking` with `slug: "otro-parking"` exists
- **WHEN** a request arrives with `Host: localhost:5001` and header `X-Parking-Slug: otro-parking`
- **THEN** `ICurrentParkingContext.ParkingId` SHALL resolve to `otro-parking`.

#### Scenario: X-Parking-Slug header ignored in production
- **GIVEN** the API runs in `Production`
- **WHEN** a request arrives with header `X-Parking-Slug: barcelona` but `Host: unknown.plazahub.com`
- **THEN** the middleware SHALL resolve the tenant from `Host`, not from `X-Parking-Slug`, and respond HTTP 404 since the tenant is unknown.
