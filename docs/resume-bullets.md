# Resume-ready bullets

Use these bullets after pushing the project to GitHub.

## Project title

**LedgerFlow CQRS Backend** — ASP.NET Core order, wallet, and event-driven projection API

## Short version

- Built an ASP.NET Core CQRS backend for order and wallet workflows using SQL Server for transactional writes, MongoDB for read models/audit logs, RabbitMQ for event-driven projections, and Docker Compose for local infrastructure.
- Implemented command/query handlers, REST endpoints, wallet payment logic, integration events, MongoDB projections, structured audit history, Swagger documentation, and domain-level unit tests.

## Stronger backend version

- Designed a Clean Architecture-style ASP.NET Core backend with explicit CQRS handlers for order creation, wallet crediting, payment execution, and read-model queries.
- Used SQL Server for transactional order/wallet persistence and MongoDB for read-optimized projections and audit/event history.
- Integrated RabbitMQ to publish and consume order/wallet events, updating MongoDB projections asynchronously from message handlers.
- Containerized the API, SQL Server, MongoDB, and RabbitMQ with Docker Compose for repeatable local development.
- Added Swagger/OpenAPI documentation and xUnit domain tests for wallet payment behavior and business-rule validation.

## One-line website card

**LedgerFlow CQRS Backend** — Event-driven ASP.NET Core backend using SQL Server, MongoDB, RabbitMQ, Docker, and CQRS to model order, wallet, and audit workflows.
