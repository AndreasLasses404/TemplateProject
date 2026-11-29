# TemplateProject

Testing to see if Forseti picks up a PR

A .NET 10 minimal API template following REST conventions, SOLID, and Clean Architecture.

## Projects

- **TemplateProject.Domain** — entities and business invariants. No dependencies.
- **TemplateProject.Contracts** — request/response DTOs (DataAnnotations-validated). No dependencies.
- **TemplateProject.Application** — all business logic, as one query (reads) or service (writes) class per endpoint, organized into top-level `Queries/`, `Services/`, and `Repositories/` folders (one subfolder per feature under `Queries`/`Services`). Depends on Domain + Contracts; `Repositories/` holds the interfaces Infrastructure implements (Dependency Inversion).
- **TemplateProject.Infrastructure** — EF Core + PostgreSQL repository implementations, DbContext, migrations.
- **TemplateProject.Api** — minimal API endpoints (one class per endpoint, auto-registered via `IEndpoint`), Swagger, validation, DI wiring, `Program.cs`.
- **TemplateProject.UnitTests** — xUnit + Moq tests for Domain and Application logic.
- **TemplateProject.IntegrationTests** — xUnit + `WebApplicationFactory` + Testcontainers (real PostgreSQL) tests through the HTTP layer.

## Architecture conventions

- **Dependency rule**: `Api → Application/Infrastructure/Contracts → Domain`. Domain and Contracts have no outward dependencies.
- **Query/Service per endpoint**: each endpoint has exactly one `IQuery<TRequest,TResponse>` (GET) or `IService<TRequest,TResponse>` (POST/PUT/DELETE) implementation in Application. All business rules live there.
- **Repositories own all database access.** Application depends only on repository interfaces (`IProductRepository`); Infrastructure implements them with EF Core.
- **Result pattern**: Application methods return `Result<T>` instead of throwing for expected failures (not found, validation, conflict). The Api layer maps `Result` failures to `ProblemDetails` via `ResultExtensions.ToProblem()`.
- **Minimal API validation**: request DTOs use `System.ComponentModel.DataAnnotations`; `builder.Services.AddValidation()` (built into ASP.NET Core 10) validates them automatically and returns 400 on failure — no manual validation code in endpoints.

The `Products` feature (full CRUD) is included as a worked example to copy when adding a new resource.

## Running locally

Requires the .NET 10 SDK and a PostgreSQL instance.

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=template_project;Username=postgres;Password=postgres"
dotnet run --project src/TemplateProject.Api
```

In the Development environment, pending EF Core migrations are applied automatically on startup, and Swagger UI is available at `/swagger`.

## Running with Docker

```bash
docker compose up --build
```

This builds the Api image from the root `Dockerfile` (multi-stage: SDK build/publish, ASP.NET runtime final image) and starts it alongside a PostgreSQL container, wired together via `docker-compose.yml`. The API is then available at `http://localhost:8080` (Swagger at `http://localhost:8080/swagger`).

To build just the image:

```bash
docker build -t templateproject-api .
```

## Migrations

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project src/TemplateProject.Infrastructure --startup-project src/TemplateProject.Api --output-dir Persistence/Migrations
```

## Tests

```bash
dotnet test tests/TemplateProject.UnitTests
dotnet test tests/TemplateProject.IntegrationTests   # requires Docker (Testcontainers spins up real PostgreSQL)
```
