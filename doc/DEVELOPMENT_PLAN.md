# Business Operations &amp; Payment Management

# Development Plan

## 1. Introduction

### 1.1 Purpose

This document defines the development roadmap for the Business Operations &amp; Payment Management application.

It identifies the implementation phases, planned features, development sequence, dependencies and acceptance criteria.

The objective is to develop a practical business application incrementally while maintaining code quality, architectural consistency and clear documentation.

### 1.2 Development Approach

The project will follow an incremental and feature-oriented development approach.

Each phase will introduce a defined set of capabilities. Development will proceed through implementation, testing, review and documentation before moving to the next phase.

The following principles will guide development:

- Implement one functional area at a time.
- Follow the established four-project layered architecture.
- Avoid unnecessary abstraction and premature optimization.
- Apply Test-Driven Development where appropriate.
- Validate functionality before proceeding.
- Keep Git history meaningful through logical commits.
- Update documentation when implementation decisions change.
- Distinguish between planned, implemented and verified functionality.

---

## 2. Development Environment

The development environment is:

| Component            | Technology                             |
| -------------------- | -------------------------------------- |
| IDE                  | JetBrains Rider                        |
| Programming Language | C#                                     |
| Framework            | [ASP.NET](http://ASP.NET) Core Web API |
| Runtime              | .NET 10                                |
| Target Framework     | `net10.0`                              |
| Database             | PostgreSQL 16                          |
| ORM                  | Entity Framework Core                  |
| Database Provider    | Npgsql                                 |
| API Documentation    | OpenAPI                                |
| Testing Framework    | xUnit                                  |
| Version Control      | Git and GitHub                         |

The solution follows a layered monolithic architecture consisting of four projects:

| Project                             | Responsibility                                                                   |
| ----------------------------------- | -------------------------------------------------------------------------------- |
| `BusinessOperations.API`            | HTTP API, controllers, request handling and application composition              |
| `BusinessOperations.Application`    | Application use cases, workflows and application-defined interfaces              |
| `BusinessOperations.Domain`         | Domain entities, business rules and domain concepts                              |
| `BusinessOperations.Infrastructure` | Persistence, external integrations and implementations of application interfaces |

### 2.1 Project Dependency Direction

The configured project references are:

| Source Project | References                  |
| -------------- | --------------------------- |
| API            | Application, Infrastructure |
| Application    | Domain                      |
| Domain         | None                        |
| Infrastructure | Application, Domain         |

The Application layer owns the interfaces required by application use cases. Infrastructure implements those interfaces.

The API project acts as the composition root, where dependency injection will be configured.

Docker, cloud deployment and microservices are excluded from this project.

---

## 3. Development Phases

## Phase 0 — Project Foundation and Documentation

**Objective:** Establish a clean and documented project baseline.

### Activities

1. Create the solution and [ASP.NET](http://ASP.NET) Core Web API project.
2. Configure the development environment in JetBrains Rider.
3. Establish the root-level `.gitignore`.
4. Verify the application builds successfully.
5. Verify the application runs over HTTPS.
6. Verify OpenAPI document generation.
7. Remove unnecessary template-generated sample functionality.
8. Prepare project documentation.
9. Investigate and resolve outstanding build warnings.
10. Review the complete source tree.
11. Initialize Git and prepare the first commit.

### Deliverables

- Initial solution.
- [ASP.NET](http://ASP.NET) Core API project.
- Root-level `.gitignore`.
- Project documentation.
- Initial Git commit.

### Acceptance Criteria

- Solution builds without errors.
- Build warnings have been investigated and addressed or explicitly justified.
- API starts successfully.
- HTTPS endpoint works.
- OpenAPI document is generated successfully.
- Template-specific sample functionality has been removed.
- Documentation reflects the actual project state.
- Git repository is ready for continued development.

### Current Status

**Completed.**

The initial solution and API project were created, the application was built and run successfully, OpenAPI generation was verified, and the template-generated WeatherForecast functionality was removed.

The initial project foundation and documentation were committed.

---

## Phase 1 — Application Structure and Configuration

**Objective:** Establish the layered application structure and prepare the solution for business functionality.

### Activities

1. Create the Application project.
2. Create the Domain project.
3. Create the Infrastructure project.
4. Add appropriate project references.
5. Configure dependency injection.
6. Organize the API project.
7. Establish basic configuration conventions.
8. Establish error-handling conventions.
9. Introduce request and response DTO conventions.
10. Verify the complete solution builds successfully.

### Expected Solution Structure

```
BusinessOperations.PaymentManagement/
│
├── doc/
│   ├── EXECUTIVE_OVERVIEW.md
│   ├── ARCHITECTURE.md
│   ├── DEVELOPMENT_PLAN.md
│   ├── TESTING_STRATEGY.md
│   └── BUILD_EXECUTION.md
│
├── BusinessOperations.API/
│
├── BusinessOperations.Application/
│
├── BusinessOperations.Domain/
│
├── BusinessOperations.Infrastructure/
│
├── BusinessOperations.PaymentManagement.sln
│
├── .gitignore
└── README.md
```

### Acceptance Criteria

- All four projects build successfully.
- Project references follow the agreed dependency direction.
- API controllers do not directly implement business or persistence logic.
- Application interfaces are separated from their Infrastructure implementations.
- Dependency injection is configured through the API composition root.
- Application configuration is separated from application code.
- Request and response DTO conventions are established.
- The structure remains simple and understandable.

### Current Status

**In Progress.**

Completed:

- Application project created.
- Domain project created.
- Infrastructure project created.
- Project references configured.
- Project dependency direction verified.
- Complete solution build successful.

Pending:

- Dependency injection configuration.
- API project organization.
- Configuration conventions.
- Error-handling conventions.
- Request and response DTO conventions.

Our latest decision is:

| Capability | DTO type           |
| ---------- | ------------------ |
| Customers  | Immutable `record` |
| Inventory  | Immutable `record` |
| Products   | Mutable `class`    |
| Orders     | Mutable `class`    |
| Payments   | Mutable `class`    |

The DTO type conventions have been agreed upon. Actual DTO implementation

will take place alongside the relevant business capabilities.

---

## Phase 2 — Database Integration

**Objective:** Establish PostgreSQL persistence.

### Activities

1. Configure PostgreSQL 16.
2. Add Entity Framework Core dependencies.
3. Add the Npgsql EF Core provider.
4. Configure the application's database context.
5. Establish database connection configuration.
6. Configure development credentials securely.
7. Create the initial database migration.
8. Apply the migration.
9. Verify database connectivity and persistence.

### Acceptance Criteria

- Application connects successfully to PostgreSQL.
- EF Core can create and apply migrations.
- Database schema is created successfully.
- Database credentials are not committed to Git.
- Basic persistence operations work.

---

## Phase 3 — Customer Management

**Objective:** Implement customer management functionality.

### Planned Features

- Create customer.
- Retrieve customer by identifier.
- Retrieve customer list.
- Update customer details.
- Validate customer information.

### Activities

1. Define the Customer domain entity.
2. Define application use cases.
3. Define persistence requirements.
4. Implement database persistence.
5. Expose customer API endpoints.
6. Implement request validation.
7. Add appropriate tests.

### Acceptance Criteria

- Customer records can be created and retrieved.
- Customer information can be updated.
- Invalid customer data is rejected.
- Data persists correctly.
- API responses and error handling are consistent.

---

## Phase 4 — Product Management

**Objective:** Implement product information management.

### Planned Features

- Create product.
- Retrieve product.
- Retrieve product list.
- Update product details.
- Maintain product pricing.
- Manage product availability.

### Activities

1. Define the Product domain entity.
2. Define application use cases.
3. Implement persistence.
4. Expose product API endpoints.
5. Implement validation.
6. Add automated tests.

### Acceptance Criteria

- Products can be created and retrieved.
- Product details can be updated.
- Product prices are validated.
- Product availability is represented consistently.
- Data persists correctly.

---

## Phase 5 — Inventory Management

**Objective:** Implement inventory tracking and stock management.

### Planned Features

- Maintain product stock quantities.
- Retrieve available stock.
- Check product availability.
- Update stock quantities.
- Prevent invalid stock operations.

### Activities

1. Define inventory-related domain concepts.
2. Establish product and inventory relationships.
3. Implement stock management use cases.
4. Implement persistence.
5. Expose inventory API endpoints.
6. Add validation and business rules.
7. Test stock updates and availability checks.

### Acceptance Criteria

- Stock quantities can be maintained.
- Availability can be checked.
- Invalid stock operations are rejected.
- Inventory updates remain consistent.
- Concurrent stock changes are considered and handled appropriately for the implemented workflow.

---

## Phase 6 — Order Management

**Objective:** Implement customer order processing.

### Planned Features

- Create customer orders.
- Add products to orders.
- Calculate order totals.
- Retrieve order details.
- Track order status.
- Validate product availability.

### Activities

1. Define Order and OrderItem domain entities.
2. Establish customer and product relationships.
3. Define order creation use cases.
4. Implement order total calculation.
5. Integrate inventory availability checks.
6. Implement order persistence.
7. Expose order API endpoints.
8. Add automated tests.

### Acceptance Criteria

- Orders can be created for valid customers.
- Orders contain valid products and quantities.
- Order totals are calculated correctly.
- Insufficient stock is handled appropriately.
- Order records persist correctly.
- Invalid orders are rejected.

---

## Phase 7 — Payment Management Foundation

**Objective:** Establish the internal payment management functionality before integrating the external gateway.

### Planned Features

- Initiate payment requests.
- Maintain payment records.
- Associate payments with orders.
- Track payment status.
- Maintain gateway references.
- Record transaction history.

### Activities

1. Define Payment and PaymentTransaction domain entities.
2. Define supported payment states and transitions.
3. Establish payment and order relationships.
4. Implement payment application use cases.
5. Implement persistence.
6. Expose relevant payment API endpoints.
7. Add automated tests.

### Acceptance Criteria

- Payment records can be associated with orders.
- Payment states follow defined business rules.
- Transaction references are maintained.
- Payment history can be retrieved.
- Invalid payment state transitions are rejected.

---

## Phase 8 — Payment Gateway Integration: REST Approach

**Objective:** Implement synchronous REST-based payment integration.

### Activities

1. Finalize the payment gateway selection.
2. Configure the gateway's test environment.
3. Set up credentials securely.
4. Study the gateway's API and integration requirements.
5. Implement payment initiation.
6. Handle gateway responses.
7. Store gateway transaction references.
8. Implement payment verification.
9. Handle successful, failed and pending payment outcomes.
10. Add automated tests.

The proposed gateway is Razorpay in Test Mode, subject to confirmation.

### Acceptance Criteria

- Application can initiate a payment through the gateway's test environment.
- Gateway responses are handled correctly.
- Payment verification uses trusted gateway information.
- Payment status is updated appropriately.
- Gateway errors and unsuccessful transactions are handled.
- Credentials are never exposed in source control.

---

## Phase 9 — Payment Gateway Integration: Webhook Approach

**Objective:** Implement asynchronous payment notification processing.

### Activities

1. Understand the gateway's webhook event structure.
2. Configure a webhook endpoint.
3. Implement webhook signature verification.
4. Validate incoming events.
5. Handle duplicate event delivery.
6. Handle repeated and out-of-order notifications safely.
7. Update payment records.
8. Return appropriate webhook acknowledgements.
9. Add automated tests.

### Acceptance Criteria

- Valid webhook events are accepted.
- Invalid signatures are rejected.
- Duplicate events do not cause duplicate business operations.
- Payment status is updated consistently.
- Unexpected events are handled safely.
- Webhook processing is covered by automated tests.

---

## Phase 10 — End-to-End Integration and Hardening

**Objective:** Validate the complete business workflow.

### Activities

1. Validate customer-to-order workflows.
2. Validate product and inventory integration.
3. Validate order-to-payment workflows.
4. Validate REST-based payment verification.
5. Validate webhook-based payment updates.
6. Review transaction consistency.
7. Review error handling.
8. Review configuration and secret management.
9. Review API documentation.
10. Execute the complete automated test suite.
11. Update project documentation.

### Acceptance Criteria

- Core business workflows function end to end.
- Payment outcomes are reflected correctly.
- Inventory and order records remain consistent.
- Error scenarios are handled appropriately.
- Automated tests pass.
- Documentation matches the implemented solution.

---

## 4. Implementation Sequence

The overall development sequence is:

```
Project Foundation
       |
       v
Application Structure
       |
       v
Database Integration
       |
       v
Customer Management
       |
       v
Product Management
       |
       v
Inventory Management
       |
       v
Order Management
       |
       v
Payment Management
       |
       v
REST Payment Integration
       |
       v
Webhook Integration
       |
       v
End-to-End Testing
       |
       v
Project Completion
```

Each phase will be reviewed before moving to the next phase.

A phase will be considered complete only after its acceptance criteria have been verified.

---

## 5. Development and Git Workflow

Development will follow a controlled workflow.

### 5.1 Implementation Cycle

For each feature:

1. Understand the business requirement.
2. Identify the affected application layers.
3. Define the expected behavior.
4. Write tests where appropriate.
5. Implement the functionality.
6. Run the relevant tests.
7. Review the code.
8. Update documentation where necessary.
9. Review Git changes.
10. Commit the completed work.

### 5.2 Git Practices

- Keep commits focused on logical changes.
- Use meaningful commit messages.
- Avoid committing secrets, build artifacts and IDE-specific files.
- Review Git changes before committing.
- Keep the main development branch in a buildable state.

### 5.3 Development Discipline

Implementation will proceed incrementally.

A phase will not be considered complete merely because its code has been written. Its acceptance criteria must be verified.

---

## 6. Project Scope and Constraints

The following are excluded from the initial project:

- Docker and container orchestration.
- Cloud deployment.
- Microservices.
- Domain-Driven Design.
- Frontend application development.
- Production payment processing.

The initial focus is a single [ASP.NET](http://ASP.NET) Core Web API solution with PostgreSQL persistence and payment gateway integration using a test environment.

The four-project structure provides separation of responsibilities without introducing microservices or unnecessary architectural complexity.

---

## 7. Project Completion Criteria

The project will be considered complete when:

1. Customer management is implemented.
2. Product management is implemented.
3. Inventory management is implemented.
4. Order management is implemented.
5. Payment management is implemented.
6. REST-based payment integration is functional in the gateway test environment.
7. Webhook-based payment processing is functional.
8. Important business workflows are covered by automated tests.
9. Application configuration and secrets are handled securely.
10. Project documentation is complete and consistent with the implementation.
11. The solution builds successfully and the application runs correctly.

---

## 8. Development Status

**Current Phase: Phase 1 — Application Structure and Configuration.**

### Phase Completion Summary

| Phase    | Description                             | Status      |
| -------- | --------------------------------------- | ----------- |
| Phase 0  | Project Foundation and Documentation    | Completed   |
| Phase 1  | Application Structure and Configuration | In Progress |
| Phase 2  | Database Integration                    | Pending     |
| Phase 3  | Customer Management                     | Pending     |
| Phase 4  | Product Management                      | Pending     |
| Phase 5  | Inventory Management                    | Pending     |
| Phase 6  | Order Management                        | Pending     |
| Phase 7  | Payment Management Foundation           | Pending     |
| Phase 8  | REST Payment Integration                | Pending     |
| Phase 9  | Webhook Integration                     | Pending     |
| Phase 10 | End-to-End Integration and Hardening    | Pending     |

### Completed Work

- .NET 10 solution and API project created.
- JetBrains Rider development environment configured.
- Root `.gitignore` established.
- OpenAPI configured and verified.
- NuGet dependency vulnerability investigated and resolved.
- Application, Domain and Infrastructure projects created.
- Four-project architecture established.
- Project references configured and verified.
- Complete solution build successful.
- HTTPS application startup verified.
- Project documentation established and updated.
- Application and Infrastructure dependency injection extensions created.
- API composition root configured for Application and Infrastructure services.
- ASP.NET Core Problem Details services and global exception-handling middleware configured.
- Application configuration conventions established.
- Request and response DTO design conventions agreed.

### Remaining Work in Phase 1

- Update project documentation to reflect the implemented foundation.
- Review all Phase 1 implementation and documentation changes.
- Verify the complete solution builds successfully.
- Verify the final Git working tree and review all changes.
- Complete the Phase 1 Git commit and GitHub push after approval.

### Next Phase

After Phase 1 acceptance criteria are satisfied, proceed to **Phase 2 — Database Integration**, beginning with PostgreSQL configuration and the Entity Framework Core/Npgsql setup.

---

**Project:** Business Operations &amp; Payment Management

**Solution:** BusinessOperations.PaymentManagement

**Framework:** .NET 10

**Development Environment:** JetBrains Rider

**Architecture:** Four-project layered monolith

**Development Approach:** Incremental, feature-oriented development

**Current Status:** Phase 1 — In Progress
