# OrderApp

A small order-processing application built to practice end-to-end .NET development.

## Tech stack
- ASP.NET Core Web API (.NET 10), controllers, dependency injection
- EF Core with Azure SQL
- Azure Functions (isolated worker): HTTP trigger -> storage queue -> queue trigger
- React + TypeScript (Vite) front end
- xUnit + Moq unit tests
- GitHub Actions CI/CD deploying to Azure App Service

## Structure
- `OrderApp.Server`: API, services, EF Core data layer
- `OrderApp.client`: React front end
- `OrderApp.Functions`: Azure Functions
- `OrderApp.Server.Tests`: unit tests

## Endpoints
- `POST /api/orders` : place an order (body: `{ "email": "..." }`)
- `GET /api/orders/{id}` : look up an order

## Run locally
1. Set the `OrderDb` connection string (LocalDB, or user secrets for Azure SQL).
2. `dotnet ef database update --project OrderApp.Server`
3. Run `OrderApp.Server` from Visual Studio (starts the React client too).
4. Tests: `dotnet test`

## Design notes
- Services depend on interfaces, so tests use mocks and stubs.
- Async end to end with `CancellationToken` flowing from controller to data access.
- CI runs build and tests on every PR; merging to `main` deploys.
- Azure Function returns 202 and processes email via a queue (at-least-once delivery; handler should be idempotent).

## Possible improvements
- Global exception handling middleware, managed identity instead of SQL password
- Deploy the Function App from the pipeline, add Application Insights dashboards
