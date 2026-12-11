# Development Plan — Single-Retailer Model V1

## 1. Delivery Strategy

Deliver a working single-retailer e-commerce operations backend in small, verifiable increments. Each phase must have reviewed scope, acceptance criteria and automated tests.

The current repository already contains the initial four-project solution foundation and dependency-injection setup. Before feature development, update the documentation and confirm repository state.

## 2. Phases

### Phase 0 — Scope and Documentation Realignment
- Confirm V1 single-retailer scope and V2 boundary.
- Update project documentation.
- Review solution/repository naming; rename only after explicit approval.
- Verify Git working tree and existing history.

**Exit:** approved documentation, clean baseline and agreed naming decision.

### Phase 1 — Application Foundation
- Review existing API, Application, Domain and Infrastructure projects.
- Confirm dependency direction and composition root.
- Establish configuration and environment conventions.
- Establish test projects and test execution conventions.
- Confirm PostgreSQL connection configuration without committing secrets.

**Exit:** solution builds; test projects run; no business feature is added merely to fill folders.

### Phase 2 — Product Catalogue
- Product and category requirements.
- SKU identity and uniqueness.
- Product lifecycle/status rules.
- Persistence and API operations.

**Exit:** products and SKUs can be maintained and queried with automated tests and database constraints.

### Phase 3 — Customer Management
- Customer profile.
- Contact details and delivery addresses.
- Customer status and validation.
- API and persistence.

**Exit:** customer records can be managed while historical order references remain stable.

### Phase 4 — Warehouse Management
- Warehouse records and status.
- Warehouse address/location details appropriate to the application.
- Warehouse activation/deactivation rules.

**Exit:** multiple warehouses can be maintained and referenced by inventory and fulfilment.

### Phase 5 — Inventory Management
- Warehouse/SKU inventory balances.
- Inventory movement ledger.
- Stock adjustments with reasons.
- Available, on-hand and reserved quantity rules.
- Reservation and release operations.
- Concurrency protection.

**Exit:** stock cannot be oversold under tested concurrent requests; movements are traceable.

### Phase 6 — Order Management
- Order and order-line model.
- Customer/order validation.
- Product/SKU and price snapshots.
- Order state machine.
- Order submission and stock reservation.
- Cancellation and reservation release rules.

**Exit:** valid orders can be accepted, invalid orders rejected, and stock reservation remains consistent.

### Phase 7 — Fulfilment
- Allocate order quantities to warehouses.
- Support multiple fulfilments per order.
- Picking and packing status.
- Dispatch confirmation.
- Shipment/dispatch records.
- Consume reserved stock exactly once.

**Exit:** full and partial fulfilment scenarios work and are covered by integration tests.

### Phase 8 — Returns and Restocking
- Return request against fulfilled order lines.
- Return assessment and disposition.
- Restock only sellable quantities.
- Record non-restockable quantities and inventory movements.

**Exit:** return processing is traceable and cannot create stock without an approved disposition.

### Phase 9 — Cross-Module Validation and Hardening
- End-to-end business workflows.
- Error handling and API consistency.
- Security review of exposed endpoints.
- Logging, health checks and configuration review.
- Performance checks for critical inventory/order operations.
- Documentation and operational runbook.

**Exit:** release candidate passes agreed functional, integration, concurrency and regression tests.

## 3. Suggested End-to-End Scenarios

1. Create product and SKU, add stock to a warehouse, create customer, place order, reserve stock, fulfil and dispatch.
2. Attempt an order when stock is insufficient; ensure no partial unintended reservation occurs.
3. Submit concurrent orders competing for the final units; ensure no overselling.
4. Cancel an order before dispatch; release the reservation once.
5. Partially fulfil an order from one warehouse and fulfil the remainder from another.
6. Dispatch a fulfilment twice; ensure inventory is consumed only once.
7. Return an item, assess it as sellable and restock it.
8. Return an item assessed as damaged; ensure it does not increase available stock.

## 4. Delivery Controls

- Complete and review one meaningful vertical slice at a time.
- Use TDD for application behaviour.
- Run relevant tests and the full solution build at agreed checkpoints.
- Review `git diff` and `git status` before commits.
- Do not commit or push without explicit user approval.
- Do not introduce Docker, cloud, message brokers or microservices in V1 without a demonstrated requirement.

## 5. V1 Completion Criteria

V1 is complete when all in-scope workflows are implemented, critical invariants are protected by database and application logic, automated tests pass, documentation is accurate, and the application can be run reproducibly in the agreed local development environment.
