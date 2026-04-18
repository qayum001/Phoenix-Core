# Phoenix Core Solution Architecture

## Overview
Phoenix Core is a gRPC-first backend built on a layered, onion-style architecture. The solution separates domain rules, application orchestration, infrastructure integrations, and presentation concerns to keep dependencies one-directional and maintainable.

Core patterns:
- CQRS with MediatR: commands and queries are modeled as request/handler pairs in the Application project.
- gRPC endpoints: API services map proto requests to Application DTOs, then return proto responses.
- EF Core persistence: database access is implemented behind application abstractions.
- Integrations: Kafka messaging and Quartz scheduling live in Infrastructure projects.

## Solution Design
The solution is organized into three conceptual layers:

1) Logic layer
- Phoenix.Core.Domain
- Phoenix.Core.Application

2) Execution layer (infrastructure implementations)
- Phoenix.Core.Persistence
- Phoenix.Core.MessageBroker
- Phoenix.Core.Scheduler

3) Presentation layer
- Phoenix.Core.API
- Phoenix.Core.Protos

Dependency flow is one-directional (outer layers depend on inner layers only):

Presentation -> Execution -> Logic

This aligns with onion architecture rules: Domain has no dependency on Application, and Application only depends on Domain and abstractions (for example, IApplicationDbContext). Infrastructure projects implement those abstractions and are wired up by the API.

## Project Roles

### Phoenix.Core.Domain
Path: Phoenix.Core/Core/Phoenix.Core.Domain
Type: class library
Responsibilities:
- Domain entities, value objects, domain enums, and domain events.
- Enforces invariants via constructors and factory methods.
- Contains no dependencies.

Key areas:
- Entities: Incident, Unit, User, etc.
- Value objects: validated primitives (for example, TextValue, Email).
- Domain events: IncidentCreatedDomainEvent, IncidentClosedDomainEvent, etc.

### Phoenix.Core.Application
Path: Phoenix.Core/Core/Phoenix.Core.Application
Type: class library
Responsibilities:
- CQRS commands/queries and their handlers using MediatR.
- DTOs that represent application-level data.
- Application exceptions and validation logic.
- Abstractions such as IApplicationDbContext.

Key areas:
- Commands and Queries organized by feature area (Incidents, Units, Users, Teams).
- DTOs for input/output of handlers.

### Phoenix.Core.Persistence
Path: Phoenix.Core/Persistence/Phoenix.Core.Persistence
Type: class library
Responsibilities:
- EF Core DbContext and entity configuration.
- Migrations and database wiring.
- Implements application persistence abstractions.

Key areas:
- Context/Configs: Fluent mappings for domain entities.
- Migrations: schema evolution history.

### Phoenix.Core.MessageBroker
Path: Phoenix.Core/Infrastructure/Phoenix.Core.MessageBroker
Type: class library
Responsibilities:
- Kafka integration for publishing messages.
- Message contracts and mapping from domain/application models.

Key areas:
- Messages and message mappers.
- DI extension methods for registration.

### Phoenix.Core.Scheduler
Path: Phoenix.Core/Infrastructure/Phoenix.Core.Scheduler
Type: class library
Responsibilities:
- Quartz-based scheduling infrastructure.
- DI wiring for background jobs.

Notes:
- Present in the solution and wired in, but currently unused.

### Phoenix.Core.Protos
Path: Phoenix.Core/Presentation/Phoenix.Core.Protos
Type: class library
Responsibilities:
- Compiles proto files into C# gRPC service and message types.
- Keeps generated proto types available for the API and tests.

Key areas:
- Protos source lives in the repo root under Protos/.
- Generated output lives under obj/Protos/ during build.

### Phoenix.Core.API
Path: Phoenix.Core/Presentation/Phoenix.Core.API
Type: ASP.NET Core gRPC service
Responsibilities:
- Hosts gRPC services (UserService, IncidentService, UnitService, TeamService, ShiftService).
- Maps proto requests to Application DTOs/commands/queries via MediatR.
- Wires up all modules using DI extension methods.

Composition (Program.cs):
- AddApplication()
- AddPersistence(configuration)
- AddMessageBroker()
- AddScheduler()

### Phoenix.Core.Api.Test
Path: Phoenix.Core/Test/Phoenix.Core.Api.Test
Type: xUnit test project
Responsibilities:
- Integration tests through gRPC clients.
- Uses WebApplicationFactory to host the API in-memory.
- Validates gRPC status codes and end-to-end behavior.

## Typical Request Flow
1) gRPC request arrives at Phoenix.Core.API.
2) Service maps request to Application DTO and sends a MediatR command/query.
3) Handler executes domain logic and persistence via IApplicationDbContext.
4) Results are mapped back to proto response and returned to the client.

## Key Conventions
- CQRS: Commands and queries are record types implementing IRequest<T>.
- Handlers use primary constructors for DI and are internal.
- Presentation maps proto types explicitly to Application DTOs and Domain enums.
- Domain entities are created through factory methods and raise domain events.

## Onion Slices (Feature Slices)
In onion-style architecture, a slice is a vertical, feature-focused set of changes that cuts through multiple layers (Presentation -> Application -> Domain -> Persistence/Infrastructure) but keeps dependencies flowing inward. A slice is typically named after a feature area and contains its own commands, queries, DTOs, and handlers, plus any domain updates and gRPC endpoints needed for that feature.

### Slices in this solution
The solution is organized into feature slices that show up as folders and services, for example:
- Incidents
- Units
- Users
- Teams
- Shifts

You can see the slice organization primarily in `Phoenix.Core/Core/Phoenix.Core.Application/*` and in the matching gRPC services under `Phoenix.Core/Presentation/Phoenix.Core.API/Services`.

### Rules for developing one slice of logic
Use these rules when adding or extending a feature slice:
1) Start in Application: add or update DTOs, commands, queries, and handlers under `Application/<SliceName>/...`.
2) Keep handlers internal, use MediatR request/handler pairs, and pass CancellationToken to async EF calls.
3) Domain changes (if needed) go only in Domain: entities, value objects, and domain events. Do not reference Application or Persistence from Domain.
4) Persistence stays behind abstractions: use IApplicationDbContext in handlers; do not reference DbContext directly in Presentation.
5) Presentation maps: add or update gRPC methods in `Phoenix.Core.API` to map proto requests to Application DTOs, and map Application DTOs back to proto responses. Avoid direct enum casting; use explicit mapping functions.
6) IDs: use Guid in Application/Domain; proto IDs are strings or Id messages. Validate parsing and return clear RpcException errors for invalid IDs.
7) Dependency flow: Presentation can depend on Application/Domain; Application can depend on Domain and abstractions; Infrastructure/Persistence implement abstractions and are wired in API.
8) Tests: add or extend integration tests in `Phoenix.Core.Api.Test` for new gRPC endpoints or behavior changes.
