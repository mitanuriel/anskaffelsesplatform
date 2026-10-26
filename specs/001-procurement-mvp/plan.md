# Technical plan

## Architecture

Use one ASP.NET Core solution to keep the demo deployable and testable in the available time.

```text
Blazor Interactive Server pages
        |
Application services / command handlers
        |
Domain workflow rules <---- xUnit unit tests
        |
EF Core DbContext -> SQLite
        |
Minimal API /api/v1 endpoints
```

The UI and API both call the same application services. This prevents business rules from being duplicated between UI and API and still makes the API contract inspectable and testable.

## Project layout after SDK installation

```text
src/VejleProcurement.Web       Blazor host, pages, minimal API endpoints
src/VejleProcurement.Domain    entities, enums, pure workflow rules
src/VejleProcurement.Application commands, DTOs, services, interfaces
src/VejleProcurement.Infrastructure EF Core DbContext, migrations, seed data
tests/VejleProcurement.DomainTests      xUnit routing and transition tests
tests/VejleProcurement.IntegrationTests API/persistence happy-path test
```

## Implementation decisions

1. Use `DateTimeOffset.UtcNow` through a clock abstraction so deadlines and tests are deterministic.
2. Enforce `CaseId + RuleKey` uniqueness in both the database and routing service.
3. Seed questions and rules through EF configuration, not a UI admin workflow.
4. Keep task ownership at role level; the UI persona controls which queue is visible.
5. Return problem-details validation responses from the API.
6. Use EF migrations; do not hand-edit the database.

## API contract

The initial public API is described in `contracts/openapi.yaml`. The UI may call application services directly during the MVP, but the API must remain working so the architecture requirement is demonstrated.

## Test plan

- Unit test: each seeded `Yes` answer routes to the intended role.
- Unit test: completing screening twice produces no duplicate task.
- Unit test: incomplete required checklist blocks task completion.
- Unit test: last required task completion moves the case to Ready to close.
- Integration test: submit case, complete screening, retrieve case detail.

