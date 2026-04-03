# OpsFlow Platform

OpsFlow is a Cloud-native workflow and operations platform demonstrating modern .NET architecture, observability, and AI integration.

## Current Scope
- Modular monolith architecture
- Work item creation API
- Domain-driven business rules
- FluentValidation-based request validation
- Test coverage across domain, application, and API

## Architecture
- `OpsFlow.Domain` — business rules and entities
- `OpsFlow.Application` — use cases and contracts
- `OpsFlow.Infrastructure` — technical implementations
- `OpsFlow.Api` — HTTP surface and composition root
- `OpsFlow.Tests` — automated test suite

## Architecture Decisions
- Modular monolith to avoid premature distribution
- Domain-driven design principles applied selectively
- Separation of concerns across layers

## Design Principles
- Domain invariants enforced at entity level
- Validation at application boundary
- Infrastructure abstracted behind interfaces

## Roadmap
- Query endpoints
- State transitions
- Audit logging
- Observability (OpenTelemetry)
- Cloud deployment (Azure)
- AI-assisted workflows