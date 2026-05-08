# Order Management Platform — Architecture & Implementation Plan

## Overview

A microservices-based order management platform built with .NET 8, PostgreSQL, RabbitMQ, and a React frontend.

---

## Solution Structure

```
OrderManagementPlatform/
├── src/
│   ├── ApiGateway/                    # YARP reverse proxy
│   ├── Services/
│   │   ├── UserService/               # Auth + user profiles
│   │   ├── ProductService/            # Catalog + inventory
│   │   ├── OrderService/              # Order lifecycle
│   │   └── NotificationService/       # Event-driven notifications
│   ├── Shared/                        # Shared contracts (events, DTOs)
│   └── frontend/                      # React app
│       ├── src/
│       │   ├── api/                   # Axios clients per service
│       │   ├── components/            # Reusable UI components
│       │   ├── pages/                 # Route-level pages
│       │   ├── store/                 # Zustand global state
│       │   └── types/                 # TypeScript interfaces
│       ├── package.json
│       └── vite.config.ts
├── docker-compose.yml
└── .env
```

---

## Backend Tech Stack

| Concern | Technology |
|---|---|
| Framework | .NET 8, ASP.NET Core Web API |
| ORM | Entity Framework Core 8 |
| Database | PostgreSQL (one per service) |
| Auth | JWT Bearer tokens |
| Async messaging | RabbitMQ + MassTransit |
| API Gateway | YARP (Yet Another Reverse Proxy) |
| Containerization | Docker + Docker Compose |
| Validation | FluentValidation |

---

## Frontend Tech Stack

| Concern | Technology |
|---|---|
| Framework | React 18 + TypeScript + Vite |
| Routing | React Router v6 |
| HTTP Client | Axios (with interceptors for JWT) |
| State Management | Zustand |
| UI Components | shadcn/ui + Tailwind CSS |
| Forms | React Hook Form + Zod validation |
| Notifications | React Hot Toast |

---

## Services Detail

### 1. UserService — Port 5001

**Responsibilities:** Registration, login, profile management, JWT issuance

| Endpoint | Method | Description |
|---|---|---|
| `/api/auth/register` | POST | Register new user |
| `/api/auth/login` | POST | Returns JWT |
| `/api/users/{id}` | GET | Get user profile |
| `/api/users/{id}` | PUT | Update profile |

**DB Tables:** `Users`

---

### 2. ProductService — Port 5002

**Responsibilities:** Product catalog + inventory tracking

| Endpoint | Method | Description |
|---|---|---|
| `/api/products` | GET | List all products |
| `/api/products/{id}` | GET | Get product + stock |
| `/api/products` | POST | Create product (admin) |
| `/api/products/{id}/inventory` | PATCH | Adjust stock |

**DB Tables:** `Products`, `InventoryLogs`

**Events Published:**
- `StockUpdatedEvent` — when inventory changes

---

### 3. OrderService — Port 5003

**Responsibilities:** Order lifecycle (place, confirm, cancel, track)

| Endpoint | Method | Description |
|---|---|---|
| `/api/orders` | POST | Place new order |
| `/api/orders/{id}` | GET | Get order details |
| `/api/orders/user/{userId}` | GET | List user's orders |
| `/api/orders/{id}/cancel` | PATCH | Cancel an order |
| `/api/orders/{id}/status` | PATCH | Update status (admin) |

**DB Tables:** `Orders`, `OrderItems`

**Sync calls:**
- Calls `ProductService` to validate stock before placing order

**Events Published:**
- `OrderPlacedEvent`
- `OrderCancelledEvent`
- `OrderStatusChangedEvent`

**Events Consumed:**
- `StockUpdatedEvent`

---

### 4. NotificationService — Port 5004

**Responsibilities:** Listens to events and sends notifications (no external REST API)

**Events Consumed:**

| Event | Notification Sent |
|---|---|
| `OrderPlacedEvent` | "Your order has been placed" |
| `OrderCancelledEvent` | "Your order was cancelled" |
| `OrderStatusChangedEvent` | "Your order status has been updated" |

**DB Tables:** `NotificationLogs`

---

## Frontend Pages

| Page | Route | API Calls |
|---|---|---|
| Login | `/login` | `POST /users/auth/login` |
| Register | `/register` | `POST /users/auth/register` |
| Product Catalog | `/products` | `GET /products` |
| Product Detail | `/products/:id` | `GET /products/:id` |
| Place Order | `/orders/new` | `POST /orders` |
| My Orders | `/orders` | `GET /orders/user/:id` |
| Order Detail | `/orders/:id` | `GET /orders/:id` |
| Admin — Products | `/admin/products` | CRUD `/products` |
| Admin — Inventory | `/admin/inventory` | `PATCH /products/:id/inventory` |
| Admin — Orders | `/admin/orders` | `PATCH /orders/:id/status` |

---

## Auth Flow

```
Login → store JWT in memory (Zustand) + httpOnly cookie
Axios interceptor → attaches Bearer token to every request
401 response → auto redirect to /login
Role in JWT (user / admin) → controls route access
```

---

## Architecture Diagram

```
Browser
  │
  ▼
React App (port 3000)
  │  Axios + JWT header
  ▼
API Gateway / YARP (port 8080)
  ├── /users/**    → UserService    :5001
  ├── /products/** → ProductService :5002
  └── /orders/**   → OrderService   :5003

OrderService ──(HTTP)──────────► ProductService   (sync: stock check)
OrderService ──(RabbitMQ)──────► NotificationService (async: events)
ProductService ──(RabbitMQ)────► OrderService        (async: stock changes)
```

---

## Communication Strategy

- **Sync (HTTP):** OrderService → ProductService for stock validation before order placement
- **Async (RabbitMQ + MassTransit):** All event-driven communication between services
- **JWT:** Issued by UserService, validated independently by each service using a shared secret

---

## Docker Compose Services

| Container | Port |
|---|---|
| postgres-user | 5432 |
| postgres-product | 5433 |
| postgres-order | 5434 |
| postgres-notify | 5435 |
| rabbitmq | 5672 + 15672 (management UI) |
| user-service | 5001 |
| product-service | 5002 |
| order-service | 5003 |
| notification-service | 5004 |
| api-gateway | 8080 |
| frontend | 3000 |

---

## Implementation Phases

| Phase | Work |
|---|---|
| **Phase 1** | Solution scaffold + Docker Compose + shared contracts (events, DTOs) |
| **Phase 2** | UserService — register, login, JWT issuance |
| **Phase 3** | ProductService — catalog + inventory management |
| **Phase 4** | OrderService — order lifecycle + sync call to ProductService |
| **Phase 5** | RabbitMQ + MassTransit wiring (event publishing & consuming) |
| **Phase 6** | NotificationService — event consumers + notification logs |
| **Phase 7** | API Gateway — YARP routing + JWT forwarding |
| **Phase 8** | React app scaffold — Vite + Tailwind + shadcn/ui + routing |
| **Phase 9** | Auth pages — Login, Register + JWT handling via Zustand |
| **Phase 10** | Product pages — Catalog, Product Detail |
| **Phase 11** | Order pages — Place Order, My Orders, Order Detail |
| **Phase 12** | Admin panel — Products, Inventory, Order statuses |
