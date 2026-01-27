# Order Processing System (.NET)

## Overview
This project implements a backend Order Processing System using .NET. The system supports order creation, retrieval, status updates, cancellation rules, and background processing while emphasizing clean code, problem-solving, and engineering discipline. The solution intentionally prioritizes clarity over complexity, correctness over cleverness, explicit business rules, and transparent, controlled use of AI tools.

## Architecture
The solution follows a simple layered architecture:
API Layer → Application / Service Layer → Domain Layer → Infrastructure Layer

API Layer responsibilities: HTTP controllers only, request validation and response mapping, no business logic.
Application / Service Layer responsibilities: core business logic, order operations, rule enforcement, orchestration of domain entities.
Domain Layer responsibilities: core entities, enums, and business invariants.
Infrastructure Layer responsibilities: database access using Entity Framework Core and background job implementation.
Test Project responsibilities: unit tests validating business rules and background processing.

## Domain Model
Order entity includes Id (GUID), CustomerId, Status (OrderStatus), CreatedAt, UpdatedAt, and a collection of OrderItem.
OrderItem includes ProductId, Quantity, and UnitPrice.
OrderStatus values: PENDING, PROCESSING, SHIPPED, DELIVERED, CANCELLED.

## Business Rules
Orders are created with status PENDING. Valid status transitions are PENDING to PROCESSING, PROCESSING to SHIPPED, SHIPPED to DELIVERED, and PENDING to CANCELLED. Orders can be cancelled only if the status is PENDING. Invalid status transitions are explicitly rejected. All business rules are enforced in the service or domain layer, not in controllers.

## API Features
The system supports creating an order with multiple items, retrieving order details by order ID, listing all orders with optional status filtering, updating order status with transition validation, and cancelling orders only when in PENDING status. Controllers are intentionally thin and delegate all logic to services.

## Background Processing
A background process runs every 5 minutes and updates orders from PENDING to PROCESSING. It is implemented using IHostedService and PeriodicTimer. Background logic is extracted into a service method for testability. The operation is idempotent and safe to re-run. No external schedulers or messaging systems are used.

## Persistence
Entity Framework Core is used with an InMemory database or SQLite. Configuration is kept minimal to maintain focus on business logic. No advanced database optimizations or premature abstractions are introduced.

## Ownership Enhancements
The solution includes explicit enforcement of valid order status transitions, automatic timestamp management using CreatedAt and UpdatedAt, and minimal unit tests validating core business behavior. No additional features are added beyond requirements to avoid scope creep.

## Testing Strategy
Tests focus on business behavior rather than infrastructure. Covered scenarios include cancelling an order only when status is PENDING and verifying that the background job updates PENDING orders to PROCESSING. Tests are small, focused, and isolated.

## AI Tool Usage
AI tools such as ChatGPT and Cursor were used intentionally. They were used to validate architecture and domain modeling decisions, explore background job implementation options in .NET, identify edge cases in order status transitions, and generate initial scaffolding for services and tests. Issues identified included business rules being placed in controllers, overly complex abstractions, and redundant code. These were corrected by moving rules into the service or domain layer, simplifying abstractions to match scope, and manually refactoring for clarity and maintainability. All AI-generated output was reviewed, refined, and validated manually. Final design and implementation decisions were made deliberately by the author.

## Design Assumptions and Constraints
Authentication and authorization were intentionally excluded. Pagination and advanced querying were not added beyond requirements. No microservices, CQRS, or event-driven architecture was introduced. Focus remained on clean code, clarity, and correctness.

## How to Run
Clone the repository, open the solution in Visual Studio or VS Code, restore dependencies, run the API project, and execute tests from the test project.

## Summary
This solution demonstrates clean code practices, structured problem solving, disciplined system design, explicit business rule enforcement, and responsible, transparent use of AI tools. The implementation is intentionally simple, readable, and easy to reason about.
