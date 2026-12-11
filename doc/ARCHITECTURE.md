# Architecture — V1 Single-Retailer Model

## 1. Architectural Goals

The architecture must support reliable retail operations, protect inventory and order consistency, remain understandable for a first substantial .NET project, and provide a controlled path for future evolution.

V1 uses a **layered monolith**. It is not a microservices system and does not attempt full tactical Domain-Driven Design.

## 2. Solution Structure

The existing four-project solution is retained:

```text
BusinessOperations.PaymentManagement.sln   # Existing name; rename decision deferred
├── BusinessOperations.API
├── BusinessOperations.Application
├── BusinessOperations.Domain
└── BusinessOperations.Infrastructure
```

Responsibilities:

- **API:** controllers/endpoints, HTTP contracts, authentication/authorization integration when introduced, API error handling and dependency composition.
- **Application:** use cases, command/query handling where justified, orchestration, application-level validation and ports/interfaces.
- **Domain:** entities, value objects where useful, business rules, invariants and state-transition logic.
- **Infrastructure:** EF Core DbContext, entity configurations, migrations, repository implementations only where useful, and external infrastructure adapters.

Dependency direction should point inward. Domain must not depend on Application, Infrastructure or API. Application may depend on Domain and abstractions. Infrastructure implements application-facing abstractions. API composes the application.

## 3. Logical Modules

Organise the business capabilities around these modules. They are logical boundaries, not necessarily separate deployable projects.

1. Product Catalogue
2. Customer Management
3. Warehouse Management
4. Inventory Management
5. Order Management
6. Fulfilment
7. Returns

Avoid creating all folders, interfaces and abstractions in advance. Introduce implementation structure as each capability is designed.

## 4. Core Domain Concepts

Initial candidate concepts:

- Product
- ProductCategory
- SKU
- ProductVariant (only if actual variant requirements justify it)
- Customer
- CustomerAddress
- Warehouse
- InventoryBalance
- InventoryMovement
- StockReservation
- Order
- OrderLine
- Fulfilment
- FulfilmentLine
- Shipment/DispatchRecord
- Return
- ReturnLine

These are design candidates, not a requirement to create a class for every noun. Confirm aggregates, ownership and persistence shape during detailed design.

## 5. Inventory Model and Invariants

Inventory must be tracked per SKU and warehouse.

Conceptual quantities:

- **On-hand:** physical quantity recorded at the warehouse.
- **Reserved:** quantity committed to active orders but not yet dispatched.
- **Available:** on-hand minus reserved, subject to the chosen treatment of damaged/quarantined stock.

Important invariants:

1. A reservation cannot make available stock negative.
2. Concurrent reservations for the same SKU/warehouse must not oversell stock.
3. Every stock adjustment, reservation, release, dispatch and restock must be traceable.
4. A reservation must be linked to the relevant order/order line.
5. Dispatch must consume the corresponding reserved quantity exactly once.
6. Cancellation may release only quantities that have not already been dispatched.
7. Returned stock becomes available only after an explicit disposition decision.

The implementation must choose and test a concurrency strategy. Options include conditional atomic updates, optimistic concurrency with retry, or row-level locking within a short database transaction. The choice should be based on the EF Core/PostgreSQL implementation and demonstrated through integration tests.

## 6. Order and Fulfilment Lifecycle

The precise state machine will be agreed before implementation. A candidate order lifecycle is:

```text
Draft -> Submitted -> Accepted -> Processing -> PartiallyFulfilled -> Fulfilled
                     |                 |
                     +-> Rejected      +-> Cancelled (subject to dispatch rules)
```

Do not assume every transition is valid. Define allowed transitions and their side effects explicitly.

Fulfilment is separate from the order because an order may be fulfilled in multiple shipments or from multiple warehouses. An order can therefore have multiple fulfilment records, each containing allocated order-line quantities.

A dispatch operation must be idempotent at the application boundary so repeated requests do not consume inventory twice.

## 7. Transaction Boundaries

Use short database transactions around operations that must be atomic, such as:

- Creating/accepting an order and reserving its required stock.
- Releasing eligible reservations during cancellation.
- Confirming dispatch and consuming reserved inventory.
- Recording a return disposition and the corresponding restock movement.

Do not hold database transactions open while calling external services. External integrations are not part of V1's initial scope.

## 8. Persistence

PostgreSQL is the system of record for V1 operational data.

Use EF Core/Npgsql for persistence. Apply:
- Primary and foreign keys.
- Unique constraints for business identifiers where appropriate.
- Check constraints for valid quantities and other enforceable invariants.
- Appropriate indexes for common lookup and operational queries.
- Explicit decimal precision for monetary values.
- UTC timestamps and a consistent timestamp policy.
- Migrations reviewed as part of development.

The database schema should preserve order-line snapshots for values that must remain historically accurate even if the catalogue changes later.

## 9. API Design

Expose resource-oriented HTTP endpoints. Keep transport DTOs separate from persistence entities. Use appropriate HTTP status codes, validation responses and consistent error handling.

Do not expose EF Core entities directly as API contracts. Pagination, filtering and sorting should be introduced for collection endpoints where useful.

Authentication and role-based access are to be designed when the relevant user/operational roles and use cases are defined; do not invent a complex identity subsystem prematurely.

## 10. Testing Architecture

- Domain unit tests for business rules and state transitions.
- Application tests for use-case orchestration and failure paths.
- Infrastructure integration tests against PostgreSQL for mappings, constraints, transactions and concurrency.
- API integration tests for HTTP contracts and end-to-end request flows.

Mocks alone are insufficient for inventory concurrency and transactional correctness. Those behaviours require real PostgreSQL-backed integration tests.

## 11. Observability and Operations

Use structured logging and correlation identifiers for requests and important business operations. Do not log sensitive customer data unnecessarily. Health checks and operational metrics can be introduced as the application grows.

## 12. Future V2 Compatibility

V1 should not introduce seller entities or marketplace workflows. However:
- Keep SKU identity distinct from product display information.
- Keep warehouse inventory represented independently from product catalogue records.
- Keep order lines and fulfilment allocations explicit.
- Avoid assuming that every order line must be fulfilled by one warehouse.
- Avoid embedding retailer-wide assumptions in every business rule when a narrower ownership boundary is sufficient.

These are modest design choices, not a mandate to build a generic marketplace framework in V1.
