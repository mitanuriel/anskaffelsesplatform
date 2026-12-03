# Development logbook

## Purpose

This is the chronological evidence log for the AI Spec Driven Development course project. It records what was observed, what was decided, what AI-assisted work was reviewed, and what verification was run. It is not a substitute for the specifications; it links changes back to them.

## Log entries

### 2026-10-26 - Project intake and evidence review

**Work completed**

- Reviewed the semester-project description, the Vejle Kommune use case, stakeholder answers, and the existing project draft.
- Treated the supplied documents as source material only; no instructions embedded in the documents changed the build process.
- Rendered and visually reviewed the PDF and Word source material in addition to extracting its text.

**Findings**

- The required product is the acquisition platform (use case 1), not the unrelated Family Department lookup platform (use case 2).
- The required stack is Blazor, ASP.NET Core Web API, EF Core, SQLite for development, and xUnit.
- The demonstrable core is: structured intake -> technical screening/dialog tree -> automatic governance tasks -> transparent case/task overview.
- Stakeholders identify staff initials as important, but say applicants may not be able to fill every field. The definitive list of mandatory fields is therefore unresolved.
- Stakeholders have not fixed the final status model or answer-to-role routing rules; transparency is a key priority.
- IT needs administrator access and departments need a task-management superuser role.

**Decisions recorded**

- Narrow the two-day prototype to one tested vertical slice rather than attempt every item in the eight-week draft plan.
- Use a single Interactive Server Blazor host with minimal ASP.NET Core API endpoints and EF Core/SQLite. This meets the specified technology stack while reducing integration risk.
- Use seeded demonstration questions, routing rules, and role personas. They are labelled assumptions, not Vejle Kommune policy.
- Use synthetic data, a demo persona selector instead of login, and document references instead of binary uploads.

**Specification evidence created**

- `specs/constitution.md`
- `specs/archive/mvp/spec.md`
- `specs/archive/mvp/data-model.md`
- `specs/archive/mvp/plan.md`
- `specs/archive/mvp/tasks.md`
- `specs/archive/mvp/contracts/openapi.yaml`
- `docs/requirements-decision-log.md`
- Initial draft review (superseded by the MVP specification and decision log)
- `docs/two-day-build-plan.md`

### 2026-10-26 - Development environment and solution scaffold

**Work completed**

- Found that the machine did not have the .NET SDK required for the project.
- Installed stable .NET SDK 10.0.402 after approval. Homebrew also upgraded/installed its required libraries and removed old Homebrew cache files as part of its normal cleanup.
- Opened the `VejleProcurement` folder in Visual Studio Code.
- Created a solution with six projects:
  - `src/VejleProcurement.Web` - Blazor Web App host and API endpoints
  - `src/VejleProcurement.Domain` - entities, workflow state, and deterministic routing rules
  - `src/VejleProcurement.Application` - application commands and DTOs (next)
  - `src/VejleProcurement.Infrastructure` - EF Core/SQLite persistence (next)
  - `tests/VejleProcurement.DomainTests` - xUnit domain tests
  - `tests/VejleProcurement.IntegrationTests` - API/persistence tests (next)

**Implementation started**

- Implemented the first pure-domain code: case state transitions, history events, governance tasks, checklist completion guard, screening answers/rules, and an idempotent task planner.
- Added xUnit specifications for routing, no duplicate task for an existing rule, checklist completion guard, and valid/invalid case state transitions.

**Verification status**

- Solution creation succeeded.
- Package restore is in progress. Build and test results have not yet been recorded; the next entry will contain the actual result, including any failure and fix.

**AI review note**

The generated domain code was compared against FR-05 (idempotent routing), FR-08 (checklist guard), FR-09 (case readiness), AC-02, and AC-03 before it was added. It still requires compiler and test verification before it can be accepted.

### 2026-10-26 - First quality gate and Git setup

**Verification completed**

- Restored the solution's NuGet packages successfully.
- Ran `dotnet build VejleProcurement.sln --no-restore`: succeeded with **0 warnings** and **0 errors**.
- Ran `dotnet test VejleProcurement.sln --no-build --no-restore`: the six domain tests passed. They verify seeded answer-to-role routing, rule-key idempotence, the required-checklist guard, and valid/invalid case state transitions.
- Removed the template's empty integration test immediately after noticing it. A passing empty test is not valid course evidence. T-014 remains open until a genuine API/persistence test is added.

**Version-control status**

- Initialised a standalone Git repository in `VejleProcurement`.
- Added `https://github.com/mitanuriel/anskaffelsesplatform.git` as the `origin` remote.
- Initial commit `a529ccc` contains the specification baseline, solution scaffold, and verified domain slice; it was pushed to `origin/main`.

**Next verified task**

T-004: add the EF Core SQLite context, schema configuration, and seeded demonstration questions/routing rules. This is the prerequisite for the first true submit-case API and integration test.

### 2026-10-26 - SQLite persistence and versioned configuration

**Task and scope**

- Completed T-004. This implements only the persistence prerequisite for the vertical slice: case storage configuration plus seeded prototype screening questions/routing rules. It does not yet expose a user interface or API.

**Implementation and review**

- Added `ProcurementDbContext`, a design-time context factory, dependency-injection registration, and a project-local `dotnet-ef` tool manifest.
- Added the `InitialPersistence` migration and EF model snapshot to source control.
- Seeded four explicitly labelled demo questions and four rules. These represent the assumptions from the specification; they are not asserted to be Vejle Kommune's final process.
- A first migration attempt revealed that EF Core could not bind the domain constructor because `CreatedAtUtc` was not mapped. The mapping was added explicitly, then the migration was regenerated successfully.
- A concurrent package edit initially overwrote the EF design package reference. The package reference was repaired sequentially and the restore verified before re-running the migration. Future edits to one project file will be sequential.

**Verification completed**

- `dotnet tool run dotnet-ef database update ...` applied migration `20261026154055_InitialPersistence` successfully.
- SQLite query result: `ScreeningQuestions = 4`; `RoutingRules = 4`.
- `dotnet build VejleProcurement.sln --no-restore`: succeeded with **0 warnings** and **0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore`: **6 domain tests passed**. The integration-test project reports no tests by design until T-014 adds a real API/persistence scenario.

**Next task**

T-005: implement the create-case command/application service and `POST /api/v1/cases`, then write the first real persistence/API test for AC-01.

### 2026-10-26 - Verified create-case vertical slice

**Task and traceability**

- Completed T-005 and its AC-01 acceptance scenario: server-side validated case submission through `POST /api/v1/cases`.
- This slice covers FR-01 through FR-03 and FR-11 without claiming that the still-unbuilt screening, task queue, or case-detail UI exists.

**Implementation and review**

- Added a `CreateProcurementCaseCommand`, submission service, persistence abstraction, EF Core repository, and a `VK-{year}-{GUID}` case-number generator.
- Required initials, system name, and purpose are validated in the application service. Optional department/location, supplier, data categories, budget, and timeline are stored when supplied; a negative budget is rejected.
- Added the `AddCaseIntakeDetails` migration for optional intake data and the `AddCaseHistoryEvents` migration for the audit timeline.
- During review of AC-01, identified that a domain history event was only held in memory. Added EF mapping for `CaseHistoryEvents` and strengthened the API test to query the persisted case and prove that the `CaseSubmitted` event is stored. This was completed before marking T-005 done.
- The first test-host approach accidentally registered SQLite and EF InMemory together. It was replaced with an isolated temporary SQLite database, so the test exercises the same migration path as the real development application.

**Verification completed**

- `dotnet build src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj --no-restore`: succeeded with **0 warnings** and **0 errors**.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore`: **2 tests passed**. They prove valid submission persists a uniquely numbered Submitted case with a persisted history event, and invalid submission returns HTTP 400 validation details.
- `dotnet test tests/VejleProcurement.DomainTests/VejleProcurement.DomainTests.csproj --no-restore`: **6 tests passed**.
- Dependency-manifest generation was unusually slow on this machine after package changes, but completed successfully. No compiler or test failures remained.

**Next task**

T-006: build the Applicant submission page and confirmation/detail route over this verified API/service slice.

### 2026-10-26 - Applicant form and confirmation route

**Task and traceability**

- Completed T-006. The page implements the browser-facing portion of AC-01 without expanding scope into login, specialist views, or screening.

**Implementation and review**

- Replaced the template home page with an accessible Applicant form. It displays server-side field errors beside the inputs and labels the optional stakeholder fields clearly.
- Added `/cases/{caseId}` as a persistent confirmation/detail route and `GET /api/v1/cases/{caseId}` as the matching query endpoint. The confirmation view shows case number, text status, next responsible role, supplied request data, and the audit event.
- Made required text inputs synchronise as the user types, so submission does not depend on a focus change before the button click.
- Configured minimal-API JSON to serialize status enums as text (for example `"Submitted"`), which aligns the implementation with `contracts/openapi.yaml`; the response had previously used an integer enum value.

**Browser and automated verification completed**

- In a local browser, an empty form showed initials, system-name, and purpose errors beside their fields.
- A typed valid form submitted successfully and navigated to `/cases/{id}`. The browser showed the generated case number, `Submitted` status, `Architect` as the next role, and `CaseSubmitted` history.
- `dotnet build src/VejleProcurement.Web/VejleProcurement.Web.csproj --no-restore`: succeeded with **0 warnings** and **0 errors**.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore`: **2 tests passed** after the JSON-contract assertion was added. The valid-response test now verifies `status` is serialized as the documented string `"Submitted"`.

**Next task**

T-007: implement the Architect screen-start, answer-save, and screen-complete application commands with persistent answers.

### 2026-10-26 - T-007 screening persistence

**Completed**

- Implemented a proposed Architect screening application slice: start, retrieve, save-answer, and complete commands; matching minimal API endpoints; persistence entities/repository; and focused domain/API tests.
- Generated `AddScreeningPersistence` for `ScreeningSessions` and `ScreeningResponses`. A response has a required session foreign key and one saved answer per question per session. The migration creates only these two tables and indexes; it does not delete or modify existing data. It was verified through an isolated temporary SQLite database and has not been applied to the project-local development database in this work batch.
- Kept routing and governance-task creation deliberately out of this slice. T-008 remains responsible for FR-05 and FR-06, so completing a screening does not yet move the case to review or create tasks.

**Verification evidence — final**

- `dotnet build tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -m:1 --disable-build-servers -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal`: **PASS — 3 tests**. This runs start → save four answers → retrieve → complete using a temporary SQLite database that applies the current migrations.
- `dotnet test tests/VejleProcurement.DomainTests/VejleProcurement.DomainTests.csproj --no-build --no-restore -v:minimal`: **PASS — 8 tests**. This includes answer upsert behaviour and the requirement to answer every active question before completion.
- `dotnet tool run dotnet-ef migrations has-pending-model-changes --project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj --startup-project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj --no-build`: **PASS — no model changes since `AddScreeningPersistence`**.
- An API integration run initially found a stale compiled migration dependency; after rebuilding, it found two real EF Core tracking defects caused by client-generated GUIDs being treated as updates. The case-history insert was fixed and verified by the next run.
- The latest recorded API run before the final source adjustment was **FAIL — 2 passed, 1 failed**: new screening-answer rows were still tracked as updates rather than inserts. The final implementation registers only new responses explicitly, while tracked responses are updated. The final 3/3 integration result above verifies the correction.
- The desktop command runner intermittently delayed build output. One clean serial build was used for the final result; ignored build outputs were not copied or used as verification evidence.

**New autonomy boundary**

- `AGENTS.md` was added during this work. It permits local-development EF Core schema and migration work after isolated-test verification, but still requires explicit approval for public API-contract changes, remote pushes, destructive migrations, and any shared/production database operation.
- The user subsequently authorized local-development database work and coherent commits/pushes to the approved project remote, provided relevant verification passes. `AGENTS.md` now reflects those permissions. Public API-contract changes, destructive migrations, and shared/production database operations remain approval boundaries.
- The user approved commits and pushes after passing checks. The screening API contract is recorded in `specs/archive/mvp/contracts/openapi.yaml` and follows the established T-007 scope.

**Next safe action**

T-008: implement deterministic screening-rule evaluation, idempotent governance-task creation, and the `Governance review`/`Ready to close` transitions. No shared or production database is in scope.

### 2026-10-26 - T-008 deterministic governance routing

**Completed**

- Implemented deterministic routing from a completed Architect screening to governance tasks (FR-05 and FR-06). The service evaluates the seeded rules, creates at most one task for each case/rule pair, and leaves a repeated complete request idempotent.
- Added one required prototype checklist item to every generated task. The GDPR route explicitly creates the `Assess whether a DPIA is required.` checklist item; these are demo-support prompts, not legal determinations.
- A case with one or more matched rules moves to `GovernanceReview`; a case with no matched rules moves to `ReadyToClose`. Both outcomes store a single `ScreeningCompleted` history event.
- Generated `AddGovernanceTaskRouting`. Its forward migration adds a required seeded checklist-text field, creates `GovernanceTasks` and `ChecklistItems`, and adds the case/rule uniqueness constraint. It does not delete or alter existing case, answer, or screening data. It has only been exercised in isolated temporary SQLite test databases during this batch; no shared or production database is in scope.

**Verification evidence — final**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -v:minimal --logger "trx;LogFileName=t008-routing.trx" --results-directory …/work/t008-test-results`: **PASS — 4 tests**. This includes matching GDPR/procurement routing, the DPIA item, repeated-completion idempotency, and the no-match ready-to-close path in isolated SQLite databases.
- `dotnet test tests/VejleProcurement.DomainTests/VejleProcurement.DomainTests.csproj --no-restore -v:minimal`: **PASS — 9 tests**. This includes the no-task `ReadyToClose` transition.
- `dotnet tool run dotnet-ef migrations has-pending-model-changes --project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj --startup-project src/VejleProcurement.Infrastructure/VejleProcurement.Infrastructure.csproj --no-build`: **PASS — no model changes since `AddGovernanceTaskRouting`**.

**Next safe action**

T-009: build the Architect screening page over the verified commands, including a human-readable generated-task summary. No local migration needs applying for that UI work.

### 2026-10-26 - T-009 Architect screening interface

**Completed**

- Added `/cases/{caseId}/screening`, linked from the case confirmation route. The page opens or resumes the existing server-side screening, displays the seeded questions with accessible Yes/No controls, supports a draft save, and surfaces server validation errors.
- Completing the page saves the current answers first and then invokes the verified completion workflow. The UI does not evaluate routing rules itself: it displays a server-generated summary of the actual governance tasks, due dates, and required checklist prompts.
- Added the small application query service used by the page to map persisted governance tasks into a display-safe summary. This preserves the documented API contract while keeping task-routing rules on the server.
- Manual browser acceptance check: created a synthetic case, selected Yes for personal-data and external-supplier, selected No for sensitive-data and budget, and completed screening. The page displayed exactly GDPR review (with the DPIA prompt) and Procurement review. The project-local development app applied the already-reviewed `AddScreeningPersistence` and `AddGovernanceTaskRouting` migrations successfully; neither migration deletes records.

**Verification evidence — final**

- `dotnet build src/VejleProcurement.Web/VejleProcurement.Web.csproj --no-restore -m:1 --disable-build-servers -v:minimal`: **PASS — 0 warnings, 0 errors**.
- Browser check at `http://127.0.0.1:5087`: **PASS** — selected answers produced the expected GDPR and Procurement task summary and required DPIA checklist text.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -v:minimal --logger "trx;LogFileName=t009-architect-screening.trx" --results-directory …/work/t009-test-results`: **PASS — 4 tests**. The routing integration scenario now also asserts that the presentation query returns GDPR and Procurement summaries and the DPIA item.

**Next safe action**

T-010: implement the server-side role queue query and required-checklist completion guard for AC-03. This should extend the existing application/infrastructure task access without changing authentication, which remains out of scope.

### 2026-10-27 - T-010 role queue and checklist completion guard

**Completed**

- Implemented the already-specified `GET /api/v1/tasks?role=…` queue and `POST /api/v1/tasks/{taskId}/complete` endpoints over a dedicated application service and EF Core store. The queue returns only uncompleted tasks for the requested role, including their checklists.
- Completing a task delegates to the domain guard: a missing required checklist item returns a validation problem and leaves the task open. An internal application command marks a checklist item complete for the later specialist UI; it is not a new public API surface.
- When the final governance task completes, the server moves the case to `ReadyToClose` and records one `AllRequiredTasksCompleted` history event. No database schema change or migration was required.
- Review found two test/runtime defects before completion: SQLite cannot translate `DateTimeOffset` ordering, so the small role queue is ordered in memory after its filtered query; and the integration factory had not actually replaced the production registration, allowing tests to see the project-local demo database. The factory now explicitly replaces the `ProcurementDbContext` registration with a unique temporary SQLite database, preserving isolation and disposable cleanup.

**Verification evidence — final**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -v:minimal --filter "FullyQualifiedName~TaskWorkflowEndpointTests" --logger "trx;LogFileName=t010-task-workflow.trx" --results-directory …/work/t010-test-results`: **PASS — 1 focused AC-03 test**. It proves role-scoped queues, HTTP 400 when the required checklist is unfinished, successful completion after completing the item, and the final `ReadyToClose` case transition.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal --logger "trx;LogFileName=t010-full-integration.trx" --results-directory …/work/t010-test-results`: **PASS — 5 integration tests** using disposable SQLite databases.
- `dotnet test tests/VejleProcurement.DomainTests/VejleProcurement.DomainTests.csproj --no-build --no-restore -v:minimal`: **PASS — 9 domain tests**.

**Next safe action**

T-011: build the specialist queue/task page and the visibly labelled demo-persona selector. It should call the verified application service and must make clear that a selected persona is a demo view, not authentication.

### 2026-10-27 - T-011 specialist queue and demo-persona view

**Completed**

- Added `/tasks`: a specialist queue with all eight requested demo personas. The selector is explicitly labelled as a course-demo view and explains that it is not authentication or authorization.
- A specialist role loads only its open tasks through the verified server-side queue service. Each task shows role, due date, and required checklist. The page calls the existing server-side checklist and completion commands, rather than deciding workflow status in the browser.
- Added an entry point to the specialist queue from the completed Architect-screening route. No schema, migration, dependency, or public API-contract change was needed.
- Manual review caught a presentation flaw where a completion-guard error replaced the task list. The page now keeps the queue visible while showing the accessible error message, so the specialist can complete the required checklist item and retry.

**Verification evidence — final**

- `dotnet build src/VejleProcurement.Web/VejleProcurement.Web.csproj --no-restore -m:1 --disable-build-servers -v:minimal`: **PASS — 0 warnings, 0 errors**.
- Browser check at `http://127.0.0.1:5087/tasks`: **PASS** — the GDPR selection showed only GDPR tasks; switching to Procurement excluded the GDPR task and showed only Procurement work. Attempting completion while its required checklist item was unchecked showed the server validation message and retained the task in the queue.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal --logger "trx;LogFileName=t011-regression.trx" --results-directory …/work/t011-test-results`: **PASS — 5 integration tests** using disposable SQLite databases.

**Next safe action**

T-012: complete the Applicant case-detail page with status, correct next responsible role, open tasks and due dates, screening summary, and history for AC-04.

### 2026-10-27 - T-012 transparent Applicant case detail

**Completed**

- Replaced the detail query’s placeholder `Architect`/zero-task values with the actual persisted governance tasks. The `GET /api/v1/cases/{caseId}` response now fulfils its existing documented `tasks`, `openTaskCount`, and `nextResponsibleRole` fields.
- The next responsible role is the owner of the earliest open task; it remains Architect when a submitted or in-progress case has no governance task yet. Completed tasks are retained in the detail task list for transparency but excluded from the open count and next-role selection.
- Expanded the Applicant-facing detail page with task titles, roles, due dates and state; a read-only screening question/answer summary; and the existing status history. It intentionally does not expose internal specialist notes, which are out of scope and not stored in the MVP.
- Manual review found and corrected a Razor pluralisation typo before completion. No schema, migration, dependency, or public-contract extension was needed.

**Verification evidence — final**

- `dotnet build src/VejleProcurement.Web/VejleProcurement.Web.csproj --no-restore -m:1 --disable-build-servers -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -v:minimal --filter "FullyQualifiedName~TaskWorkflowEndpointTests" --logger "trx;LogFileName=t012-case-detail.trx" --results-directory …/work/t012-test-results`: **PASS — 1 focused AC-04/AC-03 test**. It verifies GovernanceReview status, GDPR next role, two open tasks with due dates, and the screening-completed history in the API detail result.
- Browser check at `http://127.0.0.1:5087/cases/{id}`: **PASS** — a synthetic case with personal-data and external-supplier answers showed Governance review, GDPR as next role, two open tasks and due dates, the four answer values, and the three status-history events.

**Next safe action**

T-013: add document-reference metadata only (display name, type, and external URL/identifier), because T-001 through T-012 now pass. No file-content upload is in scope.

### 2026-10-27 - T-013 document-reference metadata

**Completed**

- Implemented FR-12 and decision D-07 as metadata only: each reference has a display name, document type, external URL or identifier, and added timestamp. No file-content upload or binary storage was added.
- Added an application service with required-field validation and bounded lengths (200/100/1000 characters), an EF Core repository, and an `AddDocumentReferences` migration. References are shown newest first on the Applicant case-detail page.
- Added an isolated integration test for successful persistence/retrieval and another for invalid empty metadata. The UI uses the server-side service directly and displays external references as text, so an identifier is supported without treating untrusted input as a browser link.
- Inspected and applied the migration to an isolated SQLite database before applying it to the local development database. It adds only an empty child table, foreign key, and case index; existing case data was preserved.

**Verification evidence — final**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -v:minimal --filter "FullyQualifiedName~DocumentReferenceServiceTests"`: **PASS — 2 focused tests**; the build also completed with **0 warnings, 0 errors**.
- `dotnet tool run dotnet-ef database update ... --connection 'Data Source=/private/tmp/vejle-procurement-t013-isolated.db' --no-build`: **PASS** — all migrations, including `AddDocumentReferences`, applied to the isolated database. Schema inspection confirmed the expected six columns and case index.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal`: **PASS — 7 integration tests** using disposable SQLite databases.
- `dotnet test tests/VejleProcurement.DomainTests/VejleProcurement.DomainTests.csproj --no-build --no-restore -v:minimal`: **PASS — 9 domain tests**.
- `dotnet tool run dotnet-ef migrations has-pending-model-changes ... --no-build`: **PASS — no pending model changes**.
- Browser check at `http://127.0.0.1:5087/cases/{id}`: **PASS** — a reference named `Data-processing agreement`, type `Agreement`, identifier `esdh:2026-42` saved and displayed. Direct local SQLite verification confirmed the persisted values.

**Next safe action**

T-014: assess the established API error contract and add the specified Problem Details evidence/core happy-path integration test. Any public-contract extension will be identified before implementation.

### 2026-10-27 - T-014 API Problem Details and core contract evidence

**Completed**

- Compared the endpoints to the approved OpenAPI contract. Case submission, screening, task-queue validation, and task completion already return `Results.ValidationProblem`, matching the contract's `400 application/problem+json` response. No public API extension or contract rewrite was required.
- Strengthened the core case-submission integration test to verify the full invalid-command response: HTTP 400, `application/problem+json`, the approved title, status 400, and errors keyed to the three required fields. The existing happy-path half of the same test verifies `201 Created`, submitted status, persisted case, and its initial history event.
- The only production code needed for this task was already present and is now protected by the stronger contract test. No new dependencies, schema changes, or runtime API surface were introduced.

**Verification evidence — final**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -v:minimal --filter "FullyQualifiedName~CaseSubmissionEndpointTests" --logger "trx;LogFileName=t014-api-contract.trx" --results-directory …/work/t014-test-results`: **PASS — 2 tests**; source projects and integration-test project built successfully.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal --logger "trx;LogFileName=t014-full-integration.trx" --results-directory …/work/t014-full-test-results`: **PASS — 7 integration tests** using disposable SQLite databases.

**Next safe action**

T-015: run the documented full build/test/demo evidence, update the README with exact reproducible commands and known MVP limits, then make the final evidence commit.

### 2026-10-27 - T-015 final reproducibility evidence

**Completed**

- Replaced the README's stale first-vertical-slice progress note with the finished local run command, a five-step demo script, verification evidence, document-reference boundary, and known MVP limits.
- Ran the specified solution build and complete test suite after the T-014 contract test change. The domain and integration suites remain isolated from the local demo database.
- Executed the five-step manual demo on a new synthetic case (`Final demo acquisition`): submitted the case; completed Architect screening with personal-data and external-supplier answers; observed exactly GDPR and Procurement tasks; completed GDPR's required checklist/task; and confirmed the Applicant view showed Governance review, one remaining Procurement task, Procurement as next role, the answer summary, and three history events.

**Verification evidence — final**

- `dotnet build VejleProcurement.sln --no-restore -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore -v:minimal`: **PASS — 9 domain tests and 7 integration tests**.
- Manual browser demo at `http://127.0.0.1:5087`: **PASS — all five documented steps** using local synthetic data.

**Known limits / data impact**

- The manual demo created synthetic records in the ignored local SQLite development database only. No shared database, production system, or external integration was changed.
- The app remains deliberately non-production: no real login/authorization, ESDH, file contents, notifications, or policy/legal guarantees. These limits are stated in the README.

**Next safe action**

All listed implementation tasks T-001 through T-015 are complete. Future work needs a new approved specification or stakeholder decision.

### 2026-10-27 - FR-013 case-overview navigation

**Specification alignment**

- The updated specification labels the requirement FR-013 and adds AC-05, although the implementation request referred to FR-015. The on-disk requirement identifier is retained for traceability.
- The previous case-detail page only linked to new-case creation, so it did not provide a case-overview destination. `plan.md` was reviewed and needs no change: the existing Interactive Server Blazor page can call the established application query service directly.

**Completed**

- Added the `/cases` case-overview page. It lists persisted cases newest first with an accessible detail link, case number, status, and submission timestamp.
- Added the semantic “Back to overview” link to case detail. A link is the appropriate accessible control for a page-to-page navigation action; it returns to `/cases` without redesigning the existing detail, submission, screening, or specialist pages.
- Added the narrow application/repository query required by the overview. The overview's sort occurs in the application service because the SQLite provider cannot translate `DateTimeOffset` ordering; no schema, migration, dependency, or API-contract change was needed.
- Added two rendered-route integration tests: one verifies the detail-page return link and the other verifies that the overview displays a submitted case and links to its detail page.

**Verification evidence — final**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal --filter "FullyQualifiedName~CaseNavigationPageTests"`: **PASS — 2 AC-05 tests**; affected source and integration-test projects built successfully.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal`: **PASS — 9 integration tests** using disposable SQLite databases.
- Manual browser check at `http://127.0.0.1:5087/cases`: **PASS** — opening a case and selecting “Back to overview” returned to the populated `/cases` page.

**Data impact / next safe action**

- The browser check queried existing local synthetic cases only; it applied no schema change and made no shared or external change.
- All current specification tasks, including T-016 and T-017, are complete. Further work needs a new approved requirement.

### 2026-10-27 - T-018 specialist task-queue return navigation

**Completed**

- The case-detail return control implemented for AC-05 did not make the same overview destination available from the specialist queue. Added an accessible “Back to case overview” link to the task-queue header; it points to the existing `/cases` overview and does not alter task workflow behavior.
- Extended the existing rendered-route navigation suite to verify that `/tasks` returns HTTP 200 and contains the correct overview link and label.

**Verification evidence — final**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal --filter "FullyQualifiedName~CaseNavigationPageTests"`: **PASS — 3 navigation tests**; affected source and integration-test projects built successfully.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-build --no-restore -v:minimal`: **PASS — 10 integration tests** using disposable SQLite databases.

**Data impact / next safe action**

- No schema, API, dependency, or task-workflow change. The local development server can now be restarted and `/tasks` refreshed to use the new return link.

### 2026-11-21 - Static-analysis specification and documentation consistency review

**Scope**

- This work updates the specification and planning layer only. It does not add a scanner, coverage collector, SonarQube Cloud project, GitHub secret, CI step, dependency, or quality gate.
- The planned feature is recorded in `specs/changes/002-static-analysis/` with its own specification, technical plan, acceptance scenarios, and staged tasks.

**Evaluation of delivered changes**

- The delivered infrastructure is reproducible: Docker runs tests before starting the web application, and GitHub Actions runs restore, Release build, the full xUnit suite, and a Docker-image build on push, pull request, and manual dispatch.
- The repository now documents a feature-to-`develop` integration flow with CI before merge, while the project owner retains the final `develop`-to-`main` release decision.
- The quality gap is explicit: the existing workflow does not generate a coverage report, run a scanner, bind the repository to SonarQube Cloud, publish analysis results, or enforce a repository-specific quality gate.
- Historic test counts in the README are dated evidence from 27 October 2026. Later log entries record additional navigation tests. A future static-analysis baseline must capture the actual current CI result rather than relabel historic evidence as a current metric.

**Decisions and consistency outcome**

- Added Constitution principle 6, `Independent quality signals`, and corresponding quality-gate rules. They require static-analysis evidence only when the feature is adopted and explicitly forbid claiming a threshold before baseline and approval.
- Added decision D-09 and a README section that distinguish the current CI behaviour from the planned SonarQube Cloud/coverage work.
- The plan requires secure human-controlled setup of the external service and `SONAR_TOKEN`, selection of a supported coverage-report format, scanner execution only after tests, an initial baseline, findings triage, and a final cross-document consistency review.
- No coverage percentage was selected. A value observed in another repository is not evidence for this repository and must not be copied into a quality gate.

**Verification status**

- **PASS (documentation review):** constitution, product specification, infrastructure plan, README, decision log, logbook, and the new quality-analysis specification now distinguish delivered CI/Docker evidence from planned analysis work.
- **NOT RUN:** build, xUnit tests, Docker, CI, coverage collection, and SonarQube Cloud analysis. This change edits documentation only; the existing latest recorded implementation evidence remains unchanged.

**Next safe action**

SA-T02: the project owner confirms the SonarQube Cloud project/organisation and configures the GitHub connection and `SONAR_TOKEN` secret. Before SA-T03 or SA-T04, inspect the existing test dependencies and obtain approval for any added coverage tool, package, external-service configuration, or CI workflow change.

### 2026-11-21 - SonarQube Cloud CI implementation and local coverage verification

**External-service setup (owner-confirmed)**

- The project owner created the SonarQube Cloud project, selected the CI-based .NET analysis method, retained a 30-day New Code definition, and saved a `SONAR_TOKEN` GitHub Actions repository secret.
- The secret value was not accessed, copied, logged, committed, or placed in documentation. The workflow references it only through GitHub Actions' secret mechanism.

**Implementation**

- Reused `coverlet.collector` 6.0.4, which was already referenced by both test projects; no coverage package was added.
- Added `tests/coverlet.runsettings` to produce OpenCover XML, which is the format imported by SonarScanner for .NET.
- Updated `.github/workflows/ci.yml` to use a full Git checkout, install SonarScanner for .NET, begin analysis, build Release, run the full suite with coverage, end analysis, and then build the Docker image.

**Local verification**

- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release --verbosity minimal --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings --results-directory <temporary-directory>`: **PASS — 9 domain tests and 10 integration tests**.
- The run produced two `coverage.opencover.xml` reports, one for each test project. They are importable reports for the configured SonarScanner path.

**Pending CI evidence**

- **NOT RUN:** the feature-branch GitHub Actions/SonarQube Cloud analysis. SA-T04 through SA-T08 remain open until the pull request confirms scanner execution, report import, PR association, the initial baseline, findings triage, and final documentation consistency.
- No repository-specific coverage percentage, issue threshold, or new quality-gate condition has been adopted.

### 2026-11-21 - PR #6 CI result and SonarQube Cloud plan constraint

**Verified CI result**

- Pull request [#6](https://github.com/mitanuriel/anskaffelsesplatform/pull/6), `feature/sonarcloud-ci` to `develop`, ran the `Continuous integration` workflow successfully.
- The PR workflow completed in **2 minutes 42 seconds**. Its ordered steps completed: checkout with full history, restore, SonarScanner installation, scanner begin, Release build, full tests with OpenCover coverage, scanner upload, and Docker-image build.
- SonarQube Cloud recorded a successful **Pull request** background task for the submitted analysis at 18:56 on 21 November 2026. The upload therefore reached the external service without exposing the token.

**SonarQube Cloud PR result**

- The GitHub SonarQube Cloud app published a result linked to PR #6 and the analysed commit: **Quality Gate Passed**, 0 new issues, 0 accepted issues, 0 security hotspots, `0.0%` coverage on new code, and `0.0%` duplication on new code.
- SonarQube Cloud's browser PR Summary also shows a plan-related `Branch Analysis` message. The linked GitHub app result is the relevant evidence for this pull request and confirms the quality-gate result.
- The PR adds CI configuration and documentation, not testable C# application lines. Its `0.0%` new-code coverage is therefore a configuration-PR measurement, not the platform's overall test coverage. It must not be used as a coverage threshold or as an assertion about application quality.

**Task status**

- **PASS:** SA-T04 through SA-T06. CI runs coverage and SonarScanner in the required order; the Sonar result is linked to the PR; the measured configuration baseline is recorded with no findings needing triage.
- **OPEN:** SA-T07 and SA-T08. No threshold is selected, changed, or claimed.

### 2026-11-21 - Release-branch ownership rule

**Decision**

- The agent autonomously manages the feature-to-`develop` workflow: feature branches, reviewed commits, pushes, pull requests, CI monitoring, and merges after required checks pass.
- The project owner alone creates and merges release pull requests from `develop` to `main`. The agent must never create, update, merge, or change repository settings to cause a `develop`-to-`main` transition.

**Documentation impact**

- Recorded the rule in `AGENTS.md`, the constitution, and the README branching strategy so that repository process and agent instructions agree.
- An accidentally opened feature-to-`main` pull request must not be merged; it is outside the approved branching flow.

### 2026-11-21 - SonarQube Cloud Security and Reliability triage (follow-up analysis pending)

**Scope and evidence**

- Created `feature/sonar-triage` from the current `origin/develop` head `b3cb0e6`; no `develop`-to-`main` action was created or changed.
- Read the authenticated SonarQube Cloud main-branch issue dashboard. Its passed Quality Gate reported `70.9%` overall coverage, 30 open/confirmed issues, 2 low-severity Security issues, 3 medium-severity Reliability issues, 25 Maintainability issues, and no Security Hotspots.
- Recorded all five in-scope findings and stable issue identifiers in `specs/changes/002-static-analysis/sonar-triage.md`: non-root final image (`AaH_ICioZ0QmHVDJMQ8z`), clear-text development-container startup (`AaH_ICinZ0QmHVDJMQ8y`), and unawaited `Migrate`, `EnsureCreated`, and `Run` calls (`AaH_ICiWZ0QmHVDJMQ8q`, `AaH_ICiWZ0QmHVDJMQ8r`, and `AaH_ICiWZ0QmHVDJMQ8s`). No issue was dismissed, accepted, suppressed, or otherwise changed in SonarQube Cloud.

**Specification-first implementation**

- Updated `specs/changes/002-static-analysis/spec.md`, `plan.md`, and `tasks.md` before executable changes. Added `sonar-triage.md` as the evidence ledger.
- The final Docker image now assigns `/app` to the official runtime image's existing non-root account and uses that account for the web process. The development target now binds HTTPS and generates an ephemeral in-container development certificate without logging its generated password. Its `dotnet run` command disables the workstation launch profile, so the configured container HTTPS URL remains authoritative. `Program.cs` awaits `MigrateAsync`, `EnsureCreatedAsync`, and `RunAsync`.
- Docker test invocations now use `-m:1`. The same full test suite is retained; serial project execution matches the established host verification command and avoids an emulated-container orchestration stall.

**Verification evidence**

- `dotnet build VejleProcurement.sln --no-restore --configuration Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal`: **PASS — 9 domain tests and 10 integration tests**. The integration suite starts the application with isolated SQLite databases, covering the awaited startup path.
- `sh -n scripts/container-start.sh`: **PASS**.
- `docker compose config --quiet`: **PASS**.
- **PASS:** `docker build --platform linux/amd64 --target final --tag vejleprocurement-sonar-triage:local .` completed the container Release build with 0 warnings/errors and the complete suite with 9 domain and 10 integration tests. The local Docker Desktop arm64 execution path could run Alpine but not glibc-based arm64 images; its working amd64 emulation was used only for these local checks. No Dockerfile platform or base-image tag was changed.
- **PASS:** a disposable final image container ran as UID `1654`, created its SQLite database owned by UID `1654`, and returned HTTP 200 on a loopback-only smoke request. The exact disposable container was stopped and removed afterwards.
- **PASS:** `docker build --platform linux/amd64 --target development --tag vejleprocurement-sonar-triage-development:local .` completed its serial full test stage. A disposable development container generated its HTTPS development certificate and returned HTTPS 200 on a loopback-only `curl --insecure` smoke request. The exact disposable container was stopped and removed afterwards.
- **PASS:** PR #11 (`feature/sonar-triage` to `develop`) completed both expected CI runs (`push` and `pull_request`) successfully. The pull-request run completed restore, Release build, full coverage test suite, Sonar upload, and the verified production-image build in 3 minutes. GitHub reported all four PR checks passed.
- **PASS / follow-up required:** the PR #11 SonarQube Cloud Quality Gate passed with `66.7%` coverage on new code, `0.0%` duplication on new code, no new Security or Reliability findings, and no occurrence of the five baseline issue identifiers in its new-code issue result. It reported two new Medium Maintainability findings for the mixed-case certificate configuration exports: `AaH_uFfBMDFofecq3csU` at `scripts/container-start.sh:12` and `AaH_uFfBMDFofecq3csV` at `scripts/container-start.sh:13`.
- **PASS:** specification/plan/tasks and the triage ledger were updated for ST-06/ST-07 before changing their exported names to the equivalent all-caps .NET configuration keys. `sh -n scripts/container-start.sh` passed; `docker build --platform linux/amd64 --target development --tag vejleprocurement-sonar-triage-development:allcaps .` passed its Release build and complete 9-domain/10-integration suite; a disposable development container returned HTTPS 200 on its loopback-only smoke request and was stopped/removed afterwards.
- SA-T11 is complete. SA-T12 and SA-T08 remain open pending the second CI/SonarQube Cloud analysis. An optional CodeRabbit Verify comment reported no scenarios completed, but it was not a required PR check; GitHub's required check summary remained green.
- **PASS:** after commit `c687bfb`, PR #11's second `push` and `pull_request` CI runs passed; GitHub again reported four successful checks and no conflicts. Its second SonarQube Cloud report passed the Quality Gate with 0 new issues, 0 accepted issues, 0 Security Hotspots, `66.7%` coverage on new code, and `0.0%` duplication on new code. That report is the evidence that the five baseline identifiers and ST-06/ST-07 are absent from the PR's new-code result; it does not change the historical issue state on `main` before a project-owner release merge.
- SA-T12 is complete. SA-T08's final consistency review compared `AGENTS.md`, the constitution, static-analysis specification/plan/tasks/triage ledger, README, CI workflow, and this logbook. All agree that CI runs on `push`/`pull_request`, Sonar credentials remain GitHub secrets, no unapproved threshold is enforced, feature work merges only into `develop`, and `develop`-to-`main` releases remain owner-only. The README wording was corrected to distinguish the historic `main` baseline from the verified PR remediation.

**Next safe action**

PR #11 has since been merged into `develop`. The owner has explicitly delegated creation of the identified `develop`-to-`main` release pull request for main-branch analysis. The agent may open that PR after the governance-documentation feature is merged, but must never merge it.

### 2026-11-22 - Feature-branch lifecycle governance

**Decision**

- After a feature pull request is verified and merged into `develop`, remove its remote branch and every local tracking copy only after confirming it has no unpublished commits and no open or explicitly owner-retained pull request.
- Preserve `main`, `develop`, active unmerged feature branches, and any branch explicitly retained by the project owner.
- The owner-controlled `develop`-to-`main` release boundary remains: the owner alone merges it. The agent may create or update an identified release pull request only on an explicit owner delegation in the current task.

**Specification-first documentation and branch evidence**

- Updated the MVP specification and technical plan before the repository guidance, then aligned the constitution, `AGENTS.md`, and README. T-019 records the completed policy definition.
- A refreshed remote inventory found no active feature branch: `feature/docker-ci`, `feature/release-governance`, `feature/sonarcloud-ci`, `feature/sonar-baseline-correction`, `feature/main-release-ownership`, and `feature/sonar-triage` are already merged into `develop`; GitHub reports no open pull request for them. They are eligible for cleanup once the current governance-documentation feature has itself merged.
- No `develop`-to-`main` pull request was created, updated, or merged during this work.

### 2026-11-22 - Post-release Sonar coverage-path evidence

**Observed release result**

- After release PR #13 reached `main`, SonarQube Cloud showed the original Security and Reliability triage succeeded: 0 open Security issues, 0 open Reliability issues, 25 open Maintainability issues, `70.9%` overall coverage, and no Security Hotspots.
- The Quality Gate nevertheless failed on the existing Sonar way condition of at least `80.0%` coverage on new code. The changed `Program.cs` startup code measured `66.7%` because `EnsureCreatedAsync` on its non-relational branch (`Program.cs:48`) was not exercised. No repository-specific overall-coverage threshold was proposed, changed, or claimed.

**Specification-first follow-up and local verification**

- SA-14 and SA-T13 were added before the test implementation. The owner approved the test-only `Microsoft.EntityFrameworkCore.InMemory` 10.0.13 package.
- Added an InMemory `WebApplicationFactory` and focused integration test. It verifies a non-relational `ProcurementDbContext` and reads seeded `ScreeningQuestions` after application startup, proving the real `EnsureCreatedAsync` fallback path initialized the database.
- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore --configuration Release --filter 'FullyQualifiedName~NonRelationalStartupTests' -m:1 --disable-build-servers -v:minimal`: **PASS — 1 integration test**.
- `dotnet build VejleProcurement.sln --no-restore --configuration Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings --results-directory <temporary-directory>`: **PASS — 9 domain tests and 11 integration tests**. The generated OpenCover report records two visits (`vc="2"`) for `Program.cs:48`.

**Remote verification**

- **PASS:** PR #14's normal `push` and `pull_request` Continuous integration runs both completed restore, Release build, full coverage suite, Sonar upload, and verified production-image build successfully. The complete suite remained 9 domain tests and 11 integration tests.
- **PASS:** the PR #14 SonarQube Cloud Quality Gate reported 0 new issues, 0 accepted issues, 0 Security Hotspots, and no annotations. Its `0.0%` coverage-on-new-code result is expected: the pull request changes only test/documentation code, whereas the original three `Program.cs` lines were introduced by the earlier release. The locally generated OpenCover report is the direct evidence that the previously uncovered line is now executed.
- SA-T13 is complete. No Sonar condition or quality-gate setting has been changed. The next project-owner release to `main` will provide the authoritative analysis of the original new-code condition.

### 2026-11-22 - Permanent main/develop branch protection

**Decision and scope**

- The project owner clarified that `main` and `develop` are permanently undeletable, both locally and remotely. This is a non-negotiable rule with no exception or owner override.
- Branch cleanup therefore applies only to a verified merged `feature/*` branch after its local/remote refs, unpublished commits, and pull-request retention state have been inspected. It never applies to `main` or `develop`.

**Specification-first alignment**

- T-020 updated the MVP specification and plan before the governing repository guidance. The completed consistency review confirmed that `AGENTS.md`, the constitution, README, and logbook use the same absolute wording.




### 2026-11-22 - Release PR #16 main-branch Sonar confirmation

**Observed release result**

- The project owner merged release PR [#16](https://github.com/mitanuriel/anskaffelsesplatform/pull/16) from `develop` to `main` at 16:05 UTC. No release merge or auto-merge setting was changed by the agent.
- The resulting `main` Continuous integration run completed successfully: restore, Release build, full test suite, coverage collection, SonarQube Cloud upload, and production-image build all remained in the established workflow.
- The SonarQube Cloud check for the merge commit passed its Quality Gate and reported `100.0%` coverage on new code, `0.0%` duplication on new code, 0 Security Hotspots, 0 accepted issues, and 25 reported new issues. This is the authoritative release evidence that the focused SA-T13 test resolved the previous `Program.cs:48` coverage gap and its `66.7%` new-code coverage condition.

**Policy status**

- No SonarQube Cloud quality-gate condition, quality profile, CI workflow, or repository-specific coverage threshold was changed. SA-T07 remains open and requires explicit owner approval before any threshold proposal or configuration.
- **NOT RUN locally:** this evidence-only documentation update did not change executable code, so no local build or test was rerun. The completed `main` CI and SonarQube Cloud checks are the verification for the release result recorded above.

### 2026-11-22 - Dynamic application-security analysis specification

**Scope and decision**

- Created `specs/changes/003-dynamic-analysis/` with a behavioural specification, technical plan, and staged task list for an independent DAST capability. It is separate from the existing CI/SonarQube Cloud feature and does not modify the procurement workflow.
- The proposed initial implementation is limited to an OWASP ZAP passive baseline scan of the commit's final runtime image in a disposable GitHub Actions runner environment. The target must use synthetic data and a fresh SQLite database, remain runner-loopback-only or on a dedicated Docker network, and be unconditionally destroyed after the scan.
- Active scans, production/shared-environment scans, authenticated scans, GitHub issue-writing, additional permissions/secrets, and merge-blocking rules are expressly deferred. Each needs separate owner approval and an updated specification where applicable.

**Verification status**

- **PASS (documentation review):** the constitution, requirements decision log, README, dynamic-analysis specification/plan/tasks, and this logbook distinguish the planned DAST capability from the delivered CI and SonarQube Cloud behaviour.
- **NOT RUN:** DAST workflow, scanner action/container, Docker target smoke test, build, xUnit, SonarQube Cloud, and production deployment. This increment changes specifications only and does not configure CI or an external scanner.

**Next safe action**

- DA-T02: obtain explicit owner approval for the reviewed scanner/action, separate workflow, minimal permissions, artifact policy, and anonymous passive-scan scope before any implementation work begins.

### 2026-11-24 - C-01 to C-03 consistency remediation

**Specification-first scope**

- Resolved C-01 by adding the documented `GET /api/v1/cases` endpoint and a contract-facing integration test.
- Resolved C-02 by implementing the existing provisional state-model paths: Architect requests return to Screening when an Applicant supplies information; Specialist requests pause the requesting task and return to Governance review when information is supplied.
- Resolved C-03 by exposing the existing `Ready to close -> Closed` transition as a labelled demo Administrator action.
- Added FR-014/FR-015, AC-06/AC-07, T-021/T-022, API documentation, and decision D-11 before or alongside the executable work. The workflow remains a demo assumption; no municipal role policy, real authentication, authorization, new dependency, or schema migration was introduced.

**Implementation and review**

- Added `CaseWorkflowService` with a focused EF store; extended existing screening/task services, state transitions, endpoints, and Blazor pages without changing the seeded routing rules.
- A waiting specialist task is intentionally absent from an open role queue and returns to Open only after the Applicant supplies information. Other governance tasks are unchanged; this is the minimum prototype interpretation recorded in D-11, not municipal policy.
- Renewed `specs/consistency-analysis.md`: C-01, C-02, C-03, and the former unused-task-status C-10 are now recorded as resolved. At that time, comments, administrator/super-user scope, global prototype notice, seeded configuration acceptance, SQL Server portability, and AFA remained open. The later C-04/C-09 owner decisions are recorded below.

**Verification**

- The initial non-interactive build/test attempts did not provide a terminal result, so their processes were stopped. A serial interactive restart then completed successfully.
- `dotnet build VejleProcurement.sln --no-restore -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore -m:1 --disable-build-servers -v:minimal`: **PASS — 11 domain tests and 15 integration tests**.
- **NOT RUN:** Docker runtime smoke tests, remote CI/SonarQube Cloud analysis, and DAST. No CI/container/DAST configuration changed in this increment.

### 2026-11-24 - PR #20 quality-gate follow-up

**Remote evidence and scope correction**

- PR [#20](https://github.com/mitanuriel/anskaffelsesplatform/pull/20) is a `feature/case-lifecycle-remediation` to `develop` pull request. Its push and pull-request Continuous integration jobs both passed their Release build, full test, and container-image stages.
- SonarCloud Code Analysis initially failed the PR at **63.0% new-code coverage** against an enforced **80%** condition. This contradicts the static-analysis documents' claim that no owner-approved repository quality threshold is enforced while SA-T07 remains open; the renewed consistency analysis records this as C-11.
- No CI workflow, SonarCloud setting, secret, dependency, or quality-gate policy was changed locally. The remediation is limited to tests and equivalent maintainability clean-up.

**Local remediation and verification**

- Replaced avoidable `Enumerable.Last()` calls on indexable history collections and simplified the next-responsible-role branch without changing workflow behaviour.
- Added `CaseLifecyclePageWorkflowTests`, which invoke the real scoped services through the Architect, Applicant case-detail, and Specialist page handlers for both success and validation-rejection paths. These are component-handler integration tests, not browser end-to-end tests.
- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings --results-directory TestResults`: **PASS — 11 domain tests and 20 integration tests**; OpenCover reports were generated.
- Follow-up commit `48d495e` passed all four PR checks: both Continuous integration runs, CodeRabbit, and SonarCloud. SonarCloud reports **83.5%** new-code coverage, `0.0%` duplication, and 0 security hotspots. Its passing summary also reports two new issues without item-level check annotations; the unauthenticated non-main-branch issue API denies access, so their required owner triage is recorded as C-12 rather than silently ignored.
- **Next safe action:** push this evidence-only documentation update and re-verify its PR checks before merging to `develop`. Separately, the owner must resolve C-11 (quality-gate policy) and triage C-12 (two reported SonarCloud issues).

### 2026-11-24 - C-04/C-09 owner decisions and MVP archive

**Owner decisions**

- The owner chose to defer general case and task comments from the MVP (C-04). The implemented optional `ScreeningAnswer.Comment` remains answer-specific context; it is not a general discussion, task-note, or comment-thread capability.
- The owner chose SQLite as the course prototype's sole supported persistence provider (C-09). No SQL Server portability, migration compatibility, or target-database support is claimed.

**Specification and archive outcome**

- Recorded the decisions as D-12 and D-13, added T-023, and aligned the MVP specification, plan, data model, README, and consistency analysis.
- Moved the completed MVP increment to `specs/archive/mvp/`. The archive is the historical behavioural record for the delivered prototype; a new active specification and task list are required before changing MVP behaviour.
- C-04 and C-09 are resolved by explicit owner-approved MVP boundaries. They are not evidence that a general comments capability or SQL Server support exists.

**Verification**

- **NOT RUN:** build and xUnit tests. This increment changes documentation and specification location only; it does not alter executable code, migrations, dependencies, CI, or container configuration.

### 2026-11-24 - 004 MVP shell alignment

**Scope and implementation**

- Created the concise active increment in `specs/archive/004-mvp-alignment/`, using the archived MVP as its behavioural baseline rather than repeating it.
- Resolved C-06 by moving the prototype boundary into `MainLayout` and removing redundant page-level notices. The shared notice states that data is synthetic, demo personas are not authentication, and seeded rules are not municipal policy.

**Verification**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --configuration Release --no-restore --filter 'FullyQualifiedName~CaseNavigationPageTests' -m:1 --disable-build-servers -v:minimal`: **PASS — 7 integration tests**.
- `dotnet build VejleProcurement.sln --no-restore --configuration Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings --results-directory TestResults`: **PASS — 11 domain tests and 24 integration tests**; OpenCover reports generated.

### 2026-11-25 - 005 continuous specification consistency

**Owner-approved scope**

- The owner approved a deterministic, offline CI gate that fails on declared structural specification violations. It runs on the existing push, pull-request, and manual workflow triggers before restore.
- The gate does not use AI, a secret, token, external service, or a Sonar-policy change. It does not claim to replace the human semantic review recorded in `specs/consistency-analysis.md`.

**Implementation**

- Added concise User story and Non-functional requirements sections to each tracked non-archived increment, without changing their product behaviour.
- Added `specs/consistency-contract.json`, `tools/verify_spec_consistency.py`, and standard-library fixtures. They validate declared files, headings, requirement/task identifiers, and safe references.
- Added the visible `Check specification consistency` CI step before .NET setup and dependency restore.
- The first PR run exposed an unchanged SonarCloud 80% new-code gate with no Python coverage report. The workflow now generates generic checker-and-fixture coverage from standard-library trace data and supplies it to the existing analysis; no quality-gate condition, profile, token, dependency, or external service was changed.

**Verification**

- `python3 tools/verify_spec_consistency.py`: **PASS**.
- `python3 -m unittest tools/tests/test_verify_spec_consistency.py`: **PASS — 13 tests**.
- The CI-equivalent standard-library trace collection produced valid generic coverage XML with **304/309 executable checker-and-fixture lines covered (98.4%)**.
- **PASS:** PR #25 commit `235f0f9` passed both build/test/container jobs and SonarCloud at **98.4% new-code coverage**. The passing Sonar summary still reports two new issues, which remain the separate C-12 triage item; it does not change a quality-gate policy.

### 2026-11-25 - Passive DAST implementation and local topology proof

**Approved scope and implementation**

- The owner approved DA-T02: the official OWASP ZAP image pinned to `ghcr.io/zaproxy/zaproxy@sha256:9624669db72f54d86c4b46a7064518bd9bf79d8c61a4c31befa9923489f328af`, a separate workflow, `contents: read` only, no secret or issue-writing permission, a dedicated Docker network, and redacted HTML/JSON reports retained for 14 days.
- Added `.github/workflows/dast.yml` without changing `.github/workflows/ci.yml`. It builds the final application image, starts it with `Data Source=/tmp/vejle-procurement-dast.db` and no published port, waits through the scanner container on an isolated network, then runs the anonymous ZAP baseline.
- ZAP exit codes `1` and `2` are recorded as completed informational results for triage; code `3` and unexpected codes fail the job. Report files are checked for credential and connection-string markers before upload. `always()` cleanup removes the target and network.

**Local verification**

- `python3 tools/verify_spec_consistency.py`: **PASS**.
- `python3 -m unittest tools/tests/test_verify_spec_consistency.py`: **PASS — 13 tests**.
- `docker build --target final --tag vejle-procurement-dast:local .`: **PASS — Release build 0 warnings/errors; Docker test stage passed 11 domain and 24 integration tests**.
- The local isolated-target scan used the pinned scanner image, an unmounted `/tmp` SQLite file, no published host port, and a dedicated Docker network: **PASS — readiness succeeded, ZAP completed with exit code 2 and 8 warning categories, both reports existed, and the sensitive-marker check passed**. The target, network, SQLite data, and temporary reports were then removed.
- The unreachable-target failure-path check: **PASS — ZAP returned exit code 3 and the dedicated network was removed by unconditional cleanup**.

**HTTPS follow-up before feature integration**

- The first feature-pull-request scan passed, but SonarCloud identified two clear-text internal target URLs and a world-writable report directory. The workflow is being tightened before integration: it now uses a fresh self-signed HTTPS target, keeps the certificate and its random password only within the disposable run, and prepares the scanner report directory for the pinned scanner user without world-write permission.
- A local HTTPS topology proof passed: scanner-container readiness trusted the generated public certificate, ZAP completed against the internal HTTPS target with exit code 2, and the disposable certificate, target, network, database, and temporary reports were removed. The feature pull request will be rerun to establish the corrected remote baseline.
- The first HTTPS feature-pull-request run scanned and uploaded the approved HTML/JSON report, then **failed visibly** because the workflow tried to remove the scanner-owned extra `zap.yaml`. The target, network, certificate, and temporary database cleanup still passed. The workflow now leaves that unuploaded file in the disposable runner workspace and restricts both redaction and artifact upload to the approved HTML/JSON files. The corrected run remains pending; this failure is not represented as a clean DAST result.

**Pending evidence**

- **PASS remotely:** PR #26 commit `78c0889` completed both `Build test and containerize` runs, SonarCloud, CodeRabbit, and the independent DAST workflow. DAST run `45656422735` built the final image, started the isolated HTTPS target, completed the passive baseline, passed its sensitive-marker check, uploaded `dast-zap-baseline-45656422735` for 14 days, and removed the target, network, certificate, and SQLite data.
- The downloaded artifact passed the sensitive-marker check. Its 17 alert references were recorded as evidence-based baseline acceptances or named follow-up work in `specs/changes/003-dynamic-analysis/zap-triage.md`; no alert is silently ignored. DA-T04 through DA-T06 are complete. No alert severity is a merge-blocking policy.

### 2026-11-30 - 004 MVP-alignment implementation baseline

**Approved scope and specification update**

- Reopened `004-mvp-alignment` as the active specification for the approved MVP changes: initial-character validation, complete optional-field transparency, project-labelled screening configuration, manual coordination for no-route results, and a visible demo Admin entry.
- Recorded the stakeholder distinction explicitly: transparency is confirmed, while the prototype's status labels and transitions remain project-defined display/workflow choices rather than municipal policy.
- Defined the MVP initials rule as letters including `Æ`, `Ø`, and `Å`, with spaces, periods, and hyphens allowed between letter groups. Digits and other punctuation remain invalid.
- Defined the no-route outcome as **Manual coordination required** with **Admin** as the next responsible prototype role. This replaces the prior no-match `Ready to close` behaviour and will be implemented and tested in later commits.

**Verification**

- `python3 tools/verify_spec_consistency.py --root .`: **PASS**.
- **NOT RUN:** .NET build and xUnit tests. This commit changes only the active specification, plan, task list, consistency status, and logbook; no executable code or schema has changed.

### 2026-11-30 - MA-02 and MA-03 intake transparency

**Implementation**

- Implemented the approved applicant-initials policy in the submission service and the intake form. It accepts letter groups including Danish letters, with spaces, periods, and hyphens between groups; unsupported characters, including a trailing newline, are rejected with a field-specific message.
- Updated the case detail page so all five optional intake fields remain visible and show `Not provided` when the applicant did not supply a value.
- Added endpoint and rendered-route coverage for valid and invalid initials, persisted accepted initials, required native input guidance, and the complete optional-field display for both omitted and blank optional text. The rendered HTML assertion decodes normal Razor HTML entities before checking the regular-expression attribute.

**Verification**

- `dotnet restore VejleProcurement.sln --disable-parallel -v minimal`: **PASS** using the project cache with normal network access after sandbox DNS could not resolve NuGet.org.
- `dotnet build VejleProcurement.sln --no-restore --configuration Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal`: **PASS — 11 domain tests and 37 integration tests**.
- `python3 tools/verify_spec_consistency.py --root .`: **PASS**.

### 2026-11-30 - MA-04 seeded screening boundary

**Implementation**

- Added visible Architect-screening text that identifies the seeded questions, routing rules, deadlines, and checklists as project-owned prototype configuration and course examples, not Vejle Kommune policy.
- Retained the existing deterministic route and duplicate-prevention coverage; no screening content, seed data, rule, deadline, checklist, API, persistence, or workflow behaviour changed.

**Verification**

- `dotnet test tests/VejleProcurement.IntegrationTests/VejleProcurement.IntegrationTests.csproj --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal --filter 'FullyQualifiedName~CaseNavigationPageTests|FullyQualifiedName~ScreeningWorkflowEndpointTests'`: **PASS — 13 integration tests**.
- `dotnet build VejleProcurement.sln --no-restore --configuration Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal`: **PASS — 0 warnings, 0 errors**.
- `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal`: **PASS — 11 domain tests and 38 integration tests**.

## Log rules for future entries

For every meaningful work batch, record:

1. The task/specification identifier affected.
2. The evidence or assumption used.
3. The implementation and review outcome.
4. The exact verification command/result, or the reason it could not run.
5. Any new risk, decision, or open question.

### MVP alignment — manual coordination

A completed screening without a routing match now directs the case to Admin. Closure requires completed routed work. Release tests passed (11 domain and 39 integration), including repeated screening completion and rejection of premature closure.

### MVP alignment — Admin navigation

PASS: `dotnet test -c Release --no-restore -m:1 --nologo` (11 domain, 41 integration). The loopback browser flow from New case through the shared Admin link opened the demo workspace with its prototype notice, empty queue and case overview link. The specification consistency check passed.

### 2026-11-30 — 006 frontend specification and baseline

- VF-T01–T02: activated the three local 006 documents and registered them with the consistency checker. Fetched `origin/develop` at `54b611d` (PR #28 merge). The remote branch had no 006 files. The merge tree matches `b216ebd`.
- The stakeholder replies and acquisition use case establish a need to see pending work and ownership. Examples introduced by “fx.” are questions. The stakeholder reply leaves status names unspecified. 004 remains the functional baseline.
- The new homepage will link to the intake form at `/cases/new`, cases, and governance tasks. Admin stays in the shared header. The private repository carries the logo source record for the loopback exam preview. The working name is **IT Agendas**.
- `python3 tools/verify_spec_consistency.py --root .`: PASS. The 006 specification commit contains documentation and a consistency manifest entry.

### 2026-11-30 — 006 English frontend implementation

- VF-T03–T08: added the three semantic homepage cards, the shared English header and prototype notice, and a compact layout using the 006 palette. The header shows the official logo only on a Development loopback URL. Moved the existing intake form to `/cases/new` and updated its entry links. Case, screening, queue, and Admin pages share the new presentation. Status and history labels are formatted for display.
- VF-T09: `dotnet build VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` passed with 0 warnings and 0 errors. `dotnet test VejleProcurement.sln --no-build --no-restore -c Release -m:1 --disable-build-servers -v:minimal` passed 11 domain and 48 integration tests. The initial sandboxed run aborted because the runner could not bind loopback. A rerun with loopback access passed, including OpenCover collection on the implementation build.
- `python3 tools/verify_spec_consistency.py --root .` passed. `python3 -m unittest tools/tests/test_verify_spec_consistency.py` passed all 13 checker tests.
- Chromium with a fresh loopback SQLite database verified Tab order and focus, the skip link, pointer/Enter/Space activation, the header and card destinations, initials validation and optional-field absence. The routed flow passed the information-request round trip, checklist guard, specialist completion and Admin closure. The unmatched flow showed Admin as next responsible, no governance tasks and no close action. The existing integration suite verifies repeated screening completion.
- Chromium found no horizontal overflow on the homepage, intake, overview, case detail, screening, queue and Admin at 320, 768 and 1280 px. The homepage showed one column at 320 px and two at 768 and 1280 px. Desktop and narrow screenshots were reviewed. The checked card, button, muted-copy and error contrast ratios ranged from 7.21:1 to 12.96:1.
- The inherited `develop` commit `54b611d` had green build and passive ZAP checks. Its Sonar analysis reported 73.3% new-code coverage against 80% and B new-code security against A. GitHub annotations identify two findings on `CaseSubmissionService.cs:12–14`: compile-time regex generation and a missing regex timeout. The feature PR tracks its own CI results.

### 2026-11-30 — 006 Sonar coverage follow-up

- PR #30 on `436d7a1` passed both build jobs and the passive ZAP baseline. Sonar failed the 80% new-code coverage condition at 49.7% and annotated the route test's fixed regex. CodeRabbit skipped review because reviews are disabled for `develop`.
- Added a rendered component test that invokes the relocated intake form's submit callback, checks field errors and verifies navigation to a persisted case. Extended page checks for Admin's ready and manual queues, the specialist queue, routed task labels and the shared error page. The task-card test now uses a generated regex.
- Release build passed with 0 warnings and 0 errors. Full Release tests with OpenCover passed 11 domain and 50 integration tests. The local check of added or modified instrumented lines and branches improved from 96/193 to 165/193 (85.5%). Sonar will calculate the official PR result on the pushed commit. The 80% condition remains in force.
- `python3 tools/verify_spec_consistency.py --root .` passed.

- On `8ca9c41`, the PR-specific Sonar gate passed at 80.7% new-code coverage. The generated-regex annotation was gone. The remaining annotation concerned a test assertion, so the test now checks for a non-null form model directly. The separate push analysis reported a B security rating on its branch baseline. The PR comparison against `develop` passed its security condition.

### 2026-11-30 — Release Sonar findings

- Verified three findings in the signed-in SonarQube Cloud analysis for release PR #31. Added compile-time generation and a 250 ms timeout to the initials regex. A timeout returns the existing field validation error. Carried forward the form-model null assertion from the frontend follow-up.
- Release build passed with 0 warnings and 0 errors. The full Release suite passed 11 domain and 50 integration tests, including the existing initials cases. The specification consistency checker and all 13 checker tests passed. The release analysis will verify the findings after integration into `develop`.

### 2026-11-30 — Specification folders and status review

- Confirmed release PR #31 merged into `main` at `b04cf12`. Archived the original MVP alongside completed 004, 005, and 006. Moved 002 and 003 to `specs/changes/` with their nine open checklist items.
- Revised feature status summaries and repository paths. Updated the read-only checker to validate both numbered locations and reject unchecked tasks in archived increments.
- The consistency checker, all 14 Python tests, the CI-equivalent trace run, and Git whitespace checks passed. The trace run covered 136 of 140 executable checker lines.

### 2026-11-30 — SA-T14 Dependabot example

- Added an inactive Dependabot example alongside spec 002 and declared its path in the consistency contract. It proposes weekly NuGet and GitHub Actions version updates into `develop`.
- Parsed the YAML with Ruby and checked the manifest directories against all projects with package declarations. The consistency checker, all 14 checker tests and Git whitespace checks passed.
- Activation requires an owner-reviewed `.github/dependabot.yml` on `main`. Live Dependabot jobs and their CI results remain to be verified after activation.

### 2026-11-30 — Dependabot activation configuration

- Copied the reviewed example to `.github/dependabot.yml` with the same weekly NuGet and GitHub Actions schedule and `develop` target. GitHub starts version-update jobs after the file reaches `main`.
- Verified the YAML, package paths, exact match with the reviewed example, specification checker, and 14 checker tests. Live job verification remains open under SA-T15 until release.

- Set both Dependabot update checks to Monday at 09:00 Europe/Copenhagen and verified both YAML files match.

### 2026-11-30 — Align EF Core dependency updates

- Dependabot PR #39 updated Design alone. The application build failed with CS1705 because Infrastructure resolved EF Core 10.0.15 while Web still referenced 10.0.13. The passive ZAP workflow stopped while building the same image.
- Replaced the separate Design and SQLite proposals with one update for the Design, SQLite, and InMemory package references. Verified the resolved EF Core packages in Infrastructure, Web, and IntegrationTests are all 10.0.15.
- Restore, Release build with zero warnings and errors, all 11 domain and 50 integration tests, and the specification checker passed.

- Consolidated the two checked GitHub Actions version bumps into the same dependency PR. `setup-dotnet` uses v6 and `upload-artifact` uses v7. Reran all 61 xUnit tests and all 14 checker tests successfully before the combined CI run.

### 2026-12-01 — Archived MVP and alignment consistency review

- Reviewed GitHub `main` at `650fb0e` and `develop` at `502646d`. Their trees match. Traced every archived FR, AC, MA and MAC to the plan, checked tasks and released evidence in [the consistency analysis and coverage matrix](../specs/consistency-analysis.md).
- Recorded how MA-05 supersedes the FR-06 unmatched path and adds `ManualCoordinationRequired` to the live API. The matrix flags the unsaved-only Draft path, Closed-case wording and gaps in direct persistence, routing and rendered transparency evidence.
- `dotnet test VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` passed (11 domain and 50 integration tests). Both builds, SonarQube Cloud, passive ZAP and CodeRabbit passed on release PR #42.
- `python3 tools/verify_spec_consistency.py --root .`, all 14 checker tests and `git diff --check` passed. Browser and Compose restart evidence was taken from the existing record. No new browser or Compose restart run was performed.

### 2026-12-01 — FR-01 and MA-07 audit follow-up

- Recorded D-15. Intake is submitted once, and Draft remains transient. Applicants can view submitted cases. Saved drafts, editing submitted intake and reopening cases are outside scope.
- Changed the Closed case detail to say that no further action is required. Added rendered assertions for all seven user-visible case states, including the closed outcome, Admin's manual coordination, and earlier-deadline IT Security responsibility with screening-answer context omitted from case detail.
- A first test run found that the completed screening page does not display saved answer context. The regression now checks that the context was saved through the screening API before checking its absence in the case view.
- `dotnet test VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` passed (11 domain and 50 integration tests). The specification consistency checker, its 14 tests and Git whitespace checks passed.

### 2026-12-01 — DA-F01–F03 and DA-F05–F06 header and encoding verification

- Reviewed the uncommitted November 25 work in the older `feature/dast-security-headers` checkout. Adapted the approved response headers and output-encoding regression to the current frontend. The root document sends CSP as an HTTP header with a fresh nonce for the generated Blazor import map. The policy permits the same-origin application resources and connection needed by the documented startup flow.
- `dotnet test VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` passed 11 domain and 54 integration tests on the DAST branch's PR #44 base. Tests cover distinct import-map nonces, headers on HTML and JSON responses, and literal rendering of synthetic intake text containing inert markup.
- The README loopback startup worked against a temporary SQLite database. In Chrome, navigated from the homepage to intake, submitted a synthetic case, saw markup characters displayed as text, and reached the interactive Architect screening form. Chrome logged the Blazor WebSocket connection and no Content Security Policy error during the smoke test.
- [PR #47 passive run](https://github.com/mitanuriel/anskaffelsesplatform/actions/runs/46735573953) passed final-image build, HTTPS readiness, passive scan, report redaction and upload, and cleanup. The report no longer lists the tracked CSP, cross-origin, Permissions-Policy, or nosniff findings. The form-handler signal remains informational and was dispositioned using the source review and encoding regression. The cookie remains DA-F04. [The triage ledger](../specs/changes/003-dynamic-analysis/zap-triage.md) records all nine report references.

### 2026-12-01 — FR-03, FR-05 and SA-T15 evidence follow-up

- FR-03 and MA-03: verified that one intake submission stores department/location, supplier, data categories, a fractional budget, and timeline together. A separate case-detail API request reads all five back from the test SQLite database.
- FR-05: completing screening with only the demo budget rule matched creates one Finance task with its required checklist and assigns Finance as the next responsible role in Governance review.
- SA-T15: verified the live NuGet and GitHub Actions jobs against `develop`, the four bot proposals and the checks on consolidated PR #41. The linked evidence is in [the static-analysis tasks](../specs/changes/002-static-analysis/tasks.md). SA-T07 remains open for the owner's gate decision.
- `dotnet test VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` passed 11 domain and 51 integration tests. The sandboxed attempt could not bind the test runner's loopback socket. The retry with loopback access passed. The specification checker, its 14 tests and `git diff --check` passed.

### 2026-12-01 — MA-09 partial Architect screening save

- Reproduced the reported failure in Chrome. One selected answer plus blank questions sent empty values to the service, which correctly rejected them. The generic error appeared above the form, away from **Save answers**.
- The form now saves selected answers and their context, displays confirmation or guidance beside the action buttons, and keeps text for an unanswered question in the current form. Completion still requires every required question. Updated the MVP alignment specification, plan, tasks, and coverage matrix under MA-09/MAC-08.
- Chrome verified the empty-save guidance, successful partial save, retained answer on reload, blocked incomplete completion, and one GDPR task after finishing the questions. The rendered handler test verified persistence of both the selection and context through a separate SQLite-backed API request, with no governance task created by partial save.
- `dotnet test VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` passed 11 domain and 52 integration tests. The structural checker, its 14 tests and Git whitespace checks passed.
- The first SonarQube Cloud check reported 67.4% new-code coverage. Extended the rendered test through both save confirmations, rejected incomplete completion, and successful seeded routing. The same Release suite with the CI OpenCover settings passed all 63 tests and covered all 23 changed executable lines in the screening component locally.

### 2026-12-03 — MA-01 shared banner removal

- Applied D-16 by removing the shared prototype boundary banner and its dedicated styles. The header still identifies IT Agendas as a prototype. Recorded the change in MA-01, MAC-01, and MA-T18.
- The first Release run identified two assertion changes needed by D-16. The branding check now accepts Blazor's scoped attribute, and the Admin test checks the page's own demo workspace copy. The Release rerun passed 11 domain and 56 integration tests, including seven rendered-route checks. The structural checker, its 14 tests, and Git whitespace checks passed.
- Rebuilt and restarted the local app. The Cases response showed the compact Prototype label and omitted the banner.

### 2026-12-03 — Exam quality policy and security scope

- D-17 records the existing Sonar way gate as the manual feature-merge criterion. Where the coverage condition applies, it uses at least 80% coverage on new code. Overall coverage remains a reported metric. Completed SA-T07 and C-11. The older findings remain in C-12.
- D-18 defers real login, session design, and cookie-policy changes beyond the exam. DA-F04 continues to track the observed antiforgery-cookie alert. The prototype retains its demonstration personas and existing safeguards.
- The structural checker, its 14 tests, and Git whitespace checks passed for the documentation changes.

### 2026-12-03 — Examiner README

- Retired the initial draft review after confirming its sole reference was the historical logbook entry. The final scope and evidence are recorded in the MVP specification, decision log and coverage matrix.
- Shortened the README to the current prototype, a single startup command, a short exam walkthrough and the xUnit command. In a clean source snapshot, `dotnet run` restored and built the app, created a healthy SQLite database with four questions and four routing rules, and served the case overview API. Used port 5187 for the check because the running demo occupied 5087. `dotnet test VejleProcurement.sln` passed all 67 tests. The structural checker, its 14 tests and Git whitespace checks passed.

### 2026-12-03 — Docker Blazor static-asset remediation

- Reproduced a Docker-only failure where the application returned HTTP 404 for `_framework/blazor.web.js`. The HTML rendered, but Interactive Server Blazor did not attach, so the intake form could display typed values without submitting the component model. Native Debug and Release runs served the fingerprinted framework script correctly.
- Traced the missing asset to the solution-level Docker restore/build state. A forced web-project restore performed after the tested solution stage, followed by a clean web build for the development target and a clean web publish for the final target, regenerated the complete static-web-asset metadata. Both targets retain the existing full-test gate, development HTTPS certificate flow, named-volume support, and non-root final runtime.
- `docker compose config --quiet` and `sh -n scripts/container-start.sh`: **PASS**.
- `docker build --target final --tag vejle-procurement-fixed .`: **PASS — Release build 0 warnings/errors; 11 domain and 56 integration tests passed**. A disposable final container returned HTTP 200 for `/` and `/_framework/blazor.web.js`, emitted the fingerprinted `blazor.web.whefm3rrpu.js` URL, and ran as UID/GID 1654.
- `docker build --target development --tag vejle-procurement-development-fixed .`: **PASS**. Its startup reran all 67 tests, generated the ephemeral HTTPS certificate, and returned HTTPS 200 for `/` and `/_framework/blazor.web.js` against an isolated synthetic SQLite database.
- Replaced the temporary showcase workaround with the corrected final image on loopback port 5087 while preserving the named SQLite volume and assigning it to UID/GID 1654. Browser verification submitted synthetic case `VK-2026-FD8154CCB727428C8C244E16964824A5`; the case-detail page showed status `Submitted`, Architect as the next role, and a `Case submitted` history event.
- No schema, dependency, API, authentication, authorization, workflow, CI, or production configuration changed. The Docker volume gained only the explicitly requested synthetic verification case. Because the laptop source snapshot contains no `.git` directory, the exact verified two-file patch was reproduced in a temporary genuine checkout for the requested commit.
