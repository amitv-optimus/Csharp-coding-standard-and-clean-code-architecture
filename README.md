# ECommerce – Clean Code Architecture Template (.NET 10)

A production-quality sample project demonstrating **Clean Code Architecture** (also known as Onion/Hexagonal Architecture) in **ASP.NET Core 10 Web API**.
Designed as an educational template.

---

## Solution Structure

```
ECommerce/
├── src/
│   ├── ECommerce.Domain/            ← Layer 1: Domain
│   ├── ECommerce.Application/       ← Layer 2: Application
│   ├── ECommerce.Infrastructure/    ← Layer 3: Infrastructure
│   ├── ECommerce.Persistence/       ← Layer 4: Persistence
│   └── ECommerce.API/               ← Layer 5: Presentation (Web API)
└── ECommerce.slnx
```

### Dependency Rule
Each layer may only depend on layers *closer to the centre*. The diagram below shows the permitted dependencies:

```
Presentation → Application ← Domain
                    ↑
             Infrastructure
                    ↑
              Persistence
```

---

## Layer Descriptions

### 1. Domain (`ECommerce.Domain`)
The innermost layer. Contains pure business logic and has **zero external dependencies**.

| Folder | Contents |
|---|---|
| `Common/` | `BaseEntity`, `IDomainEvent` |
| `Entities/` | `Product`, `Category`, `Order`, `OrderItem`, `Customer` |
| `ValueObjects/` | `Money`, `Address` |
| `Enums/` | `OrderStatus`, `PaymentStatus` |
| `Events/` | `OrderCreatedEvent`, `OrderStatusChangedEvent` |
| `Exceptions/` | `DomainException`, `NotFoundException` |
| `Interfaces/Repositories/` | `IRepository<T>`, `IProductRepository`, `IOrderRepository`, `ICustomerRepository`, `IUnitOfWork` |

> **Key concepts demonstrated:** Aggregate Roots, Value Objects, Domain Events, Repository pattern, Guard Clauses.

### 2. Application (`ECommerce.Application`)
Orchestrates use cases using the **CQRS** pattern (Commands / Queries) via **MediatR**.

| Folder | Contents |
|---|---|
| `Common/Behaviours/` | `LoggingBehaviour<,>`, `ValidationBehaviour<,>` (pipeline) |
| `Common/Interfaces/` | `IApplicationDbContext`, `IEmailService`, `IDateTimeService` |
| `Common/Models/` | `Result<T>`, `Result`, `PagedResult<T>` |
| `Features/Products/` | CreateProduct, UpdateProduct, DeleteProduct commands; GetAll, GetById queries |
| `Features/Orders/` | CreateOrder, UpdateOrderStatus commands; GetById, GetCustomerOrders queries |
| `Features/Customers/` | CreateCustomer command; GetCustomerById query |

> **Key concepts demonstrated:** CQRS, MediatR pipeline behaviours, FluentValidation, DTOs.

### 3. Infrastructure (`ECommerce.Infrastructure`)
Implements external service interfaces defined in the Application layer.

| File | Description |
|---|---|
| `Services/EmailService.cs` | Stub email sender (replace with SendGrid / SMTP in production) |
| `Services/DateTimeService.cs` | System clock wrapper for testability |

### 4. Persistence (`ECommerce.Persistence`)
Data access using **Entity Framework Core** with SQL Server.

| Folder | Contents |
|---|---|
| `Context/` | `ApplicationDbContext` |
| `Configurations/` | Fluent API `IEntityTypeConfiguration<T>` per entity |
| `Repositories/` | `BaseRepository<T>`, concrete repositories, `UnitOfWork` |

### 5. Presentation – Web API (`ECommerce.API`)
ASP.NET Core Web API with Swagger UI documentation.

| File | Description |
|---|---|
| `Controllers/ProductsController.cs` | CRUD endpoints for the product catalogue |
| `Controllers/OrdersController.cs` | Order placement and status management |
| `Controllers/CustomersController.cs` | Customer registration |
| `Middleware/ExceptionHandlingMiddleware.cs` | Global RFC 7807 error handling |

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB is sufficient for development)

### 1. Update the Connection String
Edit `src/ECommerce.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ECommerceDb;Trusted_Connection=True"
}
```

### 2. Apply Database Migrations
```bash
# From the solution root:
dotnet ef migrations add InitialCreate --project src/ECommerce.Persistence --startup-project src/ECommerce.API
dotnet ef database update --project src/ECommerce.Persistence --startup-project src/ECommerce.API
```

### 3. Run the API
```bash
dotnet run --project src/ECommerce.API
```
Open your browser at **http://localhost:5000** to see the Swagger UI.

---

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/products` | Paged product list (supports `pageNumber`, `pageSize`, `searchTerm`) |
| `GET` | `/api/products/{id}` | Single product by ID |
| `POST` | `/api/products` | Create a new product |
| `PUT` | `/api/products/{id}` | Update a product |
| `DELETE` | `/api/products/{id}` | Soft-delete a product |
| `POST` | `/api/orders` | Place an order |
| `GET` | `/api/orders/{id}` | Get order with items |
| `GET` | `/api/orders/customer/{customerId}` | All orders for a customer |
| `PATCH` | `/api/orders/{id}/status` | Update order status |
| `POST` | `/api/customers` | Register a customer |
| `GET` | `/api/customers/{id}` | Get customer by ID |

---

## Design Patterns Used

| Pattern | Where |
|---|---|
| **Clean / Onion Architecture** | Overall solution structure |
| **CQRS** | Application layer commands/queries (via MediatR) |
| **Repository + Unit of Work** | Persistence layer |
| **Domain Events** | `Order.Create()` raises `OrderCreatedEvent` |
| **Value Objects** | `Money`, `Address` |
| **Aggregate Root** | `Order`, `Product`, `Customer` |
| **Pipeline / Decorator** | `LoggingBehaviour`, `ValidationBehaviour` |
| **Factory Method** | `Order.Create()`, `Product.Create()`, `Customer.Create()` |
| **Guard Clause** | Input validation in every domain constructor and factory |

---

## Commenting Standards Demonstrated

This codebase demonstrates the .NET XML documentation and inline commenting conventions:

```csharp
// Use // for inline comments explaining WHY, not what.

/// <summary>
/// Use triple-slash XML docs for all public APIs.
/// </summary>
/// <param name="id">The document parameter with its purpose.</param>
/// <returns>What the return value represents.</returns>
public Task<Product?> GetByIdAsync(Guid id);

// TODO: Use task markers for pending work.
// HACK: Use HACK when a workaround is intentionally imperfect.
// UNDONE: Use UNDONE when functionality is deliberately incomplete.
```
