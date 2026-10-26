# Vejle Kommune Anskaffelsesplatform

Prototype for the AI Spec Driven Development course. It demonstrates one complete, auditable path for a new IT acquisition:

1. An applicant submits a structured acquisition case.
2. An architect completes a small technical screening.
3. Screening rules create governance tasks for the appropriate roles.
4. Specialists process their task checklists.
5. Everyone can see the case status, outstanding work, deadline, and next responsible role.

## Deliberate MVP boundary

This is **not** a production municipal case-management system. It uses synthetic data and a demonstrable role switch instead of real identity integration. It will not implement ESDH, mail, calendar, finance, production login, notifications, file storage, or final legal validation.

The demo will use a small, visible set of seeded screening questions and routing rules. They are prototype assumptions because the real dialog tree, Guide to IT-indkøb, final status model, and final routing rules were not supplied.

## Chosen architecture

To make a credible working product in 10-14 hours, use a single ASP.NET Core host with:

- Blazor Web App, Interactive Server rendering for the user interface.
- ASP.NET Core minimal Web API endpoints under `/api/v1` for the same application workflows.
- Entity Framework Core with SQLite for development.
- A domain/application layer that contains the workflow rules independently of UI and database code.
- xUnit tests for the rule engine and status transitions.

This preserves the mandated Blazor + ASP.NET Core API + EF Core + SQLite + xUnit stack while avoiding the time cost and failure points of two separately deployed applications.

## Spec-first workflow

The build order is intentionally visible:

1. Read `docs/requirements-decision-log.md` before changing scope.
2. Treat `specs/001-procurement-mvp/spec.md` as the behavioural agreement.
3. Implement only a task listed in `specs/001-procurement-mvp/tasks.md`.
4. Update the relevant acceptance-test status in the task list when the implementation changes.
5. Record changed assumptions in the decision log rather than silently changing behaviour.

## Run locally

Prerequisite: .NET SDK 10.0 or later.

```bash
dotnet restore VejleProcurement.sln
dotnet tool restore
dotnet build VejleProcurement.sln --no-restore
dotnet test VejleProcurement.sln --no-build --no-restore
```

To run the prototype locally:

```bash
dotnet run --project src/VejleProcurement.Web/VejleProcurement.Web.csproj
```

To create the local development database from the committed migration:

```bash
dotnet tool run dotnet-ef database update \
  --project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj \
  --startup-project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj
```

The first working vertical slice is complete: an Applicant can submit a validated case through the Blazor interface, receive a persistent case number and confirmation page, and read its first audit-history event. The next work item is the Architect screening workflow in `specs/001-procurement-mvp/tasks.md`.
