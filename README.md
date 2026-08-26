# 🛍️ Modern E-Commerce & POS Enterprise System

[![.NET 9.0](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Angular](https://img.shields.io/badge/Angular-20-DD0031?logo=angular&logoColor=white)](https://angular.dev/)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture-00599C?logo=csharp)](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html)
[![CQRS & MediatR](https://img.shields.io/badge/Pattern-CQRS%20%2B%20MediatR-blueviolet)](https://github.com/jbogard/MediatR)
[![EF Core 9](https://img.shields.io/badge/ORM-Entity%20Framework%20Core%209-512BD4)](https://learn.microsoft.com/en-us/ef/core/)
[![SignalR](https://img.shields.io/badge/RealTime-SignalR-F34F29?logo=signal)](https://learn.microsoft.com/aspnet/core/signalr)
[![Docker](https://img.shields.io/badge/Containerized-Docker%20%26%20Compose-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)
[![CI/CD](https://img.shields.io/badge/CI%2FCD-GitHub%20Actions-2088FF?logo=githubactions&logoColor=white)](https://github.com/features/actions)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

A complete, production-ready E-Commerce & Point-of-Sale (POS) platform featuring a **.NET 9 Clean Architecture & CQRS Backend** and an **Angular 20 Single-Page Application (SPA)** frontend. The system is engineered to be **100% concurrency-safe**, **idempotent**, **zero-overselling guaranteed**, and fully containerized with automated CI/CD pipelines.

---

## 📑 Table of Contents
- [1. Monorepo Structure](#1-monorepo-structure)
- [2. System Architecture](#2-system-architecture)
- [3. Key Features & Business Capabilities](#3-key-features--business-capabilities)
- [4. Concurrency & Race Condition Defenses](#4-concurrency--race-condition-defenses)
- [5. Technology Stack](#5-technology-stack)
- [6. Quick Start & Execution](#6-quick-start--execution)
- [7. API Contracts & Documentation](#7-api-contracts--documentation)
- [8. DevOps & CI/CD Pipeline](#8-devops--cicd-pipeline)
- [9. Testing & Quality Assurance](#9-testing--quality-assurance)

---

## 1. Monorepo Structure

```
Shop-Project/
├── .github/
│   └── workflows/
│       └── ci-cd.yml                   # Automated GitHub Actions CI/CD Pipeline
├── .gitignore                          # Comprehensive ignore rules for .NET, Angular, IDEs
├── README.md                           # Master Project Documentation
├── BackEnd/
│   └── ShopApp/                        # .NET 9 Clean Architecture Solution
│       ├── ShopProject.sln             # Visual Studio Solution (All 5 projects)
│       ├── ShopProject.Domain/         # Core Domain Entities & Business Invariants
│       ├── ShopProject.Application/    # CQRS Commands, Queries, Behaviors, DTOs
│       ├── ShopProject.Infrastructure/ # EF Core, SQL Server, Caching, Auth, Hubs, Reports
│       ├── ShopProject.API/            # REST API Controllers, RFC 7807 Exception Handling
│       ├── ShopApp.Application.Tests/  # Unit, Concurrency & Domain Invariant Test Suite
│       ├── Dockerfile                  # Multi-stage optimized .NET 9 Containerfile
│       ├── docker-compose.yml          # Multi-container orchestration (API + SQL + Redis)
│       ├── API_DOCUMENTATION.md        # Complete REST API Specifications
│       └── README.md                   # Backend Specific Documentation
└── FrontEnd/
    └── ShopAppUI/
        └── ShopUI/                     # Angular 20 SPA Frontend
            ├── src/                    # Components, Services, Guards, Interceptors
            ├── package.json            # Node.js dependencies
            └── angular.json            # Angular CLI configuration
```

---

## 2. System Architecture

The solution implements **Clean Architecture** (Dependency Inversion Principle) paired with **CQRS (Command Query Responsibility Segregation)** via MediatR.

```
       ┌─────────────────────────────────────────────────────────────┐
       │                 Frontend: Angular 20 SPA                    │
       │           (POS Terminal, Customer Store, Admin)             │
       └──────────────────────────────┬──────────────────────────────┘
                                      │ HTTPS / WSS (SignalR)
       ┌──────────────────────────────▼──────────────────────────────┐
       │                   Backend: ShopProject.API                  │
       │     (RESTful Controllers, Global RFC 7807 Handler, Hubs)    │
       └──────────────────────────────┬──────────────────────────────┘
                                      │
       ┌──────────────────────────────▼──────────────────────────────┐
       │                 ShopProject.Application                     │
       │   (CQRS Handlers, Pipeline Behaviors, FluentValidation)     │
       └──────────────────────────────┬──────────────────────────────┘
                                      │
       ┌──────────────────────────────▼──────────────────────────────┐
       │                   ShopProject.Domain                        │
       │  (Encapsulated Entities, Concurrency Tokens, Invariants)    │
       └──────────────────────────────▲──────────────────────────────┘
                                      │
       ┌──────────────────────────────┴──────────────────────────────┐
       │                ShopProject.Infrastructure                   │
       │ (EF Core 9, SQL Server, Redis Cache, Identity, PDF/Excel)   │
       └─────────────────────────────────────────────────────────────┘
```

---

## 3. Key Features & Business Capabilities

### 🛒 E-Commerce & Point-of-Sale (POS)
- **Product Catalog**: Advanced filtering by name, description, barcode, price range, and category with dynamic sorting and server-side pagination.
- **Atomic Checkout**: High-concurrency order placement with zero stock overselling.
- **Coupons & Discounts**: Percentage-based promo codes with max total usage and single-use per customer constraints.
- **Customer Management**: Customer records with balance tracking, soft delete, and restoration.
- **Live Inventory Feed**: Real-time stock decrement notifications via **SignalR**.
- **Admin Dashboard**: Live KPI statistics, daily sales volume, top-selling items, and low-stock alerts.
- **Document Exporting**: Instant download of vector PDF order invoices (via **QuestPDF**) and Excel inventory sheets (via **ClosedXML**).

---

## 4. Concurrency & Race Condition Defenses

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

1. **Optimistic Concurrency Control (OCC)**: `Product` and `Discount` entities utilize EF Core `[Timestamp] byte[] RowVersion` concurrency tokens mapped to SQL Server `ROWVERSION`.
2. **Transactional Retry Handlers**: `CreateOrderHandler` catches `DbUpdateConcurrencyException` and retries against fresh state up to 3 times before failing cleanly with a `409 Conflict`.
3. **Per-Customer Discount Atomicity**: `CustomerDiscountUsage` unique composite index on `(CustomerId, DiscountId)` prevents concurrent promo code abuse.
4. **Idempotent Checkouts**: `Idempotency-Key` header and unique database constraints prevent duplicate orders on double-submissions or network retries.

---

## 5. Technology Stack

### Backend
- **Framework**: .NET 9.0 (C# 13)
- **Web API & Real-Time**: ASP.NET Core Web API, Microsoft SignalR
- **Database & ORM**: Microsoft SQL Server 2022, Entity Framework Core 9.0
- **Mediator & Validation**: MediatR 12+, FluentValidation 11+
- **Security**: ASP.NET Core Identity, JWT Bearer with Refresh Token Rotation
- **Caching**: Multi-Tier In-Memory & Distributed Cache (`ICacheService`)
- **Document Generation**: ClosedXML (Excel Reports), QuestPDF (Vector PDF Invoices)
- **Testing**: xUnit, Moq, FluentAssertions

### Frontend
- **Framework**: Angular 20 (Standalone Components, Signals, Router, Forms)
- **Styling**: Bootstrap 5, Bootstrap Icons
- **Charts & Visualization**: Chart.js, ng2-charts
- **State & HTTP**: RxJS, HttpClient with JWT Interceptors, SignalR Client

---

## 6. Quick Start & Execution

### Option A: Run Full Stack via Docker Compose (Recommended)
```bash
cd BackEnd/ShopApp
docker compose up --build -d
```
- **Web API & Swagger UI**: `http://localhost:5000/swagger`
- **SQL Server**: `localhost:1433` (`sa` / `YourStrong@Passw0rd!`)
- **Redis**: `localhost:6379`

---

### Option B: Run Locally

#### 1. Backend (.NET 9)
```bash
cd BackEnd/ShopApp

# Apply database migrations
dotnet ef database update --project ShopProject.Infrastructure --startup-project ShopProject.API

# Run Web API
dotnet run --project ShopProject.API
```
> **Default Admin Account**:
> - **Email**: `admin@shop.com`
> - **Password**: `Admin@123`

#### 2. Frontend (Angular)
```bash
cd FrontEnd/ShopAppUI/ShopUI

# Install dependencies
npm install

# Start development server
ng serve
```
Navigate to `http://localhost:4200` in your browser.

---

## 7. API Contracts & Documentation

All API responses follow the standard typed `Result<T>` envelope:

```json
{
  "isSuccess": true,
  "statusCode": 200,
  "message": "Operation completed successfully.",
  "data": { ... },
  "errors": []
}
```

Detailed endpoint documentation, schemas, and SignalR connection guides are available in:
- 📖 [Backend API Documentation](file:///BackEnd/ShopApp/API_DOCUMENTATION.md)
- 🖥️ **Interactive Swagger**: `https://localhost:7147/swagger`

---

## 8. DevOps & CI/CD Pipeline

The repository includes a complete **GitHub Actions CI/CD workflow** ([`.github/workflows/ci-cd.yml`](file:///.github/workflows/ci-cd.yml)):

1. **Continuous Integration (CI)**:
   - Sets up .NET 9 SDK and caches NuGet packages.
   - Executes `dotnet build --warnaserror` across the entire solution.
   - Runs all 15 Unit, Concurrency, and Integration tests with TRX report uploads.
2. **Continuous Deployment (CD)**:
   - Builds multi-stage production Docker images.
   - Tags images using commit SHA and semantic versioning.
   - Automatically pushes container images to GitHub Container Registry (`ghcr.io`).

---

## 9. Testing & Quality Assurance

Run all test suites locally:
```bash
dotnet test BackEnd/ShopApp/ShopApp.Application.Tests/ShopApp.Application.Tests.csproj -c Release --verbosity normal
```

```
Test Run Successful.
Total tests: 15
     Passed: 15
 Total time: 1.0567 Seconds
```

---

## 👨‍💻 Author & Maintainer
**Hazem Mohamed** - Lead .NET Architect & Full-Stack Developer  
- GitHub: [@tuhazem](https://github.com/tuhazem)
