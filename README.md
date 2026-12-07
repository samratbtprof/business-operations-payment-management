# Business Operations &amp; Payment Management

A business operations management application built with **C#, [ASP.NET](http://ASP.NET) Core Web API and PostgreSQL**, with planned integration of an external payment gateway through REST APIs and webhooks.

**Project Status:** Initial setup and documentation completed; feature development pending.

---

## 1. Overview

Business Operations &amp; Payment Management is a practical business application designed to manage essential operational activities through a centralized REST API.

The application aims to support:

- Customer Management
- Product Management
- Inventory Management
- Order Management
- Payment Management
- Payment Transaction History

A key focus of this project is payment gateway integration through two approaches:

1. **REST-based integration** — Initiating and verifying payment transactions through gateway APIs.
2. **Webhook-based integration** — Receiving asynchronous payment notifications and updating transaction status.

The project is being developed as a software engineering portfolio initiative, emphasizing practical business requirements, maintainable architecture, database integration and reliable external service communication.

## 2. Business Problem

Businesses need to manage customers, products, inventory, orders and payments consistently.

When these operations are maintained independently, it can become difficult to:

- Maintain accurate customer and order information.
- Track product availability.
- Monitor order and payment status.
- Reconcile payment transactions.
- Handle asynchronous payment confirmations.

This application aims to provide a centralized solution for these operational requirements.

## 3. Planned Features

| Module                   | Capabilities                                       |
| ------------------------ | -------------------------------------------------- |
| Customer Management      | Create, retrieve and update customers              |
| Product Management       | Manage product information and pricing             |
| Inventory Management     | Track stock and product availability               |
| Order Management         | Create orders and manage order status              |
| Payment Management       | Initiate payments and maintain payment records     |
| REST Payment Integration | Initiate and verify gateway transactions           |
| Webhook Integration      | Process asynchronous payment notifications         |
| Transaction History      | Maintain payment references and transaction status |

Features will be implemented incrementally. The table describes the intended scope, not the current implementation status.

## 4. Technology Stack

| Area              | Technology                             |
| ----------------- | -------------------------------------- |
| Language          | C#                                     |
| Framework         | [ASP.NET](http://ASP.NET) Core Web API |
| Runtime           | .NET 10                                |
| IDE               | JetBrains Rider                        |
| API Style         | Controller-based REST API              |
| API Documentation | OpenAPI                                |
| Database          | PostgreSQL 16                          |
| ORM               | Entity Framework Core (planned)        |
| Database Provider | Npgsql (planned)                       |
| Testing           | xUnit (planned)                        |
| Version Control   | Git and GitHub                         |

**Payment Gateway:** Razorpay Test Mode is the proposed integration target, subject to confirmation.

## 5. Architecture

The application will follow a **Layered Monolithic Architecture**.

The planned logical layers are:

| Layer          | Responsibility                                  |
| -------------- | ----------------------------------------------- |
| API            | HTTP endpoints, request handling and responses  |
| Application    | Application use cases and workflow coordination |
| Domain         | Business entities and business rules            |
| Infrastructure | Database persistence and external integrations  |

The application will initially be delivered as a single [ASP.NET](http://ASP.NET) Core Web API.

The project intentionally excludes microservices and Domain-Driven Design to maintain a focused and practical implementation.

## 6. Payment Integration

Payment integration is a major learning and implementation objective.

### REST-Based Integration

The application will communicate with the payment gateway through REST APIs to:

- Initiate payment transactions.
- Handle gateway responses.
- Maintain gateway transaction references.
- Verify payment outcomes.
- Update internal payment status.

### Webhook-Based Integration

The application will expose a webhook endpoint to:

- Receive payment notifications.
- Verify webhook signatures.
- Validate incoming events.
- Prevent duplicate event processing.
- Synchronize payment status.

Both approaches will initially use the gateway's test environment rather than real payment processing.

## 7. Development Approach

Development will follow an incremental, feature-oriented approach.

Key practices include:

- Layered application design.
- Test-Driven Development (Red-Green-Refactor).
- Unit and integration testing.
- API and end-to-end testing.
- Secure configuration and secret management.
- Focused Git commits.
- Technical documentation maintained alongside development.

## 8. Repository Structure

The planned solution structure is:

```
BusinessOperations.PaymentManagement/
│
├── doc/
│   ├── EXECUTIVE_OVERVIEW.md
│   ├── ARCHITECTURE.md
│   ├── DEVELOPMENT_PLAN.md
│   ├── TESTING_STRATEGY.md
│   └── README.md
│
├── BusinessOperations.API/
│
├── BusinessOperations.Application/       (planned)
│
├── BusinessOperations.Domain/            (planned)
│
├── BusinessOperations.Infrastructure/    (planned)
│
├── BusinessOperations.Tests/              (planned)
│
├── .gitignore
└── BusinessOperations.PaymentManagement.sln
```

The additional projects will be introduced as the corresponding development phases begin.

## 9. Getting Started

### Prerequisites

The following tools and software will be required as development progresses:

- JetBrains Rider.
- .NET 10 SDK.
- PostgreSQL 16.
- Git.

The .NET SDK must be available to the development environment. The initial solution has been created and built using the SDK configured through JetBrains Rider.

### Clone the Repository

```
git clone <repository-url>
cd business-operations-payment-management
```

### Open the Solution

Open the following solution file in JetBrains Rider:

```
BusinessOperations.PaymentManagement.sln
```

### Build the Application

Build the solution using Rider's Build Solution functionality.

Alternatively, when the .NET SDK is available in the terminal:

```
dotnet build
```

### Run the Application

Run the `BusinessOperations.API` project using the HTTPS launch profile in Rider.

The current development launch URLs are:

```
https://localhost:7291
http://localhost:5150
```

The application currently exposes the OpenAPI document at:

```
https://localhost:7291/openapi/v1.json
```

The root URL does not currently have a mapped endpoint, so an HTTP 404 response at `/` is expected.

**Note:** These URLs are the current local development settings and may change during future configuration updates.

## 10. API Testing

JetBrains Rider's HTTP Client will be used for manual API testing.

The project includes an HTTP request file:

```
BusinessOperations.API.http
```

It will be expanded as the application endpoints are implemented.

Automated API and integration testing will be introduced during subsequent development phases.

## 11. Configuration and Security

Application configuration and sensitive information will be handled separately.

The following practices will be followed:

- Do not commit API keys or payment gateway credentials.
- Use .NET User Secrets for local development secrets where appropriate.
- Validate payment gateway responses.
- Verify webhook signatures.
- Avoid logging sensitive payment information.
- Do not trust client-provided payment status without verification.

Payment gateway credentials and database connection secrets will be configured when those integrations are implemented.

## 12. Documentation

Detailed project documentation is maintained in the `doc/` directory.

| Document                                     | Description                                             |
| -------------------------------------------- | ------------------------------------------------------- |
| EXECUTIVE\_[OVERVIEW.md](http://OVERVIEW.md) | Business objectives, scope and expected outcomes        |
| [ARCHITECTURE.md](http://ARCHITECTURE.md)    | Application architecture and component responsibilities |
| DEVELOPMENT\_[PLAN.md](http://PLAN.md)       | Implementation phases and acceptance criteria           |
| TESTING\_[STRATEGY.md](http://STRATEGY.md)   | TDD methodology and testing approach                    |
| [README.md](http://README.md)                | Project introduction and setup instructions             |

```
- [Executive Overview](doc/EXECUTIVE_OVERVIEW.md)
- [Architecture](doc/ARCHITECTURE.md)
- [Development Plan](doc/DEVELOPMENT_PLAN.md)
- [Testing Strategy](doc/TESTING_STRATEGY.md)
- [Build & Execution](doc/BUILD_EXECUTION.md)
```

## 13. Project Scope and Non-Goals

The initial project deliberately excludes:

- Docker and container orchestration.
- Cloud deployment.
- Microservices architecture.
- Domain-Driven Design.
- Frontend application development.
- Production payment processing.

The focus is on developing a practical business application with database persistence and external payment gateway integration.

## 14. Development Roadmap

The planned implementation sequence is:

1. Project Foundation and Documentation
2. Application Structure and Configuration
3. Database Integration
4. Customer Management
5. Product Management
6. Inventory Management
7. Order Management
8. Payment Management Foundation
9. REST-Based Payment Gateway Integration
10. Webhook-Based Payment Integration
11. End-to-End Integration and Hardening

Refer to [DEVELOPMENT\_](DEVELOPMENT_PLAN.md)[PLAN.md](http://PLAN.md) for detailed activities and acceptance criteria.

## 15. Current Project Status

**Current Status: Initial solution setup and documentation completed; feature development pending.**

Completed:

- [ASP.NET](http://ASP.NET) Core Web API solution created.
- .NET 10 configured.
- Controller-based API project created.
- OpenAPI configured.
- Local HTTPS execution verified.
- Initial API endpoint verified.
- Root `.gitignore` established.
- Project documentation prepared.

Planned:

- Layered application projects.
- PostgreSQL integration.
- Customer, product, inventory and order functionality.
- Payment management.
- REST and webhook payment integration.
- Automated testing.

The implementation status will be updated as development progresses.

---

## License

License to be determined.
