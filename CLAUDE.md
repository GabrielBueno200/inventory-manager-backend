# CLAUDE.md — Inventory Manager Backend

This file provides persistent context for Claude Code agents working on this project.

---

## Project Overview

An ASP.NET Core 10 Web API that serves as the backend for the Inventory Manager application. It replaces a manual, paper-based inventory workflow by exposing REST endpoints consumed by the React 19 frontend. The system tracks product stock across multiple e-commerce sub-accounts, registers purchase entries (_notas fiscais_) and sale exits (_baixas_), and maintains a full movement history.

---

## Terminal Commands

```bash
# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the Web API (from src/WebAPI/)
dotnet run --project src/WebAPI/InventoryManager.WebAPI.csproj

# Run with hot-reload
dotnet watch run --project src/WebAPI/InventoryManager.WebAPI.csproj

# Run all tests
dotnet test

# Run tests with coverage
dotnet test --collect:"XPlat Code Coverage"

# Lint / style analysis (run as part of build — StyleCop is a Roslyn analyzer)
dotnet build /p:TreatWarningsAsErrors=true

# Type-check without running
dotnet build --no-restore
```

### MongoDB local dev

Set the connection string in `src/WebAPI/appsettings.Development.json`:

```json
{
  "MongoDB": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "inventory_manager_dev"
  }
}
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET 10 / ASP.NET Core 10 |
| Language | C# 14 |
| Database | MongoDB (official `MongoDB.Driver`) |
| Validation | FluentValidation |
| API documentation | Scalar (OpenAPI / Swagger) |
| Testing | xUnit + FluentAssertions |
| Code style | StyleCop.Analyzers |

---

## Project Structure

```
src/
├── Application/
│   ├── Mapping/                    # Static mapper classes only — no output record definitions
│   │   ├── AccountMapper.cs        # ToOutput(Account) → AccountOutput
│   │   ├── ProductMapper.cs        # ToOutput(Product) → ProductOutput
│   │   ├── StockMovementMapper.cs  # ToOutput(StockMovement) → MovementOutput
│   │   └── StockParameterMapper.cs # ToOutput(StockParameter) → ParameterOutput
│   ├── UseCases/                   # Grouped by feature domain
│   │   ├── Accounts/
│   │   │   ├── ListAccounts/
│   │   │   ├── CreateAccount/
│   │   │   ├── UpdateAccount/
│   │   │   └── DeleteAccount/
│   │   ├── Products/
│   │   │   ├── ListProducts/
│   │   │   ├── GetProduct/
│   │   │   ├── CreateProduct/
│   │   │   ├── UpdateProduct/
│   │   │   └── DeleteProduct/
│   │   ├── Movements/
│   │   │   ├── RegisterEntry/
│   │   │   ├── RegisterExit/
│   │   │   └── ListMovements/
│   │   └── Parameters/
│   │       ├── ListParameters/
│   │       └── UpdateParameter/
│   │
│   │   Each use case folder contains:
│   │       ├── [UseCaseName].cs            # Use case implementation
│   │       ├── [UseCaseName]Input.cs       # Input record
│   │       ├── [UseCaseName]Constants.cs   # Error messages, log keys, etc.
│   │       ├── [UseCaseName]Validator.cs   # FluentValidation validator (if applicable)
│   │       └── I[UseCaseName].cs           # Use case interface
│   ├── DependencyInjection.cs      # AddApplication() extension
│   ├── stylecop.json               # Links to root stylecop.json
│   └── InventoryManager.Application.csproj
├── Domain/
│   ├── Entities/                   # Aggregate roots and domain entities
│   ├── Enums/                      # Domain-specific enums
│   ├── Exceptions/                 # Custom domain exceptions
│   ├── Interfaces/                 # Repository and service interfaces
│   ├── ValueObjects/               # Immutable value types
│   ├── stylecop.json
│   └── InventoryManager.Domain.csproj
├── Infrastructure.MongoDB/
│   ├── ClassMaps/                  # MongoDB BSON class map registrations
│   ├── Repositories/               # IRepository implementations
│   ├── Extensions/                 # Infrastructure-level extension methods
│   ├── DependencyInjection.cs      # AddInfrastructure() extension
│   ├── stylecop.json
│   └── InventoryManager.Infrastructure.MongoDB.csproj
├── Infrastructure.CrossCutting/    # Zero-dependency shared contracts
│   ├── Abstractions/
│   │   └── Result.cs               # Result<T>, ResultErrorType
│   ├── Outputs/
│   │   ├── AccountOutput.cs
│   │   ├── ProductOutput.cs
│   │   ├── MovementOutput.cs
│   │   ├── ParameterOutput.cs
│   │   └── PagedOutput.cs          # PagedOutput<T> (paginated list wrapper)
│   └── InventoryManager.Infrastructure.CrossCutting.csproj
├── WebAPI/
│   ├── Controllers/                # Thin API controllers — no business logic
│   ├── Extensions/
│   │   ├── Bootstrap.cs            # AddApi() — wires all layer DI in one place
│   │   └── SwaggerExtensions.cs    # OpenAPI / Scalar setup
│   ├── Middlewares/
│   │   └── GlobalErrorHandlingMiddleware.cs
│   ├── DependencyInjection.cs      # Web API-specific DI registrations
│   ├── Program.cs
│   ├── stylecop.json
│   └── InventoryManager.WebAPI.csproj
└── InventoryManager.sln

tests/
└── InventoryManager.UnitTests/
    ├── stylecop.json
    └── InventoryManager.UnitTests.csproj

stylecop.json       # Root StyleCop configuration
.editorconfig       # Editor and Roslyn analyzer settings
```

---

## Architecture Decisions

### Clean Architecture — Dependency rule

```
CrossCutting  ←  Domain  ←  Application  ←  Infrastructure.MongoDB
CrossCutting             ←               ←  WebAPI
```

- **Infrastructure.CrossCutting** has **zero** project or NuGet dependencies. It contains shared contracts (output records, `Result<T>`, `PagedOutput<T>`) that any layer can reference without creating a circular dependency.
- **Domain** has zero external NuGet dependencies. Depends on nothing.
- **Application** depends on Domain and CrossCutting.
- **Infrastructure.MongoDB** depends on Domain (implements its interfaces).
- **WebAPI** depends on Application, Infrastructure.MongoDB, and CrossCutting.

### Use Case pattern (not CQRS/MediatR)

Each operation is encapsulated in a dedicated class that implements a co-located interface:

```csharp
// I[UseCaseName].cs
public interface ICreateProduct
{
    Task<Result<ProductOutput>> ExecuteAsync(CreateProductInput input, CancellationToken ct);
}

// [UseCaseName].cs
public sealed class CreateProduct(IProductRepository repository) : ICreateProduct
{
    public async Task<Result<ProductOutput>> ExecuteAsync(CreateProductInput input, CancellationToken ct) { ... }
}
```

No MediatR. No pipeline behaviors. Controllers receive the interface via DI and call `ExecuteAsync`.

Use cases are grouped by feature: `UseCases/Accounts/`, `UseCases/Products/`, `UseCases/Movements/`, `UseCases/Parameters/`.

### Manual mapping — no AutoMapper

All object-to-object transformations live in `Application/Mapping/`. Each mapper is a static class with an explicit `ToOutput(Entity)` method. Output records are co-located with their mapper in the same file.

```csharp
// Application/Mapping/AccountMapper.cs
public record AccountOutput(string Id, string Name);

public static class AccountMapper
{
    public static AccountOutput ToOutput(Account account) => new(account.Id, account.Name);
}
```

Use cases always map via the mapper — they never construct output records inline.

### Rich Domain model

Domain entities own business rules. They must not be instantiatable via a public empty constructor, and must not expose public setters. All state mutation happens through explicit domain methods.

```csharp
// Correct — constructor with required args + domain method
var product = new Product(name, description, accountIds);
var movement = product.RegisterEntry(quantity, notes, now);

// Wrong — anemic, mutation from outside
var product = new Product { Name = name, Quantity = 0 };
product.Quantity += quantity;
```

The Application layer maps inputs to domain calls and maps domain entities to outputs. It must not contain business logic (e.g. balance calculations, invariant enforcement) — that belongs in the domain.

### Repository pattern

Interfaces live in `Domain/Interfaces/` (e.g., `IProductRepository`). MongoDB implementations live in `Infrastructure.MongoDB/Repositories/`. The Application layer depends only on the interface.

### Result<T> for application errors

Business-level failures (validation errors, not-found, conflict) are returned as `Result<T>` — not thrown as exceptions. Only truly unexpected infrastructure failures throw.

```csharp
// Return a failure
return Result<CreateProductOutput>.Failure("Product with this SKU already exists.");

// Return success
return Result<CreateProductOutput>.Success(output);
```

### Global error handling middleware

`GlobalErrorHandlingMiddleware` catches domain exceptions and maps them to the appropriate HTTP status codes. Controllers do not contain try/catch for domain concerns.

---

## Domain Terminology

| Portuguese term | English meaning |
|---|---|
| **Produto** | A product tracked in the inventory |
| **Conta / Subempresa** | An e-commerce marketplace sub-account |
| **Nota Fiscal** | Purchase invoice that triggers a stock entry |
| **Dar entrada** | Register a stock increase (purchase received) |
| **Dar baixa** | Register a stock deduction caused by a sale |
| **Baixa** | A sale-driven stock deduction (exit movement) |
| **Movimentação** | Any stock movement — entry or exit |
| **Estoque Reserva** | Reserve stock; allows quantity to go negative |
| **Parâmetros** | Configurable stock state thresholds |
| **Preview** | Pre-confirmation view: current qty → resulting qty |

---

## Business Rules

### Stock states

| State | Condition | Notes |
|---|---|---|
| **Normal** | `quantity >= normalThreshold` (default: 20) | |
| **Médio** | `mediumThreshold <= quantity < normalThreshold` (default: 10) | |
| **Baixo** | `0 <= quantity < mediumThreshold` | |
| **Negativo** | `quantity < 0` | Valid — reserve stock in use |

Thresholds are configurable at runtime via the Parameters domain concept and must be stored per-product or globally.

### Unified stock pool

All e-commerce accounts share a single quantity per product. The `accountId` on an exit movement is for traceability only — it does not partition stock.

### Negative quantities (reserve stock)

Quantities below zero are valid and must be persisted. When an exit would push the quantity negative, the API must still accept it (no rejection at the domain layer). The response should include the resulting negative quantity so the frontend can warn the operator.

### Stock entry

Entries are not tied to an account. Use `accountId = "manual"` when recording the movement. Required fields: product ID, quantity, optional note (e.g., Nota Fiscal reference).

### Stock exit

Required fields: product ID, account ID, quantity sold. Record the movement with type `Exit`.

---

## Coding Standards

### C# / .NET

- **Nullable reference types enabled** everywhere: `<Nullable>enable</Nullable>` in every `.csproj`.
- **No `dynamic`** — use generics or known types.
- **Records** for all `Input` and `Output` models (immutable by default).
- **File-scoped namespaces**: `namespace InventoryManager.Application.UseCases.CreateProduct;` — no nested braces.
- **Primary constructors** for dependency injection:
  ```csharp
  public sealed class CreateProduct(IProductRepository repository) : ICreateProduct { }
  ```
- **Async all the way**: no `.Result`, no `.Wait()`, no blocking calls.
- **`CancellationToken ct`** as the last parameter of every async method.
- **`ILogger<T>`** for all logging — no `Console.Write`.
- **No business logic in controllers** — delegate entirely to use cases.
- **`sealed`** on all concrete classes unless inheritance is explicitly required.

### Validation

Use FluentValidation for input validation in the Application layer. Register validators via DI. Validate before executing the use case body.

### Error handling

| Error type | Mechanism |
|---|---|
| Invalid input (client error) | FluentValidation → 400 |
| Not found | Domain exception → 404 via middleware |
| Business rule violation | `Result<T>.Failure` or domain exception → 422 |
| Unexpected infrastructure error | Let it propagate → 500 via middleware |

### StyleCop

Each project has a `stylecop.json` that links to the root `stylecop.json` for consistent rule application. StyleCop rules are enforced as Roslyn analyzers at build time.

---

## Naming Conventions

| Entity | Convention | Example |
|---|---|---|
| Use case class | `[Verb][Entity]` | `CreateProduct`, `UpdateStock`, `RegisterEntry` |
| Use case interface | `I[UseCaseName]` | `ICreateProduct` |
| Input record | `[UseCaseName]Input` | `CreateProductInput` |
| Output record | `[UseCaseName]Output` | `CreateProductOutput` |
| Constants class | `[UseCaseName]Constants` | `CreateProductConstants` |
| Repository interface | `I[Entity]Repository` | `IProductRepository` |
| Repository implementation | `[Entity]Repository` | `ProductRepository` |
| Domain entity | PascalCase singular | `Product`, `Account`, `StockMovement` |
| Enum | PascalCase | `StockState`, `MovementType` |
| Controller | `[Entity]sController` | `ProductsController`, `AccountsController` |
| MongoDB class map | `[Entity]ClassMap` | `ProductClassMap` |
| Value object | Descriptive noun | `StockThresholds`, `Sku` |

---

## Testing

- **Framework:** xUnit + FluentAssertions
- **Test naming:** `[Method]_[Scenario]_[ExpectedResult]`
  ```csharp
  [Fact]
  public async Task ExecuteAsync_WhenProductDoesNotExist_ShouldReturnNotFoundError() { }
  ```
- **Unit tests cover:** use case execution logic, domain entity invariants, mapping functions, FluentValidation rules.
- **Do not mock MongoDB directly** — use repository interface fakes (hand-rolled in-memory implementations) for unit tests.
- **Test setup:** instantiate real domain objects; avoid excessive mocking.

---

## Git Conventions

- Commit messages follow **Conventional Commits**: `feat:`, `fix:`, `refactor:`, `chore:`, `test:`, `docs:`
- Branch naming: `feat/<slug>`, `fix/<slug>`, `chore/<slug>`
- No direct commits to `main` — use feature branches and PRs

---

## What to Avoid

- No business logic in controllers or `Program.cs`.
- No business logic in the Application layer — it orchestrates, maps, and delegates; domain entities enforce rules.
- No public setters on domain entities — use factory methods and domain behavior methods.
- No public parameterless constructors on domain entities — use constructors with all required attributes.
- No inline output record construction in use cases — always call the mapper (`AccountMapper.ToOutput(entity)`).
- No AutoMapper — manual mapping only (`Application/Mapping/`).
- No MediatR — use direct use case interfaces.
- No hardcoded connection strings — use `appsettings.json` + environment variables.
- No `.Result` or `.Wait()` on async calls.
- No exception-driven control flow for expected business errors — use `Result<T>`.
- No `dynamic` types.
- No unregistered magic strings — use constants classes (`[UseCaseName]Constants.cs`).
- No untested use case paths — every use case must have at least a happy-path and a failure-path test.
