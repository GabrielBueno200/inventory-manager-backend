# Inventory Manager — Backend

> **Note:** This project was built as a study in [vibe coding](https://en.wikipedia.org/wiki/Vibe_coding) with [Claude Code](https://claude.ai/code). The entire codebase — from architecture decisions to API implementation — was developed through natural-language conversation with an AI pair programmer.

REST API for managing product inventory across e-commerce sub-accounts. Replaces a manual, paper-based workflow by exposing endpoints consumed by the [React 19 frontend](https://github.com/GabrielBueno200/inventory-manager-frontend). The system tracks stock per product, registers purchase entries (_notas fiscais_) and sale exits (_baixas_), and maintains a full movement history.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-14-239120?logo=csharp&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-6.x-47A248?logo=mongodb&logoColor=white)
![xUnit](https://img.shields.io/badge/tests-xUnit-blue)

---

## Features

- CRUD for **products** and **accounts** (e-commerce sub-accounts)
- **Stock entries** — register purchase receipts linked to a product
- **Stock exits** — register sales deductions linked to a product and account
- **Movement history** — filterable and paginated per product
- **Stock state** — automatic classification (Normal / Medio / Baixo / Negativo)
- **Reserve stock** — quantities below zero are valid and persisted
- **Configurable thresholds** — stock state boundaries adjustable at runtime via Parameters
- Interactive API docs via **Scalar** (OpenAPI)

---

## Architecture

Clean Architecture with a strict dependency rule:

```
CrossCutting  <--  Domain  <--  Application  <--  Infrastructure.MongoDB
CrossCutting                <--               <--  WebAPI
```

| Layer | Responsibility |
|---|---|
| **Domain** | Entities, business rules, repository interfaces. Zero external dependencies. |
| **Application** | Use cases, input validation (FluentValidation), manual mapping. No business logic. |
| **Infrastructure.MongoDB** | Repository implementations using the official MongoDB driver. |
| **Infrastructure.CrossCutting** | Shared contracts: `Result<T>`, output records, `PagedOutput<T>`. Zero dependencies. |
| **WebAPI** | Thin controllers, middleware, DI wiring. No business logic. |

Each operation is a dedicated use case class implementing a co-located interface — no MediatR, no pipeline behaviors.

---

## Class Diagram

```mermaid
classDiagram
    direction TB

    class Product {
        +string Id
        +string Name
        +string? Description
        +string? ImageUrl
        +int Quantity
        +IEnumerable~string~ AccountIds
        +DateTime? LastEntryAt
        +DateTime? LastExitAt
        +UpdateDetails(name, description, accountIds)
        +RegisterEntry(quantity, notes, now) StockMovement
        +RegisterExit(accountId, quantity, notes, now) StockMovement
    }

    class StockMovement {
        +string Id
        +string ProductId
        +string AccountId
        +MovementType Type
        +int Quantity
        +string? Notes
        +DateTime CreatedAt
        +int PreviousBalance
        +int ResultingBalance
    }

    class Account {
        +string Id
        +string Name
        +UpdateName(name)
    }

    class StockParameter {
        +string Id
        +string Name
        +int Value
        +string Color
        +UpdateValue(value)
        +UpdateColor(color)
    }

    class MovementType {
        <<enumeration>>
        Entry
        Exit
    }

    Product "1" --> "0..*" StockMovement : produces
    Product "0..*" --> "1..*" Account : linked to
    StockMovement --> MovementType : type
```

---

## Use Case Diagram

```mermaid
flowchart LR
    Operator(["Operator"])
    System(["Frontend / API Client"])

    subgraph Accounts
        UC1(List Accounts)
        UC2(Create Account)
        UC3(Update Account)
        UC4(Delete Account)
    end

    subgraph Products
        UC5(List Products)
        UC6(Get Product)
        UC7(Create Product)
        UC8(Update Product)
        UC9(Delete Product)
    end

    subgraph Movements["Stock Movements"]
        UC10(Register Entry)
        UC11(Register Exit)
        UC12(List Movements)
    end

    subgraph Parameters
        UC13(List Parameters)
        UC14(Update Parameter)
    end

    Operator --- UC1
    Operator --- UC2
    Operator --- UC3
    Operator --- UC4

    Operator --- UC5
    Operator --- UC6
    Operator --- UC7
    Operator --- UC8
    Operator --- UC9

    Operator --- UC10
    Operator --- UC11
    Operator --- UC12

    Operator --- UC13
    Operator --- UC14

    System -. "HTTP requests" .-> Accounts
    System -. "HTTP requests" .-> Products
    System -. "HTTP requests" .-> Movements
    System -. "HTTP requests" .-> Parameters
```

---

## Project Structure

```
src/
├── Application/
│   ├── Mapping/               # Static mapper classes
│   └── UseCases/              # Grouped by domain: Accounts, Products, Movements, Parameters
├── Domain/
│   ├── Entities/              # Product, Account, StockMovement, StockParameter
│   ├── Enums/                 # StockState, MovementType
│   ├── Exceptions/
│   ├── Interfaces/            # IProductRepository, IAccountRepository, ...
│   └── ValueObjects/
├── Infrastructure.MongoDB/
│   ├── ClassMaps/
│   └── Repositories/
├── Infrastructure.CrossCutting/
│   ├── Abstractions/          # Result<T>, ResultErrorType
│   └── Outputs/               # AccountOutput, ProductOutput, MovementOutput, ...
└── WebAPI/
    ├── Controllers/
    ├── Dtos/
    ├── Extensions/
    ├── Middlewares/
    └── Program.cs

tests/
└── InventoryManager.UnitTests/
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [MongoDB](https://www.mongodb.com/try/download/community) running locally (or a connection string to a remote instance)

### Run locally

```bash
# 1. Clone the repository
git clone https://github.com/GabrielBueno200/inventory-manager-backend.git
cd inventory-manager-backend

# 2. Configure the MongoDB connection string
# Edit src/WebAPI/appsettings.Development.json:
# {
#   "MongoDB": {
#     "ConnectionString": "mongodb://localhost:27017",
#     "DatabaseName": "inventory_manager_dev"
#   }
# }

# 3. Restore dependencies
dotnet restore

# 4. Run the API
dotnet run --project src/WebAPI/InventoryManager.WebAPI.csproj
```

The API starts on `http://localhost:5000` (or the port assigned by the runtime).
Interactive docs are available at `http://localhost:{port}/scalar/v1`.

### Run with Docker

```bash
docker build -t inventory-manager-backend .

docker run -p 8080:80 \
  -e MongoDB__ConnectionString="mongodb://host.docker.internal:27017" \
  -e MongoDB__DatabaseName="inventory_manager_dev" \
  inventory-manager-backend
```

The API will be available at `http://localhost:8080`.

---

## API Endpoints

### Accounts

| Method | Route | Description |
|---|---|---|
| `GET` | `/accounts` | List all accounts |
| `POST` | `/accounts` | Create an account |
| `PATCH` | `/accounts/{id}` | Update account name |
| `DELETE` | `/accounts/{id}` | Delete an account |

### Products

| Method | Route | Description |
|---|---|---|
| `GET` | `/products` | List products (supports `search`, `state`, `page`, `pageSize`) |
| `GET` | `/products/{id}` | Get a product by ID |
| `POST` | `/products` | Create a product |
| `PATCH` | `/products/{id}` | Update a product |
| `DELETE` | `/products/{id}` | Delete a product |

### Stock Movements

| Method | Route | Description |
|---|---|---|
| `POST` | `/products/{productId}/entries` | Register a stock entry (purchase) |
| `POST` | `/products/{productId}/exits` | Register a stock exit (sale) |
| `GET` | `/products/{productId}/movements` | List movements (supports `from`, `to`, `type`, `accountId`, `sortBy`, `sortOrder`, `page`, `pageSize`) |

### Parameters

| Method | Route | Description |
|---|---|---|
| `GET` | `/parameters` | List all stock parameters |
| `PATCH` | `/parameters/{id}` | Update a parameter value or color |

---

## Running Tests

```bash
# Run all unit tests
dotnet test

# Run with code coverage
dotnet test --collect:"XPlat Code Coverage"
```

Tests use xUnit + FluentAssertions. Repository dependencies are replaced with hand-rolled in-memory fakes — no mocking frameworks, no real database required.

---

## Configuration

| Key | Description | Default |
|---|---|---|
| `MongoDB:ConnectionString` | MongoDB connection string | — |
| `MongoDB:DatabaseName` | Database name | — |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment (`Development` enables Scalar docs) | `Production` |
| `ASPNETCORE_URLS` | Bind address inside the container | `http://+:80` |

> Claude Code Generated Repository - 2026-04-04
