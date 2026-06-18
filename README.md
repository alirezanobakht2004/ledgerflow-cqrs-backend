# LedgerFlow CQRS Backend

A portfolio-ready ASP.NET Core backend that demonstrates **CQRS**, **SQL Server transactional persistence**, **MongoDB read models / audit logs**, **RabbitMQ event-driven projections**, and **Dockerized local infrastructure**.

The project is intentionally designed for backend job descriptions that mention:

- C# / ASP.NET Core
- Clean Architecture
- CQRS
- REST APIs
- SQL Server
- MongoDB
- RabbitMQ / message brokers
- Docker / containerization
- Testing and maintainability

## What it models

LedgerFlow simulates a small order + wallet domain:

- Create customer orders
- Credit a user wallet
- Pay an order from wallet balance
- Publish integration events through RabbitMQ
- Project order and wallet read models into MongoDB
- Store audit/event history in MongoDB
- Keep transactional writes in SQL Server

## Architecture

```txt
src/
  LedgerFlow.Api             Minimal API endpoints, Swagger, DI
  LedgerFlow.Application     CQRS handlers, DTOs, abstractions, integration events
  LedgerFlow.Domain          Entities and domain rules
  LedgerFlow.Infrastructure  EF Core, SQL Server, MongoDB, RabbitMQ

tests/
  LedgerFlow.Tests           Domain-level unit tests
```

## Why this project exists

This is not a toy CRUD API. It is a focused portfolio project to show how backend systems can separate write models, read models, and integration concerns:

- SQL Server handles transactional writes.
- RabbitMQ carries events.
- MongoDB stores read models and audit logs.
- CQRS handlers keep commands and queries explicit.
- Docker Compose runs the complete local environment.

## Run locally with Docker

Prerequisites:

- Docker Desktop
- .NET SDK 8 or newer

Start infrastructure and API:

```bash
docker compose up --build
```

API:

```txt
http://localhost:5080
```

Swagger:

```txt
http://localhost:5080/swagger
```

RabbitMQ Management UI:

```txt
http://localhost:15672
username: guest
password: guest
```

## Quick API flow

### 1. Create an order

```bash
curl -X POST http://localhost:5080/api/orders \
  -H "Content-Type: application/json" \
  -d '{
    "customerId":"user-1001",
    "items":[
      {"sku":"FOOD-001", "name":"Sample item", "quantity":2, "unitPrice":250000}
    ]
  }'
```

### 2. Credit wallet

```bash
curl -X POST http://localhost:5080/api/wallets/user-1001/credit \
  -H "Content-Type: application/json" \
  -d '{"amount":1000000, "reason":"Demo credit"}'
```

### 3. Pay order

```bash
curl -X POST http://localhost:5080/api/orders/{orderId}/pay \
  -H "Content-Type: application/json" \
  -d '{"customerId":"user-1001"}'
```

### 4. Read projected order from MongoDB

```bash
curl http://localhost:5080/api/orders/{orderId}
```

### 5. Read wallet projection

```bash
curl http://localhost:5080/api/wallets/user-1001
```

### 6. Read audit history

```bash
curl http://localhost:5080/api/audit/{aggregateId}
```

## Notes

- The API uses `EnsureCreated()` for demo setup so the project can run without manual migrations.
- In a production system, use EF Core migrations, stronger messaging reliability, outbox/inbox patterns, authentication, and full observability.
- The goal here is to demonstrate architecture, technology fit, and backend reasoning in a compact project.

## Resume summary

> Built LedgerFlow, an ASP.NET Core CQRS backend using SQL Server for transactional writes, MongoDB for read models/audit logs, RabbitMQ for event-driven projections, and Docker Compose for local infrastructure.

See [`docs/resume-bullets.md`](docs/resume-bullets.md) for resume-ready bullets.
