# Business Operations Management System

## V1 — Single-Retailer E-commerce Operations Platform

### 1. Executive Overview

The Business Operations Management System (BOMS) is an e-commerce retail operations application. Version 1 models a single retailer that owns its product catalogue and inventory, operates multiple warehouses, accepts customer orders, and fulfils those orders through warehouse operations.

The project focuses on the operational backbone of an e-commerce business: product and SKU management, inventory accuracy, customer records, order processing, warehouse allocation, fulfilment, and returns.

It is a learning and portfolio application intended to demonstrate sound enterprise application engineering with C# and modern .NET.

### 2. Business Context and Problem

An e-commerce retailer must coordinate product information, stock distributed across warehouses, customer orders, and physical fulfilment. Disconnected or poorly controlled processes can cause inaccurate availability, overselling, delayed dispatch, inconsistent order states, and unreliable inventory records.

BOMS V1 provides a central application to coordinate these operations and preserve traceability across the order lifecycle.

### 3. Business Model

#### 3.1 Business Model V1 — Single-Retailer Model

V1 uses a **single-retailer model**:

- One retailer operates the platform.
- The retailer owns the product catalogue and inventory.
- The retailer may operate multiple warehouses.
- Customers place orders with the retailer.
- Orders are allocated to one or more warehouses for fulfilment.
- Payments, payment gateways, UPI and fraud processing are outside the system boundary.

The design should avoid unnecessary marketplace abstractions. It should also avoid decisions that would make a future multi-seller evolution needlessly difficult.

#### 3.2 Business Model V2 — Multi-Seller Marketplace

V2 is planned to evolve the application into a **Multi-Seller Marketplace** model:

- Multiple independent sellers operate on the platform.
- Sellers maintain their own product listings and own their inventory.
- Customers can purchase products from multiple sellers within a single marketplace order.
- The platform coordinates seller-aware order processing, inventory allocation and fulfilment.
- Orders may be split across multiple sellers and warehouses.
- Seller management, seller-specific inventory ownership and marketplace operational workflows become part of the application.

This evolution will introduce additional domain complexity, particularly around product listings, inventory ownership, order decomposition, seller-level access control and multi-seller fulfilment.

V2 will be treated as a separate development phase with its own requirements, architecture and roadmap. It is not part of the V1 delivery commitment.

### 4. Functional Scope

V1 will initially cover the following functional areas.

#### 4.1 Product Catalogue
- Maintain product records, descriptions, categories and lifecycle status.
- Manage stock-keeping units (SKUs) and product variants where applicable.
- Support product-to-SKU relationships.
- Prevent invalid or duplicate business identifiers.

#### 4.2 Customer Management
- Create and maintain customer profiles.
- Maintain contact details and delivery addresses.
- Support customer status and retrieval.
- Preserve historical order references when customer details change.

#### 4.3 Warehouse Management
- Maintain warehouse details and operational status.
- Associate inventory with warehouses.
- Support warehouse-level stock visibility.
- Provide the basis for warehouse allocation.

#### 4.4 Inventory Management
- Track on-hand, reserved and available quantities by SKU and warehouse.
- Record inventory movements and adjustments.
- Reserve stock for accepted orders.
- Release reservations when eligible orders are cancelled.
- Prevent overselling through concurrency-safe operations.
- Record returns and restocking decisions.

#### 4.5 Order Management
- Create and validate customer orders.
- Maintain order lines, quantities and captured product/price descriptions needed for historical order integrity.
- Validate stock availability.
- Track order state transitions.
- Support cancellation subject to fulfilment state and business rules.
- Maintain order history.

#### 4.6 Order Fulfilment
- Allocate order quantities to warehouses.
- Support fulfilment of an order from more than one warehouse.
- Track picking, packing and dispatch milestones.
- Maintain shipment/dispatch references and tracking information as recorded data.
- Track partial and completed fulfilment.

#### 4.7 Returns and Restocking
- Register return requests against fulfilled order lines.
- Track return assessment and disposition.
- Restock only items approved as sellable.
- Record damaged, rejected or non-restockable returned goods separately.
- Maintain traceability from return to original order and inventory movement.

### 5. Explicitly Out of Scope

V1 does not implement:
- Payment processing, payment gateway integrations or UPI.
- Refund execution or payment reversals.
- Fraud detection, risk scoring or fraud case management.
- Seller onboarding, seller portals or seller-owned inventory.
- Marketplace commissions, seller settlements or seller payouts.
- Real carrier integrations or live shipment booking.
- Recommendation engines, search ranking or customer marketing automation.

Payment and fraud capabilities belong to the separate PayGuard project. A V1 return may record an operational return outcome, but it does not initiate a financial refund.

### 6. Technical Direction

V1 is a layered monolithic [ASP.NET](http://ASP.NET) Core Web API solution with four projects:

- `BusinessOperations.API` — HTTP interface, composition root and API concerns.
- `BusinessOperations.Application` — use cases, orchestration, validation and application contracts.
- `BusinessOperations.Domain` — core business concepts, invariants and domain behaviour.
- `BusinessOperations.Infrastructure` — persistence and external infrastructure implementations.

The initial persistence technology is PostgreSQL 16 with Entity Framework Core and Npgsql. The application is not intended to be a full DDD implementation. Patterns should be introduced only where they solve a demonstrated problem.

### 7. Technology Stack

| Concern | Choice |
| --- | --- |
| Language | C# |
| Framework | .NET 10 / [ASP.NET](http://ASP.NET) Core |
| API style | RESTful Web API |
| Database | PostgreSQL 16 |
| ORM | Entity Framework Core |
| Provider | Npgsql |
| IDE | JetBrains Rider |
| Tests | xUnit and appropriate test libraries |
| Source control | Git and GitHub |

Docker and cloud deployment are deferred from the initial development scope.

### 8. Engineering Principles

- Mandatory Test-Driven Development using Red-Green-Refactor.
- Explicit business invariants and state transitions.
- Database constraints as a final line of data-integrity protection.
- Concurrency-safe inventory operations.
- Clear separation of concerns without speculative abstraction.
- Incremental delivery and reviewable changes.
- No commit or push without explicit approval from the project owner.

### 9. Expected Outcome

The completed V1 should demonstrate a realistic retail operations backend, including multi-warehouse inventory, reliable order processing, reservation management, fulfilment and returns. It should be a substantial business application rather than a collection of disconnected CRUD endpoints.

### 10. Future Evolution

V2 is separately defined in `V2_Multi_Seller_Marketplace/V2_`[`ROADMAP.md`](http://ROADMAP.md). It proposes evolving the single-retailer platform into a multi-seller marketplace with seller-owned listings and inventory, seller-aware order decomposition, and expanded fulfilment workflows.

The V2 evolution will require revisiting selected V1 architectural and domain decisions to accommodate multiple sellers and their independent inventory ownership. V2 is not part of the V1 delivery commitment.
