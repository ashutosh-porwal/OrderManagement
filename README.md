# Order Management Platform

A full-stack microservices application for managing users, products, and orders. Built with .NET 10, React 18, PostgreSQL, RabbitMQ, and Docker.

---

## Architecture Overview

```
┌─────────────────────────────────────────────────────────┐
│                     React Frontend                       │
│              (React 18 + TypeScript + Vite)              │
│                   http://localhost:3000                  │
└────────────────────────┬────────────────────────────────┘
                         │
                         ▼
┌─────────────────────────────────────────────────────────┐
│                    API Gateway (YARP)                    │
│                   http://localhost:8080                  │
│   /api/auth/**  /api/users/**  /api/products/**         │
│                    /api/orders/**                        │
└──────┬──────────────┬────────────────┬──────────────────┘
       │              │                │
       ▼              ▼                ▼
┌──────────┐  ┌──────────────┐  ┌──────────────┐
│  User    │  │   Product    │  │    Order     │
│ Service  │  │   Service    │  │   Service    │
│  :5001   │  │    :5002     │  │    :5003     │
└──────────┘  └──────────────┘  └──────────────┘
       │              │                │
       │         RabbitMQ (:5672)      │
       │         ┌──────────────┐      │
       │         │ StockUpdated │◄─────┘ (publish)
       │         │ OrderPlaced  │
       │         │ OrderCancelled│
       │         │ StatusChanged │
       │         └──────┬───────┘
       │                │
       │                ▼
       │  ┌─────────────────────────┐
       │  │   Notification Service  │
       │  │   (Background Worker)   │
       │  └─────────────────────────┘
       │
PostgreSQL (one database per service)
```

### Services

| Service | Port | Responsibility |
|---------|------|----------------|
| API Gateway | 8080 | YARP reverse proxy, CORS |
| UserService | 5001 | Auth, JWT issuance, user profiles |
| ProductService | 5002 | Product catalog, inventory management |
| OrderService | 5003 | Order lifecycle, status management |
| NotificationService | — | Background worker, event logging |
| Frontend | 3000 | React SPA |

### Communication Patterns

- **Synchronous:** OrderService → ProductService via HTTP (stock validation on order placement)
- **Asynchronous:** Event-driven via RabbitMQ + MassTransit

| Event | Publisher | Consumer |
|-------|-----------|----------|
| `OrderPlacedEvent` | OrderService | NotificationService |
| `OrderCancelledEvent` | OrderService | NotificationService |
| `OrderStatusChangedEvent` | OrderService | NotificationService |
| `StockUpdatedEvent` | ProductService | OrderService |

---

## Tech Stack

**Backend**
- .NET 10, ASP.NET Core 10
- Entity Framework Core 10 + Npgsql (PostgreSQL)
- MassTransit 8 + RabbitMQ (async messaging)
- MediatR (CQRS)
- FluentValidation
- JWT Bearer authentication
- BCrypt.Net-Next (password hashing)
- YARP Reverse Proxy
- Swagger / OpenAPI

**Frontend**
- React 18 + TypeScript
- Vite
- React Router v6
- Zustand (state management)
- Axios (HTTP client)
- React Hook Form + Zod (validation)
- shadcn/ui + Tailwind CSS
- React Hot Toast

**Infrastructure**
- Docker + Docker Compose
- PostgreSQL 16 (one instance per service)
- RabbitMQ 3

---

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) *(for local development only)*
- [Node.js 20+](https://nodejs.org/) *(for local frontend development only)*

---

## Quick Start (Docker)

1. **Clone the repository**

   ```bash
   git clone <repository-url>
   cd OrdeManagementSystem
   ```

2. **Configure environment variables**

   Copy and edit the `.env` file (defaults are provided for local development):

   ```bash
   cp .env .env.local
   ```

   Key variables:

   | Variable | Default | Description |
   |----------|---------|-------------|
   | `POSTGRES_USER` | `omp_user` | PostgreSQL username |
   | `POSTGRES_PASSWORD` | `omp_password_2024` | PostgreSQL password |
   | `RABBITMQ_USER` | `omp_rabbit` | RabbitMQ username |
   | `RABBITMQ_PASSWORD` | `omp_rabbit_2024` | RabbitMQ password |
   | `JWT_SECRET` | *(set this)* | JWT signing secret (min 32 chars) |
   | `JWT_ISSUER` | `OrderManagementPlatform` | JWT issuer |
   | `JWT_AUDIENCE` | `OrderManagementPlatformClients` | JWT audience |
   | `JWT_EXPIRY_MINUTES` | `60` | Token lifetime |

3. **Start all services**

   ```bash
   docker compose up --build
   ```

4. **Access the application**

   | Interface | URL |
   |-----------|-----|
   | Frontend | http://localhost:3000 |
   | API Gateway | http://localhost:8080 |
   | RabbitMQ Management | http://localhost:15672 |
   | UserService Swagger | http://localhost:5001/swagger |
   | ProductService Swagger | http://localhost:5002/swagger |
   | OrderService Swagger | http://localhost:5003/swagger |

---

## API Reference

All requests go through the API Gateway at `http://localhost:8080`.

### Authentication (`/api/auth`)

```
POST /api/auth/register     Register a new user
POST /api/auth/login        Authenticate and receive a JWT token
```

**Login response:**
```json
{
  "token": "<jwt>",
  "userId": "<guid>",
  "email": "user@example.com",
  "role": "User"
}
```

### Users (`/api/users`)

```
GET  /api/users/{id}        Get user profile           [Authenticated]
PUT  /api/users/{id}        Update user profile         [Authenticated]
```

### Products (`/api/products`)

```
GET    /api/products                  List all products            [Public]
GET    /api/products/{id}             Get product details          [Public]
POST   /api/products                  Create a product             [User/Admin]
PATCH  /api/products/{id}/inventory   Adjust stock quantity        [Admin]
```

### Orders (`/api/orders`)

```
POST   /api/orders                    Place a new order            [Authenticated]
GET    /api/orders                    List all orders              [Admin]
GET    /api/orders/{id}               Get order details            [Owner/Admin]
GET    /api/orders/user/{userId}      List orders for a user       [Owner/Admin]
PATCH  /api/orders/{id}/cancel        Cancel an order              [Owner/Admin]
PATCH  /api/orders/{id}/status        Update order status          [Admin]
```

**Order statuses:** `Pending` → `Confirmed` → `Shipped` | `Cancelled`

**Authorization header:**
```
Authorization: Bearer <jwt-token>
```

---

## Project Structure

```
OrdeManagementSystem/
├── src/
│   ├── ApiGateway/
│   │   └── ApiGateway/                     # YARP reverse proxy
│   ├── Services/
│   │   ├── UserService/
│   │   │   ├── UserService.API/            # Controllers, middleware, DI setup
│   │   │   ├── UserService.Application/    # CQRS commands/queries (MediatR)
│   │   │   ├── UserService.Domain/         # Entities, domain exceptions
│   │   │   └── UserService.Infrastructure/ # EF Core, repositories, JWT
│   │   ├── ProductService/
│   │   │   ├── ProductService.API/
│   │   │   ├── ProductService.Application/
│   │   │   ├── ProductService.Domain/
│   │   │   └── ProductService.Infrastructure/
│   │   ├── OrderService/
│   │   │   ├── OrderService.API/
│   │   │   ├── OrderService.Application/
│   │   │   ├── OrderService.Domain/
│   │   │   └── OrderService.Infrastructure/
│   │   └── NotificationService/
│   │       ├── NotificationService.Application/
│   │       ├── NotificationService.Domain/
│   │       ├── NotificationService.Infrastructure/
│   │       └── NotificationService.Worker/ # Background worker host
│   ├── Shared/
│   │   └── Shared.Contracts/               # Shared event definitions & interfaces
│   └── frontend/                           # React 18 + TypeScript SPA
├── docker-compose.yml
├── .env
└── OrderManagementPlatform.slnx
```

Each service follows **Clean Architecture**:
- **API** — Controllers, middleware, dependency injection wiring
- **Application** — CQRS handlers (MediatR), validation (FluentValidation), DTOs
- **Domain** — Entities, domain exceptions, business rules
- **Infrastructure** — EF Core DbContext, repositories, external integrations

---

## Domain Model

```
User
├── Id (Guid)
├── Email
├── PasswordHash
├── FirstName / LastName
├── Role ("User" | "Admin")
└── CreatedAt / UpdatedAt

Product
├── Id (Guid)
├── Name / Description
├── Price (decimal)
├── StockQuantity (int)
└── CreatedAt

Order
├── Id (Guid)
├── UserId (Guid)
├── Status (Pending | Confirmed | Shipped | Cancelled)
├── TotalAmount (decimal)
├── CreatedAt / UpdatedAt
└── Items[]
    ├── ProductId / ProductName
    ├── UnitPrice / Quantity
    └── Subtotal

NotificationLog
└── Records all consumed events
```

---

## Local Development

### Running a Single Service

```bash
# Start infrastructure dependencies only
docker compose up postgres-user rabbitmq -d

# Run a service directly
cd src/Services/UserService/UserService.API
dotnet run
```

### Running the Frontend

```bash
cd src/frontend
npm install
npm run dev
```

The frontend dev server runs at `http://localhost:3000` and proxies API calls to the gateway at `http://localhost:8080`.

### Database Migrations

Each service applies EF Core migrations automatically on startup. To add a new migration:

```bash
cd src/Services/OrderService/OrderService.Infrastructure
dotnet ef migrations add <MigrationName> \
  --startup-project ../OrderService.API \
  --context OrderDbContext
```

---

## Roles & Permissions

| Action | Guest | User | Admin |
|--------|-------|------|-------|
| View products | ✓ | ✓ | ✓ |
| Register / Login | ✓ | ✓ | ✓ |
| Place an order | — | ✓ | ✓ |
| View own orders | — | ✓ | ✓ |
| Cancel own order | — | ✓ | ✓ |
| Create products | — | ✓ | ✓ |
| Adjust inventory | — | — | ✓ |
| View all orders | — | — | ✓ |
| Update order status | — | — | ✓ |

---

## License

This project is for educational and demonstration purposes.
