# Business Operations &amp; Payment Management

# Architecture Document

## 1. Introduction

### 1.1 Purpose

This document describes the architecture of the Business Operations &amp; Payment Management application.

It establishes the application layers, their responsibilities, project dependencies, interaction between components, data persistence approach and integration strategy for external payment services.

It serves as the architectural reference throughout development.

### 1.2 Architectural Objectives

The architecture aims to achieve the following:

- Maintain clear separation of responsibilities.
- Keep business logic independent of HTTP and database implementation details.
- Support maintainable and testable application components.
- Provide reliable database access and transaction handling.
- Integrate external payment services through well-defined interfaces.
- Support synchronous REST communication and asynchronous webhook notifications.
- Avoid unnecessary architectural complexity.

### 1.3 Architectural Style

The application follows a **Layered Monolithic Architecture**.

All application capabilities will initially be delivered through a single [ASP.NET](http://ASP.NET) Core Web API application and deployed as one logical application.

The codebase is separated into four projects to maintain clear responsibilities and controlled dependencies.

This project does not implement microservices, distributed services or a full Domain-Driven Design architecture.

---

## 2. High-Level Architecture

The solution consists of four projects:

1. API Layer
2. Application Layer
3. Domain Layer
4. Infrastructure Layer

### 2.1 Architecture Overview

```
                 Client / API Consumer
                          |
                          v
                 BusinessOperations.API
                          |
                          v
                BusinessOperations.Application
                          |
                          v
                  BusinessOperations.Domain

                 BusinessOperations.Infrastructure
                       /              \
                      v                v
                 PostgreSQL      Payment Gateway
                                  REST APIs
                                  Webhooks
```

The API layer receives external requests and delegates application operations to the Application layer.

The Application layer coordinates use cases and invokes the required business operations.

The Domain layer contains core business concepts and business rules.

The Infrastructure layer provides technical implementations for database persistence and external service communication.

The dependency direction is deliberately controlled: business and application logic should not depend directly on infrastructure implementation details.

### 2.2 Project Dependency Structure

The following project references have been configured:

| Project                           | Project References          |
| --------------------------------- | --------------------------- |
| BusinessOperations.API            | Application, Infrastructure |
| BusinessOperations.Application    | Domain                      |
| BusinessOperations.Domain         | None                        |
| BusinessOperations.Infrastructure | Application, Domain         |

The resulting dependency structure is:

```
API
 ├── Application
 │     └── Domain
 │
 └── Infrastructure
       ├── Application
       └── Domain
```

The Domain project has no project dependencies.

The Application project depends on Domain but does not reference Infrastructure.

Infrastructure depends on Application and Domain so that it can implement the abstractions defined by Application and work with Domain entities.

The API references Infrastructure to configure and register infrastructure implementations.

### 2.3 Dependency Inversion and Interface Contracts

The solution uses interfaces selectively to maintain separation between application workflows and technical implementations.

The Application layer defines interfaces representing capabilities it requires from external or technical components.

The Infrastructure layer implements these interfaces.

Examples include:

| Application Interface | Infrastructure Implementation |
| --------------------- | ----------------------------- |
| IOrderRepository      | OrderRepository               |
| IPaymentGateway       | RazorpayPaymentGateway        |
| ICustomerRepository   | CustomerRepository            |

These are illustrative examples of the intended design; individual interfaces and implementations will be introduced when their functionality is developed.

The principle is:

- Application defines what it needs.
- Infrastructure provides how that requirement is fulfilled.
- Application does not depend on the concrete Infrastructure implementation.

This approach is an application of Dependency Inversion.

Interfaces will be introduced where they provide meaningful abstraction, particularly for database access and external integrations. Not every class or entity will require an interface.

### 2.4 Dependency Injection

Dependency Injection will be used to connect application services with their required implementations.

The API project's `Program.cs` acts as the composition root, where application and infrastructure services will be registered.

For example, when the relevant interface and implementation have been created:

```
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
```

The .NET dependency injection container will provide the registered implementation to classes that request the interface.

The solution uses separate registration extension methods:

-  `AddApplication()` in the Application project.
-  `AddInfrastructure(IConfiguration configuration)` in the Infrastructure project.

The API project's `Program.cs` invokes both methods, keeping the composition root

centralized.

The registration methods will be populated incrementally as application services,

repositories, database contexts and external integration components are implemented.

### 2.5 Exception Handling and Error Responses

The API uses [ASP.NET](http://ASP.NET) Core's built-in exception-handling middleware and Problem Details

support.

- `AddProblemDetails()` registers the Problem Details service.

- `UseExceptionHandler()` provides centralized handling of unhandled exceptions.

- Unexpected unhandled exceptions are intended to produce generic HTTP 500 responses
    without exposing internal implementation details in production.

- Expected business failures will be mapped to appropriate HTTP status codes and

     Problem Details responses as business exceptions are introduced.

The actual exception-response behavior will be verified when the first API endpoints

are implemented.

---

## 3. Application Layers and Responsibilities

### 3.1 API Layer

**Project:** `BusinessOperations.API`

**Primary responsibility:** Handle HTTP communication.

The API layer will:

- Expose REST endpoints.
- Receive and validate incoming requests.
- Convert incoming data into application-level requests.
- Invoke Application layer operations.
- Return appropriate HTTP responses.
- Apply API-level exception handling and response conventions.
- Receive payment gateway webhook notifications.

The API project will contain [ASP.NET](http://ASP.NET) Core controllers and related HTTP-specific components.

It should not contain substantial business logic or direct database operations.

### 3.2 Application Layer

**Project:** `BusinessOperations.Application`

**Primary responsibility:** Coordinate application use cases.

The Application layer will:

- Implement application workflows.
- Coordinate customer, product, inventory and order operations.
- Coordinate payment initiation and verification workflows.
- Interact with Domain objects.
- Define repository and service abstractions where appropriate.
- Coordinate transaction boundaries where required.
- Handle application-level validation and workflow rules.

Examples of application use cases:

- Create Customer.
- Register Product.
- Update Inventory.
- Create Order.
- Initiate Payment.
- Verify Payment.
- Process Payment Webhook.
- Retrieve Payment History.

The Application project references Domain but does not reference Infrastructure.

### 3.3 Domain Layer

**Project:** `BusinessOperations.Domain`

**Primary responsibility:** Represent core business concepts and rules.

The Domain layer will contain business entities and rules required by the application.

Planned business concepts include:

- Customer
- Product
- Inventory
- Order
- Order Item
- Payment
- Payment Transaction

Examples of business rules include:

- An order must contain valid order items.
- An order must have a valid customer.
- Payment amounts must be valid.
- Payment status transitions must follow defined rules.
- A payment confirmation must not incorrectly overwrite an already finalized transaction.

The Domain project must remain independent of [ASP.NET](http://ASP.NET) Core, Entity Framework Core and payment gateway SDKs.

### 3.4 Infrastructure Layer

**Project:** `BusinessOperations.Infrastructure`

**Primary responsibility:** Provide technical implementations and external integrations.

The Infrastructure layer will handle:

- PostgreSQL database connectivity.
- Entity Framework Core configuration.
- Database persistence implementations.
- Repository implementations.
- Payment gateway communication.
- External API integration.
- Payment webhook-related technical verification.
- Other infrastructure-specific services.

The Infrastructure project implements the abstractions required by the Application layer.

It also references Domain to work with the application's business entities.

---

## 4. Solution Structure

The current solution structure is:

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
│   ├── Controllers/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   └── BusinessOperations.API.csproj
│
├── BusinessOperations.Application/
│   └── BusinessOperations.Application.csproj
│
├── BusinessOperations.Domain/
│   └── BusinessOperations.Domain.csproj
│
├── BusinessOperations.Infrastructure/
│   └── BusinessOperations.Infrastructure.csproj
│
├── BusinessOperations.PaymentManagement.sln
├── README.md
└── .gitignore
```

The four projects have been created and their project references configured.

The internal folder organization will be introduced incrementally as implementation requires it rather than creating unnecessary empty structures upfront.

---

## 5. Business Module Architecture

The application will support the following functional modules.

### 5.1 Customer Management

Responsible for maintaining customer information.

Planned operations:

- Create customer.
- Retrieve customer.
- Update customer details.
- Retrieve customer information associated with orders.

### 5.2 Product Management

Responsible for maintaining product information.

Planned operations:

- Create product.
- Retrieve product.
- Update product details.
- Maintain product pricing.
- Manage product availability.

### 5.3 Inventory Management

Responsible for maintaining stock information.

Planned operations:

- Maintain stock quantities.
- Check product availability.
- Update stock during relevant business operations.
- Prevent invalid stock operations.

Inventory changes associated with order processing must be handled consistently to avoid incorrect stock quantities.

### 5.4 Order Management

Responsible for managing customer orders.

Planned operations:

- Create order.
- Add order items.
- Calculate order totals.
- Retrieve order details.
- Track order status.
- Coordinate inventory and payment workflows.

### 5.5 Payment Management

Responsible for managing payment-related operations.

Planned operations:

- Initiate payment.
- Verify payment.
- Maintain payment status.
- Record payment transactions.
- Handle payment failures.
- Process payment notifications.
- Retrieve payment history.

Payment processing will be integrated with an external payment gateway.

---

## 6. Payment Integration Architecture

Payment integration is a major architectural component of this project.

Two integration approaches will be implemented.

### 6.1 REST-Based Payment Integration

This approach uses the payment gateway's REST APIs to initiate and verify payment transactions.

#### Planned Workflow

```
Client
  |
  | Create Payment Request
  v
Business Operations API
  |
  v
Application Layer
  |
  v
Payment Integration Abstraction
  |
  | REST API Request
  v
Payment Gateway
  |
  | Gateway Response
  v
Infrastructure Implementation
  |
  v
Application Layer
  |
  v
Database
```

The workflow will include:

1. The client requests payment initiation.
2. The application validates the order and payment amount.
3. The application communicates with the payment gateway through an abstraction.
4. The gateway returns the relevant payment information.
5. The application records the gateway reference and payment state.
6. Payment verification is performed through the gateway's supported API.
7. The application updates the payment record based on verified information.

The exact request and response contracts will depend on the selected gateway.

### 6.2 Webhook-Based Payment Integration

A webhook allows the payment gateway to notify the application about payment events.

Unlike a synchronous REST request, webhook notifications are delivered asynchronously.

#### Planned Workflow

```
Payment Gateway
      |
      | Payment Event Notification
      v
BusinessOperations.API
      |
      v
Webhook Endpoint
      |
      v
Technical Signature Verification
      |
      v
Application Layer
      |
      v
Payment Processing
      |
      v
Infrastructure / PostgreSQL
      |
      v
Webhook Acknowledgement
```

The workflow will include:

1. A payment event occurs at the gateway.
2. The gateway sends a webhook notification.
3. The API receives the notification.
4. The webhook's authenticity is verified using the gateway's required signature verification mechanism.
5. The event is validated and checked for duplicate processing.
6. The payment record is updated according to the event and current transaction state.
7. The endpoint returns an appropriate acknowledgement.

Webhook processing must account for duplicate delivery, invalid signatures and events arriving more than once or out of order.

The implementation will follow the selected gateway's webhook delivery and acknowledgement requirements.

### 6.3 Payment Data and Security Considerations

The payment integration will follow these principles:

- Gateway credentials must not be committed to source control.
- Webhook signatures must be verified.
- Payment amounts and transaction references must be validated.
- Client-provided payment status must not be treated as authoritative.
- Payment state changes must be based on trusted gateway verification or authenticated notifications.
- Duplicate webhook events must not result in duplicate business operations.
- Sensitive payment information must not be logged unnecessarily.

The initial integration is expected to use Razorpay Test Mode, subject to final confirmation.

---

## 7. Database Architecture

### 7.1 Database

PostgreSQL 16 will be used as the relational database.

Entity Framework Core will provide the object-relational mapping functionality, with the Npgsql provider for PostgreSQL connectivity.

Database access and persistence implementations will reside in the Infrastructure project.

### 7.2 Planned Data Entities

The initial data model is expected to include:

| Entity             | Responsibility                                         |
| ------------------ | ------------------------------------------------------ |
| Customer           | Customer information                                   |
| Product            | Product information and pricing                        |
| Inventory          | Available product stock                                |
| Order              | Customer order information                             |
| OrderItem          | Individual products within an order                    |
| Payment            | Payment details and current status                     |
| PaymentTransaction | Gateway transaction references and transaction history |

The final database schema, relationships, constraints and indexes will be defined during implementation.

### 7.3 Data Consistency

The application must maintain data consistency across related business operations.

Particular attention will be given to:

- Order creation.
- Inventory updates.
- Payment initiation.
- Payment verification.
- Payment status updates.

Database transactions will be used where appropriate to ensure that related database changes succeed or fail consistently.

External payment gateway calls cannot be treated as part of a PostgreSQL database transaction. Their outcomes will be coordinated through explicit application workflows.

---

## 8. API Design Principles

The API will follow REST-oriented design principles.

The implementation will aim for:

- Resource-oriented endpoints.
- Appropriate HTTP methods.
- Consistent HTTP status codes.
- Request and response DTOs.
- Input validation.
- Consistent error responses.
- Clear endpoint documentation through OpenAPI.



### Request and Response DTO Conventions

Request and response DTOs will initially reside in the Application project, under

the `DTO` directory, separated into `Requests` and `Responses`.

DTOs will remain separate from Domain entities and persistence models.

The initial DTO type convention is:

```
| Business Capability | DTO Type |
| Customers | Immutable `record` |
| Inventory | Immutable `record` |
| Products | Mutable `class` |
| Orders | Mutable `class` |
| Payments | Mutable `class`
```

Immutable records should use positional parameters or init-only properties rather than

public setters.

This convention is a working architectural decision and may be revised if practical

implementation reveals disadvantages.

DTO validation, application-level business validation and Domain invariants will

remain separate responsibilities.

The API project will use [ASP.NET](http://ASP.NET) Core Controllers.

Endpoint naming and request/response contracts will be defined during the relevant development phases.

---

## 9. Configuration and Secret Management

Application configuration will be separated from application code.

The following principles will be followed:

- Non-sensitive configuration may be maintained in application configuration files.
- Development secrets will be managed using .NET User Secrets where appropriate.
- Payment gateway credentials will not be committed to Git.
- Production secret management is outside the initial project's scope but will be considered in future deployment planning.

---

## 10. Architectural Constraints and Non-Goals

The following constraints are intentional for this first project:

| Area                  | Decision                                         |
| --------------------- | ------------------------------------------------ |
| Architecture          | Layered monolithic application                   |
| Projects              | Four separate .NET projects                      |
| Deployment            | Single application                               |
| Framework             | .NET 10                                          |
| Database              | PostgreSQL 16                                    |
| API                   | [ASP.NET](http://ASP.NET) Core Web API           |
| ORM                   | Entity Framework Core                            |
| Persistence provider  | Npgsql                                           |
| Payment               | External gateway integration                     |
| Dependency management | .NET project references and Dependency Injection |
| Containers            | Docker excluded                                  |
| Cloud                 | Cloud deployment excluded                        |
| Microservices         | Not included                                     |
| DDD                   | Not included                                     |

These decisions keep the project focused on business application development, database integration and payment processing.

The presence of a separate Domain project does not mean that the project adopts full Domain-Driven Design. We will implement the business concepts and rules required by the application without introducing unnecessary DDD patterns.

---

## 11. Future Architectural Evolution

The architecture provides a reasonable foundation for future enhancements without introducing unnecessary complexity now.

Potential future enhancements include:

- Additional payment providers.
- Improved transaction reconciliation.
- Background processing for selected workflows.
- Audit logging.
- Reporting and analytics.
- Authentication and authorization.
- Frontend application integration.

These enhancements are not part of the initial implementation unless explicitly added to the development scope.

---

## 12. Architecture Status

**Status: Four-project architecture established; business implementation pending.**

The following structural work has been completed:

- .NET 10 [ASP.NET](http://ASP.NET) Core Web API project created.
- Three Class Library projects created:
  - BusinessOperations.Application
  - BusinessOperations.Domain
  - BusinessOperations.Infrastructure
- Project references configured according to the agreed dependency structure.
- Complete solution build verified successfully.

The following functionality remains to be implemented:

- Application use cases and interfaces.
- Domain entities and business rules.
- Infrastructure persistence and external integration implementations.
- PostgreSQL database integration.
- REST API endpoints.
- Payment gateway integration and webhook processing.
- Automated tests.

The architecture may be refined when implementation reveals concrete requirements, while preserving the agreed scope and design principles.

---

**Project:** Business Operations &amp; Payment Management
**Solution:** BusinessOperations.PaymentManagement
**Architecture:** Four-Project Layered Monolithic Architecture
**Framework:** .NET 10
**Database:** PostgreSQL 16
**Status:** Architecture established; business implementation pending
