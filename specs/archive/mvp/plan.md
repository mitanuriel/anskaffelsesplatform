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
EF Core DbContext -> SQLite (sole supported prototype provider)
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
7. Support SQLite only for the course prototype. Do not claim SQL Server portability or compatibility without a separate approved increment and verification.

## API contract

The initial public API is described in `contracts/openapi.yaml`. The UI may call application services directly during the MVP, but the API must remain working so the architecture requirement is demonstrated.

## Test plan

- Unit test: each seeded `Yes` answer routes to the intended role.
- Unit test: completing screening twice produces no duplicate task.
- Unit test: incomplete required checklist blocks task completion.
- Unit test: last required task completion moves the case to Ready to close.
- Integration test: submit case, complete screening, retrieve case detail.
- Integration test: list case summaries through the documented `GET /api/v1/cases` contract.
- Integration test: Architect and Specialist information requests enter Waiting for information and resume the specified workflow when the Applicant supplies information.
- Integration test: a Ready to close case is closed through the demo Administrator workflow and records its history event.

## Delivery infrastructure and Git flow

The prototype must be reproducible locally and verified before changes are integrated. The delivery infrastructure is part of the technical solution, not a separate afterthought.

### Container workflow

1. `docker compose up --build` starts the development target on port `5087`.
2. The container-start script runs `dotnet test` in Release mode before it starts the web application. A failing test prevents the application from starting.
3. The development database is SQLite in the named `procurement-data` volume, so normal container restarts do not discard the local demo data.
4. The multi-stage `Dockerfile` uses an SDK build/test stage and only publishes after the test stage succeeds. The final image is an ASP.NET runtime image without SDK or test source.

### Continuous integration

GitHub Actions runs `.github/workflows/ci.yml` on every push, pull request, and manual dispatch. It restores dependencies, builds the full solution in Release mode, runs the complete xUnit suite, and builds the verified production image. This creates the same minimum quality gate for a local change and a shared branch.

### Branch strategy

```text
feature/<short-description>
          |  pull request + passing CI
          v
       develop
          |  release pull request + passing CI
          v
        main
```

`develop` is the shared integration branch. Every change begins from it on a focused `feature/<short-description>` branch. The coding agent commits and pushes the feature branch, reviews it through a pull request, and merges it into `develop` only after the GitHub Actions run succeeds. `main` remains the stable baseline and receives only approved release pull requests from `develop` under owner control. The owner alone merges a release pull request; the agent may create or update one only when the owner explicitly delegates that identified action in the current task.

`main` and `develop` are permanently undeletable both locally and remotely. This has no exception, including an owner request. After a verified feature-to-`develop` merge, inspect the feature's local and remote refs, unpublished commits, and pull-request state. Delete the remote feature branch and every local tracking copy only when it has no unpublished commits and no open or explicitly retained pull request. Retain feature branches that are still active, unmerged, or explicitly retained by the owner.

### Autonomy boundary

After a feature pull request has passing CI, the coding agent owns the integration step and merges it into `develop`. It then performs the documented branch-retention check and removes the merged feature refs when eligible. The final release step is deliberately different: the project owner alone merges a `develop`-to-`main` pull request. The agent may create or update a specifically identified release PR only on the owner's explicit current-task instruction, and must never merge it.

