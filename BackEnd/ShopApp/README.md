# 🛒 Modern E-Commerce Shop Backend

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-00599C?logo=csharp)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![CQRS & MediatR](https://img.shields.io/badge/Pattern-CQRS%20%2B%20MediatR-blueviolet)](https://github.com/jbogard/MediatR)
[![EF Core](https://img.shields.io/badge/ORM-Entity%20Framework%20Core%209-512BD4)](https://learn.microsoft.com/en-us/ef/core/)
[![SignalR](https://img.shields.io/badge/RealTime-SignalR-F34F29?logo=signal)](https://learn.microsoft.com/aspnet/core/signalr)
[![Tests](https://img.shields.io/badge/Tests-15%20Passing-success?logo=xunit)](https://xunit.net/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A high-performance, enterprise-grade E-Commerce & Point-of-Sale (POS) backend engineered with **.NET 9**, **Clean Architecture**, **CQRS (MediatR)**, and **SignalR**. Built from the ground up to be **100% concurrency-safe**, **idempotent**, **zero-overselling guaranteed**, and seamlessly integrated with modern single-page applications (e.g., Angular, React).

---

## 📑 Table of Contents
- [1. System Architecture](#1-system-architecture)
- [2. High-Concurrency & Race Condition Defenses](#2-high-concurrency--race-condition-defenses)
- [3. Technology Stack](#3-technology-stack)
- [4. Getting Started & Local Execution](#4-getting-started--local-execution)
- [5. API Documentation & Outcome Envelopes](#5-api-documentation--outcome-envelopes)
- [6. Real-Time SignalR StockHub Integration](#6-real-time-signalr-stockhub-integration)
- [7. Testing & Quality Assurance](#7-testing--quality-assurance)

---

## 1. System Architecture

The solution strictly complies with **Clean Architecture** (Dependency Inversion Principle), where high-level domain rules never depend on low-level implementation details.

```
                  ┌──────────────────────────────┐
                  │       ShopProject.API        │
                  │ (Controllers, Middleware,    │
                  │  SignalR Hubs, Swagger)      │
                  └──────────────┬───────────────┘
                                 │
                  ┌──────────────▼───────────────┐
                  │   ShopProject.Application    │
                  │ (CQRS Commands, Queries,     │
                  │  Validators, Behaviors, DTOs)│
                  └──────────────┬───────────────┘
                                 │
                  ┌──────────────▼───────────────┐
                  │      ShopProject.Domain      │
                  │ (Entities, Enums, Exceptions,│
                  │  Business Invariants)        │
                  └──────────────▲───────────────┘
                                 │
                  ┌──────────────┴───────────────┐
                  │  ShopProject.Infrastructure  │
                  │ (EF Core DbContext, Redis,   │
                  │  Auth, Repositories, PDF/XLS)│
                  └──────────────────────────────┘
```

### Layer Breakdown
| Layer | Responsibility | Key Components |
| :--- | :--- | :--- |
| **`ShopProject.Domain`** | Enterprise business rules & core data contracts | `Product`, `Order`, `OrderItem`, `Discount`, `Customer`, `RefreshToken`, `OrderStatus`, `DomainExceptions` |
| **`ShopProject.Application`** | CQRS application logic, workflows & validation | MediatR Handlers, `ValidationBehavior`, `LoggingBehavior`, `PerformanceBehavior`, `Result<T>`, `PagedResult<T>` |
| **`ShopProject.Infrastructure`** | Persistence, external services, caching & hubs | `ApplicationDbContext`, `UnitOfWork`, `GenericRepository`, `CacheService`, `AuthService`, `StockHub`, `ExcelService` |
| **`ShopProject.API`** | HTTP endpoints, authentication, exception mapping | REST Controllers, `CustomExceptionHandler` (RFC 7807), CORS, OpenAPI/Swagger |

---

## 2. High-Concurrency & Race Condition Defenses

High-traffic flash sales and concurrent checkouts introduce severe threats like lost updates, double-spending coupons, and duplicate orders. The system employs multiple defensive mechanisms:

```mermaid
sequenceDiagram
    autonumber
    actor Client as Frontend / Angular
    participant API as OrderController
    participant Handler as CreateOrderHandler
    participant DB as SQL Server (EF Core)
    participant Hub as SignalR StockHub

    Client->>API: POST /api/order (Header: Idempotency-Key)
    API->>Handler: Send(CreateOrderCommand)
    Handler->>DB: Check existing IdempotencyKey
    alt Duplicate Request Detected
        DB-->>Handler: Found existing Order (ID: 42)
        Handler-->>API: Return Order ID 42 (No double decrement)
        API-->>Client: 200 OK (Result.Success)
    else New Order Flow
        Handler->>DB: Begin Transaction (ExecutionStrategy)
        loop Concurrency Retry Loop (Up to 3x)
            Handler->>DB: Read Product & Customer
            Handler->>Handler: product.DeductStock(qty) [Domain Invariant]
            Handler->>Handler: discount.IncrementUsage() [Atomic Check]
            Handler->>DB: SaveChangesAsync() (Checks RowVersion Token)
        end
        DB-->>Handler: Transaction Committed
        Handler->>Hub: Broadcast ReceiveStockUpdate(productId, newStock)
        Handler-->>API: Return New Order ID
        API-->>Client: 201 Created (Result.Success)
    end
```

### 🛡️ 1. Inventory Overselling (Optimistic Concurrency Control)
- **Concurrency Token**: `Product` entity uses `[Timestamp] public byte[] RowVersion { get; set; }` mapped to SQL Server `ROWVERSION`.
- **Domain Invariant Encapsulation**: The entity enforces `product.DeductStock(quantity)`, throwing `InsufficientStockException` if `Stock < quantity`.
- **Automatic Retry Loop**: If two parallel transactions modify the same product simultaneously, the second transaction catches `DbUpdateConcurrencyException` and retries against fresh state up to 3 times before failing cleanly with a `409 Conflict`.

### 🎟️ 2. Coupon & Discount Multi-Use Prevention
- **Usage Limits**: `Discount` entity tracks `MaxUsageCount`, `CurrentUsageCount`, and `RowVersion`.
- **Per-Customer Atomicity**: `CustomerDiscountUsage` entity with a unique database constraint on `(CustomerId, DiscountId)` prevents concurrent multi-tab coupon exploitation.

### 🔁 3. Idempotent Checkout Protection
- `Order` entity enforces a unique filtered index on `IdempotencyKey`.
- Handlers check the `Idempotency-Key` header before debiting inventory, guaranteeing that accidental double-clicks or client retries return the original order safely.

---

## 3. Technology Stack

- **Framework**: .NET 9.0 (C# 13)
- **Web API & Real-Time**: ASP.NET Core Web API, Microsoft SignalR
- **Database & ORM**: Microsoft SQL Server, Entity Framework Core 9.0
- **Mediator & Validation**: MediatR 12+, FluentValidation 11+
- **Security**: ASP.NET Core Identity, JWT Bearer with Refresh Token Rotation
- **Caching**: Multi-tier In-Memory & Distributed Cache (`ICacheService`)
- **Document Generation**: ClosedXML (Excel Reports), QuestPDF (Vector PDF Invoices)
- **Documentation**: OpenAPI / Swagger UI (JWT Auth Integrated)
- **Unit Testing**: xUnit, Moq, FluentAssertions

---

## 4. Getting Started & Local Execution

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [SQL Server 2019+](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (or LocalDB / Docker)
- [Docker Desktop](https://www.docker.com/) (Optional, for containerized SQL Server/Redis)

### Step 1: Clone Repository
```bash
git clone https://github.com/tuhazem/ShopProject.git
cd Shop-Project/BackEnd/ShopApp
```

### Step 2: Configure Database & JWT
Edit `ShopProject.API/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=ShopDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "JWT": {
    "Key": "YOUR_STRONG_SECRET_KEY_AT_LEAST_32_BYTES_LONG",
    "Issuer": "ShopApp",
    "Audience": "ShopAppUsers",
    "DurationInDays": 7
  }
}
```

### Step 3: Apply Migrations & Seed Default Admin
```bash
dotnet ef database update --project ShopProject.Infrastructure --startup-project ShopProject.API
```
> **Default Admin Account**:
> - **Email**: `admin@shop.com`
> - **Password**: `Admin@123`

### Step 4: Run the API
```bash
dotnet run --project ShopProject.API
```
Navigate to Swagger UI: `https://localhost:7147/swagger` or `http://localhost:5000/swagger`.

---

## 5. API Documentation & Outcome Envelopes

### Standardized Outcome Envelope (`Result<T>`)
All JSON responses follow a predictable outcome contract:

```typescript
// Standard Result
export interface Result<T> {
  isSuccess: boolean;
  statusCode: number;
  message?: string;
  data?: T;
  errors: string[];
}

// Paged Result
export interface PagedResult<T> {
  items: T[];
  pageIndex: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}
```

### RFC 7807 Standard Error Format
```json
{
  "type": "about:blank",
  "title": "Insufficient Stock",
  "status": 400,
  "detail": "Product 'Laptop' (ID: 10) has insufficient stock. Requested: 5, Available: 2.",
  "instance": "/api/order",
  "errors": [
    "Product 'Laptop' (ID: 10) has insufficient stock. Requested: 5, Available: 2."
  ]
}
```

### Key API Endpoints Reference

#### 🔐 Authentication (`/api/auth`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Register a new user | Public |
| `POST` | `/api/auth/login` | Authenticate & obtain Access + Refresh tokens | Public |
| `POST` | `/api/auth/refresh-token` | Rotate expired Access Token using Refresh Token | Public |
| `POST` | `/api/auth/revoke-token` | Revoke an active Refresh Token | `User` |

#### 📦 Products (`/api/product`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/product` | Get paginated products (filters: `SearchTerm`, `CategoryId`, `MinPrice`, `MaxPrice`, `SortBy`, `SortDescending`) | Public |
| `GET` | `/api/product/{id}` | Get product by ID | Public |
| `GET` | `/api/product/barcode/{code}`| Get product by barcode | Public |
| `POST` | `/api/product` | Create new product | `Admin` |
| `PUT` | `/api/product/{id}` | Update product details and stock | `Admin` |
| `DELETE` | `/api/product/{id}` | Delete product | `Admin` |

#### 🛒 Orders (`/api/order`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/order` | Place order (Header: `Idempotency-Key`) | `User` |
| `GET` | `/api/order` | Get paginated orders | `User` |
| `GET` | `/api/order/{id}` | Get order details by ID | `User` |

#### 🎟️ Discounts (`/api/discount`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/discount` | Create discount coupon code | `Admin` |
| `GET` | `/api/discount` | List all discount coupons | `Admin` |
| `GET` | `/api/discount/{id}` | Get coupon by ID | `User` |

#### 📊 Reports & Actions (`/api/action` & `/api/admin`)
| Method | Endpoint | Description | Auth |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/admin/dashboard-status` | Real-time sales, order count, top products | `Admin` |
| `GET` | `/api/action/order-invoice/{id}` | Download Vector PDF order invoice | `User` |
| `GET` | `/api/action/download-inventory`| Download live Excel inventory XLSX report | `Admin` |

---

## 6. Real-Time SignalR StockHub Integration

Clients (e.g., Angular POS or Storefront) can subscribe to real-time inventory adjustments and order state changes.

### Connecting via Angular / JavaScript Client
```typescript
import * as signalR from '@microsoft/signalr';

const connection = new signalR.HubConnectionBuilder()
  .withUrl('https://localhost:7147/r/stockHub', {
    accessTokenFactory: () => localStorage.getItem('access_token') || ''
  })
  .withAutomaticReconnect()
  .build();

// Listen to inventory stock updates
connection.on('ReceiveStockUpdate', (productId: number, productName: string, newStock: number) => {
  console.log(`[Stock Update] Product: ${productName} (ID: ${productId}) -> New Stock: ${newStock}`);
});

// Start connection
await connection.start();

// Join specific product group for granular updates
await connection.invoke('JoinProductGroup', 10);
```

---

## 7. Testing & Quality Assurance

The application features a test suite covering Domain Invariants, CQRS Command Handlers, and Concurrency Scenarios:

```bash
dotnet test ShopApp.Application.Tests/ShopApp.Application.Tests.csproj --verbosity normal
```

```
Passed!  - Failed: 0, Passed: 15, Skipped: 0, Total: 15, Duration: 1.07s
```

### Verified Test Areas:
1. **Stock Invariants**: Verified that deducting stock beyond available quantities throws `InsufficientStockException` without state mutation.
2. **Order Placement**: Verified transactional stock decrements, SignalR notifications, and cache eviction.
3. **Discount Invariants**: Verified percentage calculation and max-usage limit violations.
4. **Soft Delete**: Verified soft delete queries and customer restorations.

---

## 👨‍💻 Author & Maintainer
**Hazem Mohamed** - Lead .NET Architect & Backend Engineer  
- GitHub: [@tuhazem](https://github.com/tuhazem)
