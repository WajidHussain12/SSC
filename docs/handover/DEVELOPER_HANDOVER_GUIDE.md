# Developer Handover Guide

## Solution Structure

- `SSC.Domain`: entities, constants, domain-level types.
- `SSC.Application`: CQRS features, DTOs, validators, interfaces, result models.
- `SSC.Persistence`: EF Core DbContext, services, Identity, integrations, options, repositories.
- `SSC.API`: API controllers, authentication, SignalR hubs, DI wiring, middleware.
- `SSC.Web`: MVC controllers, typed API clients, views, local static assets.

## Architecture Rule

Maintain this flow:

`MVC -> Typed HttpClient -> API Controller -> MediatR -> Handler -> Service/DbContext`

Do not call Application handlers directly from MVC. Keep API controllers thin and free of business logic.

## Where To Add New Work

- New CQRS feature: `SSC.Application/Features/<Area>/<Feature>`
- New command/query handler: `Handlers/CommandHandlers` or `Handlers/QueryHandlers`
- New DTO: feature `DTOs` folder
- New validator: feature `Validators` folder
- New application interface: `SSC.Application/Interfaces`
- New persistence implementation: `SSC.Persistence/Services`
- New API endpoint: `SSC.API/Controllers`
- New MVC page: `SSC.Web/Areas/<Area>/Controllers` and `Views`
- New permission/menu item: use existing seed and permission/menu foundation; migration is not required unless schema changes.

## Local Configuration

Use environment variables or user-secrets for local secrets. Required keys usually include:

- `ConnectionStrings:SSC_ConnectionString`
- `JwtSettings:Key`
- `JwtSettings:Issuer`
- `JwtSettings:Audience`
- `SeedSettings:AdminEmail`
- `SeedSettings:AdminPassword`

Never commit real values.

## Build

```powershell
dotnet restore SSC.sln
dotnet build SSC.sln
```

Expected result: 0 warnings and 0 errors.

## Publish

```powershell
dotnet publish SSC.API/SSC.API.csproj -c Release -o artifacts/publish/SSC.API
dotnet publish SSC.Web/SSC.Web.csproj -c Release -o artifacts/publish/SSC.Web
```

## Migration Safety

Do not create a migration unless a domain/schema change is approved. Before adding a migration:

1. Explain why it is required.
2. List exact entity/table changes.
3. Explain risk and rollback.
4. Get approval.

Current baseline migration: `20260501120504_InitialCreate`.

## Testing Workflow

Minimum regression:

1. Admin login/logout.
2. Admin master/user pages.
3. BMU Staff sample registration with Barcode/CN.
4. Project Manager assignment.
5. Rider pickup/depart/arrive.
6. Lab Staff receipt.
7. Lab report ready/upload/finalize.
8. Notification log creation.
9. Dashboards/reports/tracking.
10. Unauthorized access checks.

## Security Rules

- Do not log passwords, JWTs, API keys, provider tokens, or full connection strings.
- Keep uploads outside source-controlled paths.
- Enforce file upload extension/size checks.
- Keep Swagger/CORS safe in production.
- Keep seed disabled in production.
- Treat previously exposed development secrets as compromised.

## Common Troubleshooting

- Login fails: verify Admin user active, role assigned, JWT settings, and Identity password.
- API 401: check JWT issuer/audience/key and token expiration.
- API 403: check role/permission/scoping.
- Upload fails: check file size, extension, folder permissions, and storage config.
- Reports slow: check date filters, pagination, row limits, and query plans before adding indexes.

