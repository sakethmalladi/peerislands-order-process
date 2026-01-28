# AI Tool Usage in Development

This document describes how AI was used during the development of the Order Processing System, what issues were identified during the process, and how they were resolved.

## Tool Used

Claude (Anthropic) via Claude Code CLI, integrated with VS Code.

## What AI Was Used For

### Design and Brainstorming

I used the AI as a sounding board before writing any code. I discussed the overall system architecture, layering strategy, and domain modeling with it. The conversations covered:

- Whether to use a single-project layout or a clean architecture split across Domain, Application, Infrastructure, and API projects. After discussing testability and separation of concerns, I chose the four-project structure.
- How to model order status transitions. I listed the statuses I wanted and the AI helped me think through which transitions should be valid and which should be blocked, resulting in the state machine design.
- Database strategy. I discussed SQL vs NoSQL. I made the final call on each based on what fit the project scope.

### Code Generation

AI wrote the boilerplate code including project structure, configuration setup, and dependency injection wiring. It also generated scaffolding for entities, the DbContext and its fluent configuration, repository implementation, DTOs, the REST controller, exception handling middleware, and the background processing job. I reviewed and directed every piece before it went into the project.

### Test Development

I defined the test scenarios I wanted: valid and invalid order creation, all valid and invalid status transitions, cancellation rules, and background job behavior. The AI wrote the xUnit test methods based on those requirements.

### Code Review

After the implementation was in place, I used the AI to review the codebase for correctness, consistency, and potential problems. This is where most of the issues below were caught.

## Issues Found and Corrections Made

### 1. No input validation on order creation

The `CreateOrderAsync` method in `OrderService` did not validate whether `customerId` was null or empty, or whether the items list was null or empty. This would have allowed invalid orders into the database. I added `ArgumentException` checks for blank customer IDs and null or empty item lists, along with corresponding unit tests to verify the validation.

### 2. Status transitions were not enforced declaratively

The status update logic used conditional checks that were hard to follow and error-prone. I replaced this with a `ValidTransitions` dictionary that maps each `OrderStatus` to its list of allowed next states. This made the rules readable and easy to verify. Any transition not explicitly listed in the dictionary is rejected with an `InvalidOperationException`.

### 3. Background job would crash on unhandled exceptions

The `OrderProcessingJob` background service did not have exception handling around its processing logic. A single failure in `ProcessPendingOrdersAsync` would terminate the hosted service permanently. I wrapped the logic in a try-catch with error logging so the job survives failures and continues running on the next interval.

### 4. Duplicated error handling in controllers

Each controller action had its own try-catch blocks to handle `KeyNotFoundException`, `InvalidOperationException`, and other exceptions. This caused repetition and inconsistency in error responses. I moved all exception handling into a centralized `ExceptionHandlingMiddleware` that maps exception types to HTTP status codes. The controllers now focus only on the happy path.

## Summary

AI was used throughout development for brainstorming, code generation, test writing, and code review. Four issues were identified during the process and each was corrected before the project was finalized. All architecture and design decisions were made by me after evaluating options the AI presented.
