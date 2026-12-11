# Business Operations Management System

**V1: Single-Retailer E-commerce Operations Platform**

A C# and .NET 10 Web API for managing the operational lifecycle of an e-commerce retailer: products and SKUs, customers, multiple warehouses, inventory, orders, fulfilment and returns.

## Business Model V1

One retailer owns its catalogue and inventory, operates multiple warehouses and fulfils customer orders. The application focuses on operational integrity, especially stock availability, reservations, order processing and fulfilment traceability.

## Functional Areas

- Product catalogue and SKU management
- Customer management
- Warehouse management
- Multi-warehouse inventory
- Stock movements and reservations
- Order management
- Warehouse allocation and fulfilment
- Returns and restocking

## Out of Scope

Payment processing, payment gateways, UPI, refunds/payment reversals, fraud detection, seller onboarding, seller-owned inventory and marketplace settlements are excluded. Payment and fraud capabilities are addressed separately by PayGuard.

## Technology

- C# / .NET 10
- ASP.NET Core Web API
- PostgreSQL 16
- Entity Framework Core / Npgsql
- xUnit
- JetBrains Rider

## Architecture

A layered monolith with four projects:

- `BusinessOperations.API`
- `BusinessOperations.Application`
- `BusinessOperations.Domain`
- `BusinessOperations.Infrastructure`

## Engineering Approach

Test-Driven Development using Red-Green-Refactor is mandatory. PostgreSQL-backed integration tests are required for persistence, transactional and inventory-concurrency behaviour.

## Documentation

- `EXECUTIVE_OVERVIEW.md` — purpose, business model and scope.
- `ARCHITECTURE.md` — architecture, domain concepts and key invariants.
- `DEVELOPMENT_PLAN.md` — phases and delivery criteria.
- `TESTING_STRATEGY.md` — test layers and quality gates.
- `BUILD_EXECUTION.md` — local development and build workflow.

## Future Direction

V2 is planned as a separate evolution into a multi-seller marketplace. Its roadmap is maintained separately in `V2_Multi_Seller_Marketplace/V2_ROADMAP.md`. V2 is not part of the V1 delivery commitment.
