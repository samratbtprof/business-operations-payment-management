# Testing Strategy — Single-Retailer Model V1

## 1. Objective

Testing is a core engineering practice throughout the development of BOMS V1. **Test-Driven Development (TDD), following the Red-Green-Refactor cycle, is the primary development approach** for implementing business behaviour and application use cases.

Our TDD journey begins with domain-level unit tests and progressively extends across application logic, infrastructure integration and API integration. As the system evolves, testing will cover increasingly broader aspects of application behaviour, with particular emphasis on inventory correctness, order lifecycle rules, transaction boundaries, concurrency and fulfilment idempotency.

The strategy also establishes consistent test data and environment practices to ensure that tests remain repeatable, reliable and representative of actual application behaviour.

The objective is not simply to achieve code coverage, but to build confidence in business correctness, data integrity, system behaviour and the reliability of the complete application.

## 2. Test Layers

### 2.1 Domain Unit Tests
Test domain rules without infrastructure:
- Valid and invalid state transitions.
- Quantity and value invariants.
- Order-line and fulfilment calculations.
- Return disposition rules.
- Reservation/release eligibility.

### 2.2 Application Tests
Test use-case orchestration:
- Required validation and business decisions.
- Correct interaction with persistence abstractions.
- Expected outcomes for success and failure paths.
- Cancellation, reservation and dispatch orchestration.
- Idempotency behaviour at the application boundary.

Use test doubles selectively. Do not mock away the behaviour that an integration test is intended to verify.

### 2.3 Infrastructure Integration Tests
Run against PostgreSQL, preferably an isolated test database:
- EF Core mappings and migrations.
- Unique, foreign-key, check and other constraints.
- Transaction rollback and atomicity.
- Inventory conditional updates/locking.
- Concurrent reservation attempts.
- Persistence of movement and audit records.

An in-memory provider is not a substitute for PostgreSQL integration tests.

### 2.4 API Integration Tests
Verify:
- Routes, request/response contracts and status codes.
- Input validation and error responses.
- Serialization and pagination where implemented.
- Authentication/authorization when introduced.
- End-to-end API-to-database behaviour.

## 3. Mandatory TDD Workflow

For each behaviour:
1. Write a focused failing test (Red).
2. Implement the minimum code to pass (Green).
3. Refactor while keeping tests green (Refactor).
4. Run related tests.
5. Run broader regression tests at phase checkpoints.

Tests should express business behaviour rather than mirror implementation details.

## 4. Critical Test Scenarios

### Inventory
- Cannot reserve more than available stock.
- Concurrent requests cannot reserve the same final units.
- Reservation release is not performed twice.
- Inventory adjustments require valid quantities and reasons.
- Dispatch decrements on-hand and reserved quantities consistently.
- Returned damaged goods do not become available.

### Orders
- An order cannot be accepted with invalid lines or insufficient stock.
- Order-line snapshots remain historically stable when catalogue data changes.
- Only permitted order-state transitions succeed.
- Cancellation after dispatch follows explicit partial-cancellation rules.
- A failed order transaction does not leave unintended reservations.

### Fulfilment
- Allocated quantities cannot exceed outstanding order quantities.
- An order can have multiple fulfilments.
- Partial fulfilment leaves the remaining quantity outstanding.
- Repeated dispatch confirmation does not consume stock twice.

### Returns
- A return must reference an eligible fulfilled quantity.
- Returned quantity cannot exceed eligible quantity.
- Disposition determines whether stock is restocked.
- Repeated return processing does not create duplicate stock movements.

## 5. Test Data and Environment

- Use deterministic test data builders where they improve clarity.
- Keep test data isolated between tests.
- Use dedicated test configuration and never production credentials.
- Do not rely on test execution order.
- Ensure parallel tests do not share mutable database state unless explicitly designed to do so.

## 6. Test Naming and Maintainability

Use names that describe scenario and expected outcome, for example:

`ReserveStock_WhenRequestedQuantityExceedsAvailableStock_ShouldRejectReservation`

Prefer focused tests with clear arrange/act/assert sections. Avoid excessive mocking and brittle assertions against private implementation details.

## 7. Quality Gates

Before completing a phase:
- Relevant unit tests pass.
- Relevant PostgreSQL integration tests pass.
- API integration tests pass for delivered endpoints.
- Full solution build succeeds.
- No unexplained test skips or ignored failures remain.
- Critical concurrency and transactional behaviours have explicit tests.

## 8. Non-Functional Testing

Before V1 release, perform proportionate checks for:
- Performance of stock availability and reservation operations.
- Database index effectiveness for demonstrated query patterns.
- Error handling and recovery from failed requests.
- Logging without unnecessary sensitive customer data.
- Basic security and input validation.

Load testing should be introduced after realistic workflows and data volumes are established, not as a substitute for correctness testing.
