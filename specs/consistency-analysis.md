# Consistency Analysis and Implementation Coverage Matrix

**Project:** VejleProcurement / Anskaffelsesplatform
**Analysis date:** 25 November 2026
**Scope:** the actual repository's specifications, decision records, code, tests, Docker/CI configuration, README, and logbook. The project report and report-generation files were deliberately excluded.

## Executive conclusion

The core MVP is coherent and substantially implemented: an applicant submits a case; an architect completes a seeded screening; deterministic routing creates role-owned tasks; a specialist completes the required checklist; and the case view displays progress. The source, tests, migrations, Dockerfile, and CI workflow support that vertical slice.

The repository is not fully consistent. The active P1 gaps are administrator/departmental-super-user capabilities and a currently enforced SonarCloud coverage threshold that has no matching approved policy. General comments are explicitly deferred from the MVP, and SQLite is the declared sole prototype provider; the former API, lifecycle, and application-shell inconsistencies are resolved and recorded below.

The static-analysis feature is implemented in CI and documentation. PR #20 initially failed its SonarCloud check at **63.0% new-code coverage** against an enforced **80%** condition. Follow-up commit `48d495e` passed all PR checks, including SonarCloud at **83.5% new-code coverage**, but the check also reports two new issues that require triage. CI now also runs an offline, deterministic consistency gate for declared specification relationships; it is intentionally narrower than human semantic review. The dynamic-analysis feature is now independently delivered and remotely verified as a passive, anonymous baseline; its alert dispositions and future security-header/session follow-up tasks are recorded separately.

## Evidence and interpretation

### Reviewed artifacts

| Area | Sources reviewed |
|---|---|
| Product/governance | `specs/constitution.md`, `docs/requirements-decision-log.md`, `docs/logbook.md`, `README.md` |
| Archived MVP record | `specs/archive/mvp/spec.md`, `plan.md`, `tasks.md`, `data-model.md`, `contracts/openapi.yaml` |
| Archived MVP alignment | `specs/archive/004-mvp-alignment/spec.md`, `plan.md`, `tasks.md` |
| Quality features | `specs/changes/002-static-analysis/*`, `specs/changes/003-dynamic-analysis/*`, `specs/archive/005-continuous-spec-consistency/*`, `specs/consistency-contract.json`, `tools/verify_spec_consistency.py`, `.github/workflows/ci.yml`, Docker assets |
| Implementation/evidence | `src/`, `tests/`, migrations, Dockerfile, docker compose configuration, and startup script |

No report or report-generation artifact was consulted or used as evidence for this document.

### Coverage classifications

| Classification | Meaning |
|---|---|
| **Covered** | Requirement has a corresponding implementation and at least source-level test/evidence mapping. |
| **Partial** | A meaningful subset is implemented, but a stated behaviour, contract, or verification is missing. |
| **Deferred by MVP boundary** | Deliberately outside the two-day prototype; this is not production coverage. |
| **Planned only** | A later specification exists but its delivery task is open. |
| **Not covered** | No implementation or explicit approved deferral was found. |

Coverage is based on source inspection and the current verification run. After an initial non-interactive invocation left processes without a final result, the processes were stopped and restarted in one serial interactive session. The current solution build and full xUnit suite both completed successfully. Historical evidence in `docs/logbook.md` remains supplementary rather than a substitute for that result.

## Specification consistency findings

Priority: **P1** requires a requirement/behaviour decision before the MVP can be treated as internally consistent; **P2** is material traceability or scope debt; **P3** is a quality/documentation discrepancy.

### Task-status overview

| ✅ Resolved implementation tasks | 🔴 Owner decisions required (P1) | 🟠 Follow-up / scope work (P2) | Total tracked items |
|---:|---:|---:|---:|
| 8 | 2 | 2 | 12 |

The icons are a visual status key: **✅ Resolved** means the stated remediation is implemented and verified; **🔴 Owner decision required** means implementation would set policy or product scope; **🟠 Follow-up / scope work** means the evidence gap or prototype variance still needs a documented resolution.

### Resolved tasks ✅

| Status | Task | Resolved requirement or inconsistency | Delivered resolution | Verification evidence |
|---|---|---|---|---|
| ✅ | C-01 | The documented case-overview API was missing. | Implemented `GET /api/v1/cases` through `CaseQueryService.GetSummariesAsync`, returning the documented `CaseSummary` shape. | `CaseOverviewEndpointTests.Get_returns_case_summaries_matching_the_documented_contract` passed. |
| ✅ | C-02 | The initial lifecycle specification required an information-request path. | Added Architect and Specialist information requests, Applicant resumption, history events, queue handling, API routes, and demo UI controls. A specialist-requested task becomes `WaitingForInformation` and is reopened when information is supplied. | AC-06 is specified; `CaseLifecycleEndpointTests` covers both paths; domain tests cover the transition and task guard. |
| ✅ | C-03 | The case lifecycle had no specified closure path. | Added the demo Administrator closure workflow, API route, UI control, history event, FR-015, and AC-07. | `CaseLifecycleEndpointTests.Ready_to_close_case_can_be_closed_through_the_demo_workflow` passed. |
| ✅ | C-04 | General comments were a confirmed retained-data need but had no MVP implementation or explicit exclusion. | The owner deferred general case/task comments from the MVP in D-12. The existing optional `ScreeningAnswer.Comment` remains answer-specific context, not a comment facility. | D-12, archived MVP out-of-scope boundary, data-model clarification, T-023, README, and logbook agree. |
| ✅ | C-06 | The application-shell boundary requirement was not met globally. | Moved the prototype boundary to `MainLayout` as the single app-wide notice and removed redundant page-level copies. | MA-01 and `CaseNavigationPageTests.Shared_layout_renders_the_prototype_notice_on_every_tested_route` passed for `/`, `/cases`, `/tasks`, and `/not-found`. |
| ✅ | C-07 | Requirement-to-implementation-to-test traceability was not centralised. | Created this canonical matrix and added the deterministic `005` gate for declared structural relationships. | The matrices map requirements to evidence; `tools/verify_spec_consistency.py` checks declared files, headings, identifiers, and references. |
| ✅ | C-09 | SQL Server was stated as a target while the implementation was SQLite-specific. | The owner declared SQLite the course prototype's sole supported persistence provider in D-13. No SQL Server portability claim remains. | D-13, archived MVP NFR/plan, T-023, README, and logbook agree. |
| ✅ | C-10 | `WaitingForInformation` existed as an unused enum/API state. | Made the status a reachable workflow state through the Specialist information-request flow. | Specialist information-request integration test passed. |

### Unresolved tasks 🔴 / 🟠

| Status | Task | Priority | Gap, orphan, or contradiction | Evidence | Required next action |
|---|---|---|---|---|---|
| 🔴 Owner decision | C-05 | P1 | **Gap:** the administrative/super-user need is only partly represented by a demo persona. | Decision-log R-07 requires IT administration and departmental super-user task management. The demo Admin workspace supports manual coordination visibility and case closure. Real configuration, assignment, and departmental super-user workflows remain open. | Decide the minimum admin/super-user actions for this MVP, implement them with a non-demo security model when appropriate, or explicitly defer R-07 with stakeholder acceptance. |
| 🟠 Scope decision | C-08 | P2 | **Contradiction:** the confirmed configurable municipal dialogue tree is narrowed to seeded data without a clear customer-accepted MVP variance. | Decision-log R-03 says configurable dialogue tree; D-03, MVP plan decision 3, and code use EF seed configuration without an admin workflow. The real dialogue tree is intentionally unavailable. | Treat the seeded configuration as a documented demo variance; obtain acceptance of the MVP boundary and state who/version-controls the real configuration later. |
| 🔴 Owner decision | C-11 | P1 | **Contradiction:** the delivered SonarCloud gate enforces an 80% new-code threshold while the approved static-analysis documents say no repository quality threshold is owner-approved and SA-T07 remains open. | PR #20 initially failed at 63.0%; follow-up commit `48d495e` passed at 83.5%. The actual external gate remains 80%, while `specs/changes/002-static-analysis/tasks.md` leaves threshold policy SA-T07 unchecked. | The project owner must either approve and document the 80% threshold (including scope/exceptions/merge effect) or change the external gate through the separate approved configuration process. |
| 🟠 External triage | C-12 | P2 | **Missing evidence:** the passing follow-up SonarCloud result reports two new issues, but their item-level details were unavailable through the unauthenticated non-main-branch API and the check emitted no annotations. | SonarCloud's passing result for `48d495e` reports “2 New issues”, 0 security hotspots, 83.5% coverage, and 0.0% duplication. The public issue API rejects non-main branch access without organization authorization. | A project owner with SonarCloud access must triage each issue as fixed, accepted with rationale, or follow-up work and record the result. Do not represent this run as zero-new-issue evidence. |

## Requirement and implementation coverage — procurement MVP

The matrix covers the behavioural requirements in the archived MVP record at `specs/archive/mvp/spec.md`. The latest complete suite passed: **11 domain tests and 24 integration tests passed**.

| Requirement | Implementation coverage | Source evidence | Test/evidence mapping | Status |
|---|---|---|---|---|
| FR-01 — validated draft/submission | Applicant form collects initials, system name, purpose and submits through `CaseSubmissionService`; server validates the three required fields. | `Home.razor`, `CaseSubmissionService.cs`, `ProcurementCase.cs`, `CaseEndpoints.cs` | `CaseSubmissionEndpointTests.Post_with_required_case_details_creates_a_submitted_case`; invalid-details test | **Covered** |
| FR-02 — unique case number and Submitted status | `GuidCaseNumberGenerator` creates a human-readable `VK-YYYY-...` number; the DB enforces unique `CaseNumber`; submission transitions Draft → Submitted. | `ICaseNumberGenerator.cs`, `ProcurementDbContext.cs`, `ProcurementCase.cs` | Submission endpoint test checks pattern, status, and persisted history. No collision/concurrency test was found. | **Partial** |
| FR-03 — optional intake data retained | DTO, entity, EF mapping, API schema, and UI carry department/location, supplier, data categories, budget, and timeline. Negative budget is rejected. | `CreateProcurementCaseCommand.cs`, `ProcurementCase.cs`, `ProcurementDbContext.cs`, `Home.razor`, OpenAPI contract | Submission test supplies optional values but does not assert their persisted values; no field-length/boundary tests found. | **Partial** |
| FR-04 — saved seeded screening | Architect page starts screening, saves answers, and completes all active seeded questions; answers persist. | `ArchitectScreening.razor`, `ScreeningWorkflowService.cs`, `ScreeningSession.cs`, migrations/configuration | `ScreeningWorkflowEndpointTests.Start_save_and_complete_persists_the_screening_answers`; `ScreeningSessionTests` | **Covered** |
| FR-05 — deterministic once-only routing | Seeded rule set is stored in EF configuration; planner filters duplicate rule keys; database has unique `(CaseId, RuleKey)`. | `PrototypeScreeningConfiguration`, `ScreeningTaskPlanner`, `ProcurementDbContext`, workflow service | Planner idempotency test; screening endpoint retry test | **Covered** for four demo rules only |
| FR-06 — Governance review / Ready to close after screening | Completion selects GovernanceReview when matching tasks exist and ReadyToClose if none match. | `ScreeningWorkflowService.CompleteAsync`, `ProcurementCase.CompleteScreening` | No-match screening integration test; `ProcurementCaseTests` | **Covered** |
| FR-07 — role-owned open queue | Query filters open tasks by `GovernanceRole`; queue UI filters the selected demo specialist role. It is not access control. | `EfTaskWorkflowStore`, `TaskWorkflowService`, `SpecialistQueue.razor` | `TaskWorkflowEndpointTests.Queue_is_role_scoped...` | **Covered** within the demo-persona boundary |
| FR-08 — checklist completion guard | Required incomplete checklist items reject task completion; UI enables checklist completion. | `GovernanceTask.Complete`, `TaskWorkflowService`, `SpecialistQueue.razor` | `GovernanceTaskTests`; task-workflow integration test | **Covered** |
| FR-09 — case Ready to close after required tasks | Completing the last required task moves GovernanceReview → ReadyToClose and records history. | `TaskWorkflowService.CompleteAsync`, `ProcurementCase.MarkReadyToClose` | Task-workflow integration test | **Covered** |
| FR-10 — transparent case detail | Case detail contains status, next role, task count/tasks and due dates, screening summary, and history; it does not render answer comments/notes. | `CaseQueryService`, `CaseDetail.razor`, `ScreeningWorkflowService` | Task-workflow integration test asserts core DTO fields; page navigation tests prove routes. No complete rendered AC-04 assertion was found. | **Partial** |
| FR-11 — history events | Events are written on submission, screening start/completion, and all implemented state changes. | `ProcurementCase.cs`, workflow services, DbContext | Submission/screening/task integration tests assert selected events. No focused test covers every required event/transition. | **Partial** |
| FR-12 — document-reference metadata only | Case-detail UI and `DocumentReferenceService` validate and persist display name, type, and external reference; no file content is uploaded. | `CaseDetail.razor`, `DocumentReferenceService.cs`, `DocumentReference.cs`, EF mapping | `DocumentReferenceServiceTests` covers persist/retrieve and validation | **Covered** |
| FR-013 / AC-05 — return to overview | Case detail and task queue link back to `/cases`; overview links to case detail. | `CaseDetail.razor`, `CaseOverview.razor`, `SpecialistQueue.razor` | Three `CaseNavigationPageTests` | **Covered** |
| FR-014 / AC-06 — information request lifecycle | Architect and Specialist request routes enter Waiting for information; the Applicant action resumes Screening or Governance review and reopens the requesting specialist task. | `ScreeningWorkflowService`, `TaskWorkflowService`, `CaseWorkflowService`, API endpoints, Architect/Specialist/Case-detail pages | `CaseLifecycleEndpointTests`, `CaseLifecyclePageWorkflowTests`, `ProcurementCaseTests`, and `GovernanceTaskTests` | **Covered** as a demo workflow |
| FR-015 / AC-07 — closure | Case-workflow service closes only ReadyToClose cases and records `CaseClosed`; the case detail exposes the demo Administrator action. | `CaseWorkflowService`, `CaseEndpoints`, `CaseDetail.razor`, `ProcurementCase` | Positive and premature-close `CaseLifecycleEndpointTests`; `CaseLifecyclePageWorkflowTests` exercises the page handlers. | **Covered** as a demo workflow |

### MVP non-functional coverage

| Requirement area | Coverage | Status |
|---|---|---|
| Required stack | Blazor, ASP.NET Core, EF Core, SQLite, and xUnit are present. SQLite is the explicitly sole supported prototype provider; no SQL Server compatibility is claimed. | **Covered for the declared prototype boundary** |
| Server plus form validation | Server validation exists for case submission, screening, task completion, and document-reference input; forms show errors. | **Covered** for implemented flows |
| Synthetic data/no secrets | Demo seed data and demo notices are present; no secret value was found in reviewed sources. | **Covered by source review** |
| Application-shell prototype notice | `MainLayout` renders the accessible shared notice. The four-route rendered integration test verifies it on normal and not-found routes. | **Covered — C-06 resolved** |
| Accessibility labels/text status equivalent | The reviewed forms have labels and text status. No repository-wide accessibility audit or automated test exists. | **Partial** |
| Docker reproducibility/persisted development SQLite | Docker build runs tests before publish; development startup runs tests and Compose uses a named volume. Docker runtime verification was not rerun for this application/workflow change. | **Covered in configuration; Docker not rerun** |
| CI on push/PR with build/test/image | CI configuration restores, builds Release, tests with coverage, uploads scanner results, then builds final image. PR #20 follow-up commit `48d495e` passed both CI jobs and the SonarCloud quality gate. | **Covered; C-11 policy and C-12 triage remain** |

## Confirmed business needs outside or only partly inside the MVP

| Confirmed/decision-log need | Actual treatment | Coverage status |
|---|---|---|
| R-01 structured intake | Implemented through FR-01 to FR-03. | **Covered** |
| R-02 retain cases, screening, tasks, statuses, comments, document information | Cases, screening answers (including answer-specific context), tasks, statuses, and document metadata are implemented. General case/task comments are explicitly deferred by D-12. | **Deferred by MVP boundary — C-04 resolved** |
| R-03 configurable dialogue tree | Four data-seeded demonstration questions/rules; no configuration management UI or owner workflow. | **Deferred by MVP boundary, acceptance needed — C-08** |
| R-04 governance tasks with deadlines/checklists/evidence | Seed rules create deadline/checklist tasks; document reference is case-scoped metadata, not task-scoped evidence. | **Partial** |
| R-05 applicant/specialist/coordinator transparency | Case detail, role queue, and case overview implement the demonstration flow. There is no real identity/permission model. | **Covered for demo; deferred for real users** |
| R-06 initials important; other intake data optional initially | D-02 and FR-01 to FR-03 implement this decision. | **Covered** |
| R-07 administrator/super-user capability | Demo Administrator closes ReadyToClose cases; no IT administration or departmental super-user function exists. | **Partial — C-05** |
| R-08 statuses not fixed | The provisional model is visibly labelled as an assumption and all documented MVP paths, including information request and closure, are implemented. | **Covered as a prototype assumption** |
| AFA/DPIA conditions | A demo DPIA checklist item exists. AFA remains an open question without a workflow trigger. | **Partial / assumption** |

## Static and dynamic analysis coverage

### Static analysis (`specs/changes/002-static-analysis`)

| Requirement group | Observed implementation/evidence | Status |
|---|---|---|
| SA-01 to SA-03 — coverage and scanner ordering/configuration | `coverlet.runsettings` creates OpenCover reports; CI installs SonarScanner, begins analysis before Release build, runs full tests with coverage, and uploads after tests. PR #20's follow-up analysis passed at 83.5% new-code coverage. | **Covered in configuration and current run** |
| SA-04 and SA-07 — secret and visible failure handling | CI supplies `SONAR_TOKEN` through a GitHub secret environment variable; normal workflow step failure stops the job. No token value is in the reviewed repository. | **Covered in configuration** |
| SA-05, SA-06, SA-08, SA-10 to SA-13 — external result, baseline, and triage | Baseline/triage records and checked tasks exist. PR #20 initially failed at 63.0% coverage; follow-up `48d495e` passed the gate at 83.5%, but reports two new issues without available item-level triage evidence. | **Gate passed; issue triage pending — C-12** |
| SA-09 — cross-document consistency | Static-analysis documents say no owner-approved threshold is enforced, but the observed SonarCloud gate enforces 80% new-code coverage. | **Contradiction — C-11** |
| SA-14 — cover a changed application path rather than lower a threshold | `NonRelationalStartupTests` exercises the non-relational `EnsureCreatedAsync` startup path. | **Covered in source and full-suite run** |
| SA-T07 — repository-specific quality threshold | Task remains unchecked, but the observed SonarCloud gate enforces 80% new-code coverage. | **Open task contradicted by delivered gate — C-11** |

### Dynamic analysis (`specs/changes/003-dynamic-analysis`)

| Requirement group | Observed implementation/evidence | Status |
|---|---|---|
| DA-01 to DA-12 | `.github/workflows/dast.yml` is separate from CI and uses an official pinned ZAP image, an internal dedicated Docker network, a fresh unmounted SQLite database, a workflow-generated self-signed HTTPS target, a bounded readiness check, 14-day redacted reports, and unconditional cleanup. It has `contents: read` only and no GitHub secret. PR #26 run `45656422735` completed all DAST stages successfully, and the downloaded artifact passed the sensitive-marker check. | **Delivered and remotely verified; informational alert follow-up remains** |
| DA-T01 to DA-T06 | Specification, approval, local target/failure-path evidence, remote workflow evidence, alert triage, and cross-document review are recorded. | **Covered** |
| DA-F01 to DA-F06, DA-T07 to DA-T08 | CSP, cross-origin, permissions, cookie, response-header, and form-handler reviews remain explicit follow-up work. Blocking policy and active/authenticated scans remain deferred. | **Open future scope; no current merge enforcement** |

No contradiction was found between the dynamic-analysis specification and the implementation. It is remotely verified as a passive baseline, and it must not be described as a severity-based merge policy or as active/authenticated/production scanning.

### Continuous specification consistency (`specs/archive/005-continuous-spec-consistency`)

| Requirement group | Observed implementation/evidence | Status |
|---|---|---|
| SC-01 to SC-04 — structural consistency gate | `specs/consistency-contract.json` declares both active and completed numbered increments in their current locations; the standard-library checker validates required files, headings, identifiers, safe declared references, and task requirement IDs. Its 13-test suite covers normal and malformed-contract paths; CI runs it before restore and supplies a standard-library generic coverage report for the checker and fixtures to the existing analysis. PR #25 commit `235f0f9` passed both build/test/container jobs and SonarCloud at 98.4% new-code coverage. | **Covered — remote gate verified** |

The gate does not infer semantic contradictions, municipal policy, or requirement sufficiency. Those remain human-reviewed in this document and the decision log.

## Orphans and missing evidence

| Orphan | Effect |
|---|---|
| Administrator/departmental super-user operating model | Confirmed need with no usable function, authorization model, or acceptance scenario. |
| AFA meaning/trigger | Still an open decision; no model/rule/test maps it. |

## Recommended resolution order

1. Resolve C-11 through an owner decision: document/approve the 80% gate with its scope and exceptions, or change the external gate through the approved configuration process. Independently triage the two issues reported by the passing follow-up analysis (C-12).
2. Record a stakeholder-approved MVP variance for admin/super-user management and seeded configuration—or implement the minimum required capability. Comments and SQL Server portability are already resolved as the D-12/D-13 MVP boundaries.
3. Define AFA meaning/trigger before adding any rule or checklist that represents it.

## Verification record for this review

| Check | Result |
|---|---|
| Specification/decision/code/test/CI review | **PASS** — performed against the actual VejleProcurement repository. |
| Project reports | **NOT USED** — excluded from scope. |
| C-04/C-09 decision and archive alignment | **PASS** — D-12/D-13, T-023, the archived MVP record, README, logbook, and this analysis use the same explicit MVP boundaries. |
| MA-01 shared application-shell notice | **PASS** — focused `CaseNavigationPageTests` ran 7 tests with 0 failures; the four-route notice scenario passed. |
| SC-01 to SC-04 local gate | **PASS** — 13 standard-library tests and the real checker passed; the generated generic report contains 304 covered of 309 executable lines (98.4%). |
| PR #25 remote structural gate | **PASS** — commit `235f0f9` passed both `Build test and containerize` jobs and SonarCloud at 98.4% new-code coverage. SonarCloud still reports two new issues, tracked separately as C-12. |
| Current `dotnet build VejleProcurement.sln --no-restore --configuration Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` | **PASS** — 0 warnings, 0 errors. |
| Current `dotnet test VejleProcurement.sln --no-build --no-restore --configuration Release -m:1 --disable-build-servers -v:minimal --collect:"XPlat Code Coverage" --settings tests/coverlet.runsettings --results-directory TestResults` | **PASS** — 11 domain tests and 24 integration tests; OpenCover reports generated. |
| PR #20 remote build/test/container jobs | **PASS** — follow-up commit `48d495e` completed both push and pull-request `Continuous integration` jobs successfully. |
| PR #20 SonarCloud Code Analysis | **PASS** — follow-up commit `48d495e` passed at 83.5% new-code coverage, 0.0% duplication, and 0 security hotspots. It also reports two new issues pending individual triage (C-12). |
| Docker/DAST runtime verification | **PASS** — local target/readiness/scan/failure-path checks passed, and PR #26 run `45656422735` passed its isolated final-image HTTPS scan, redaction check, artifact upload, and cleanup. |
