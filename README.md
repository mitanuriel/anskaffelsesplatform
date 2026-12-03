# Vejle Kommune Anskaffelsesplatform

Prototype for the AI Spec Driven Development course. It demonstrates one complete, auditable path for a new IT acquisition:

1. An applicant submits a structured acquisition case.
2. An architect completes a small technical screening.
3. Screening rules create governance tasks for the appropriate roles.
4. Specialists process their task checklists.
5. Everyone can see the case status, outstanding work, deadline, and next responsible role.

## Deliberate MVP boundary

This is **not** a production municipal case-management system. It uses synthetic data and a demonstrable role switch instead of real identity integration. It will not implement ESDH, mail, calendar, finance, production login, notifications, general case/task comments, file storage, or final legal validation.

The demo will use a small, visible set of seeded screening questions and routing rules. They are prototype assumptions because the real dialog tree, Guide to IT-indkøb, final status model, and final routing rules were not supplied.

The demo also makes the provisional information-request and closure paths visible: an Architect or Specialist can request missing information, the Applicant can mark it supplied, and the demo Administrator can close a Ready to close case. These are prototype workflow assumptions, not role-authorized municipal operations.

## Chosen architecture

To make a credible working product in 10-14 hours, use a single ASP.NET Core host with:

- Blazor Web App, Interactive Server rendering for the user interface.
- ASP.NET Core minimal Web API endpoints under `/api/v1` for the same application workflows.
- Entity Framework Core with SQLite as the prototype's sole supported persistence provider.
- A domain/application layer that contains the workflow rules independently of UI and database code.
- xUnit tests for the rule engine and status transitions.

This preserves the mandated Blazor + ASP.NET Core API + EF Core + SQLite + xUnit stack while avoiding the time cost and failure points of two separately deployed applications.

## Spec-first workflow

The build order is intentionally visible:

1. Read `docs/requirements-decision-log.md` before changing scope.
2. Use `specs/archive/mvp/spec.md` as the completed MVP's behavioural record; create an active specification increment before changing its behaviour.
3. Trace completed MVP work through `specs/archive/mvp/tasks.md`; new work must be recorded in an active task list.
4. Update the relevant acceptance-test status in the task list when the implementation changes.
5. Record changed assumptions in the decision log rather than silently changing behaviour.

### Feature specifications

- [Active changes](specs/changes/) holds 002 Static analysis and 003 Dynamic analysis.
- [Completed features](specs/archive/README.md) holds the original MVP and completed increments 004, 005, and 006.

| Open work | Current status |
| --- | --- |
| [002 Static analysis](specs/changes/002-static-analysis/tasks.md) | SA-T07 records the existing Sonar way gate for exam review. Historical issue triage remains open. |
| [003 Dynamic analysis](specs/changes/003-dynamic-analysis/tasks.md) | DA-F01–F03 and DA-F05–F06 have passive verification and dispositions in the [triage ledger](specs/changes/003-dynamic-analysis/zap-triage.md). D-18 defers DA-F04 and real identity and session design beyond the exam. DA-T07–T08 are deferred policy and scope decisions. |

The [consistency matrix](specs/consistency-analysis.md) records longer-term gaps and older external triage.

The continuous specification-consistency increment is `specs/archive/005-continuous-spec-consistency/`. Its CI gate validates declared structural relationships and supplies standard-library checker and fixture coverage to the existing analysis; human review remains responsible for semantic or policy disagreements.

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
dotnet run --project src/VejleProcurement.Web/VejleProcurement.Web.csproj --no-build --no-restore --urls http://127.0.0.1:5087
```

Open `http://127.0.0.1:5087` in a browser. The application applies the committed migrations to the local SQLite development database on startup. It is safe to delete that local database if you want a fresh demo; it contains synthetic data only.

## Run with Docker

Docker Compose starts a local development container on `https://127.0.0.1:5087`:

```bash
docker compose up --build
```

The development container runs the complete test suite before it starts the web application. If a test fails, the application does not start. It generates an ephemeral self-signed development certificate at startup, so the browser will require a local-development certificate exception. The SQLite database is stored in the named `procurement-data` Docker volume, so it persists between normal restarts. To stop the container, run `docker compose down`.

The `Dockerfile` also produces a smaller production-style runtime image. Its build passes through a test stage before publishing the application; the runtime image itself does not contain the SDK or test source.

## Continuous integration

GitHub Actions runs on every push and pull request. It restores dependencies, builds the solution in Release mode, runs the full xUnit suite, and builds the verified production image. The workflow is defined in `.github/workflows/ci.yml`.

## Static analysis and coverage

The CI workflow generates OpenCover coverage reports with the existing Coverlet collector and runs SonarQube Cloud analysis after the Release build and full xUnit suite. The analysis token is supplied only through the GitHub Actions `SONAR_TOKEN` secret. The staged specification, implementation plan, and task list are in `specs/changes/002-static-analysis/`.

The initial feature-branch CI result proved the configuration in PR #6: its Quality Gate passed with no new issues or hotspots. Its `0.0%` coverage-on-new-code value applies only to the 20 changed configuration/documentation lines in that PR; it is not the application's overall test coverage.

The post-release `main` analysis after PR #13 had `70.9%` overall coverage, 0 open Security issues, 0 open Reliability issues, 25 Maintainability issues, no Security Hotspots, and a Security rating of A. Its Quality Gate failed only because the existing Sonar way condition required `80.0%` coverage on new code while one of three changed `Program.cs` startup lines was uncovered (`66.7%`). PR #14 verified a focused InMemory integration test for that real non-relational startup path, without lowering the condition or creating a repository-specific threshold. After the owner merged release PR #16, the `main` SonarQube Cloud check passed its Quality Gate with `100.0%` coverage on new code, resolving that coverage condition. D-17 now records the existing Sonar way gate for manual feature-merge review, with at least 80% new-code coverage wherever Sonar applies the condition. The evidence ledger is `specs/changes/002-static-analysis/sonar-triage.md`. Static analysis remains an additional review signal; it does not replace specification review, tests, or manual verification.

`specs/changes/003-dynamic-analysis/` defines the approved, separate DAST feature. `.github/workflows/dast.yml` builds the final image, starts it on a disposable Docker network with fresh SQLite data, a workflow-generated self-signed HTTPS certificate, and no published host port, then runs a passive anonymous OWASP ZAP baseline using the pinned official image recorded in that increment. It has `contents: read` permission only, uses no GitHub secret, retains redacted HTML/JSON reports for 14 days, and always removes the target, certificate, and network. An execution failure fails the DAST job; initial scanner findings are visible for triage but do not establish a severity-based merge policy.

## Branching strategy

Development follows a simple integration flow:

1. `main` is the stable baseline and is only updated through a release pull request from `develop` under the project owner's control; the owner alone merges it.
2. `develop` is the shared integration branch.
3. Each change starts from `develop` on a branch named `feature/<short-description>`.
4. A feature branch is committed, pushed, and reviewed through a pull request into `develop`. The agent merges it only after the CI workflow passes.
5. The agent never merges a `develop`-to-`main` pull request. It creates or updates one only when the owner explicitly delegates that identified action in the current task.
6. `main` and `develop` are permanently undeletable both locally and remotely, without exception or owner override. After a verified feature-to-`develop` merge, the agent may delete only the remote `feature/*` branch and its local tracking copies, after confirming there are no unpublished commits or open/owner-retained pull requests.

For example, the Docker and CI work is developed on `feature/docker-ci` and reviewed into `develop`; it does not merge directly into `main`.

To create the local development database from the committed migration:

```bash
dotnet tool run dotnet-ef database update \
  --project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj \
  --startup-project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj
```

## Five-step demo

1. On the IT Agendas homepage, choose **Start an acquisition** to open `/cases/new`. Enter synthetic initials, a system name, and a purpose, then submit the case.
2. Open Architect screening and answer **Yes** to personal data and external supplier, **No** to sensitive data and the demo budget threshold; then complete screening.
3. Show the resulting GDPR and Procurement tasks, their due dates, and required checklist items.
4. In the specialist task queue, select the visible GDPR demo persona, complete its required checklist item, and complete the task.
5. Return to the Applicant case page. It shows Governance review, the remaining Procurement task, Procurement as the next role, the screening summary, and the status history.

The case-detail page also supports document references as metadata only (display name, type, and URL/identifier); it deliberately does not upload or store file contents.

## Reproducibility evidence

Verified locally on 27 October 2026:

- `dotnet build VejleProcurement.sln --no-restore -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` — **PASS: 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore -v:minimal` — **PASS: 9 domain tests and 7 integration tests**. The integration suite uses disposable SQLite databases.
- The five-step browser script above — **PASS** using a new synthetic case. It created exactly one GDPR and one Procurement task; completing GDPR left Procurement as the single open task and next responsible role.

## Known limits

- The selected persona is a visible course-demo switch, not real authentication or authorization. This prototype must not be used to process municipal cases.
- Screening questions, routing rules, deadlines, and checklists are seeded demo assumptions, not confirmed municipal policy.
- General case and task comments are deferred. The optional text stored with a screening answer is answer-specific context, not a case-comment facility.
- SQLite is the prototype's sole supported persistence provider; no SQL Server portability claim is made.
- Document references keep only metadata; there is no file upload, binary document storage, ESDH connector, or external-document availability check.
- There is no email, calendar, finance, notification, configurable workflow, reporting, retention-policy, legal-assessment, deployment, or production-support implementation.

For requirements-to-code traceability, start with `specs/archive/mvp/spec.md`, `specs/archive/mvp/tasks.md`, and `docs/logbook.md`.
