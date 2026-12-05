# Consistency Analysis and Implementation Coverage Matrix

**Project:** VejleProcurement / Anskaffelsesplatform
**Analysis date:** 1 December 2026
**Scope:** the actual repository's specifications, decision records, code, tests, Docker/CI configuration, README, and logbook. The project report and report-generation files were deliberately excluded.

## Executive conclusion

Reviewed on 1 December 2026 against GitHub `main` at `650fb0e` and `develop` at `502646d`. The two commits have identical trees. The archived original MVP has **15 functional requirements, 7 acceptance scenarios and 23 checked tasks**. The archived alignment has **8 requirements, 7 acceptance scenarios and 14 checked tasks**. All are traced below.

The main workflow is implemented and the Release suite passed **61 tests**. Alignment 004 deliberately changes the no-match outcome in FR-06. A case with no routing matches requires manual coordination by demo Admin and cannot be closed. The archived API enum describes the original baseline. The live API adds `ManualCoordinationRequired` as recorded in the 004 plan.

The follow-up records D-15 for FR-01 and verifies the Closed-case message and each user-visible state under MA-07. The endpoint suite now verifies all five supplied optional fields in a single SQLite round trip and the positive Finance route. The rendered Governance review scenario verifies the positive IT Security route and earlier due date priority.

## Evidence and interpretation

The review used the archived specification, plan, tasks, data model and API contract, the 004 and 006 increments, the decision log, README, constitution, logbook, source, tests and delivery configuration. Project report files were outside scope.

| Coverage | Meaning |
|---|---|
| **Covered** | Reviewed implementation plus direct tests or other named evidence supports the requirement. |
| **Covered with a superseding requirement** | The released 004 increment deliberately changes part of the original requirement. |
| **Partial** | Current behaviour covers part of the requirement or its interpretation remains open. |
| **Partial evidence** | Relevant implementation exists, with specific acceptance or test evidence still missing. |
| **Documented / outside scope** | A decision or source records the prototype boundary. |

## Specification consistency findings

The original C-series register is retained here. The matrices below record the new behaviour and evidence findings. P1 denotes an open policy decision. P2 denotes evidence or scope follow-up.

### Task-status overview

| ✅ Resolved items | 🔴 Owner decisions required (P1) | 🟠 Follow-up / scope work (P2) | Total tracked items |
|---:|---:|---:|---:|
| 9 | 0 | 3 | 12 |

The icons are a visual status key: **✅ Resolved** means the stated remediation or documented decision has been verified; **🔴 Owner decision required** means implementation would set policy or product scope; **🟠 Follow-up / scope work** means the evidence gap or prototype variance still needs a documented resolution.

### Resolved tasks ✅

| Status | Task | Resolved requirement or inconsistency | Delivered resolution | Verification evidence |
|---|---|---|---|---|
| ✅ | C-01 | The documented case-overview API was missing. | Implemented `GET /api/v1/cases` through `CaseQueryService.GetSummariesAsync`, returning the documented `CaseSummary` shape. | `CaseOverviewEndpointTests.Get_returns_case_summaries_matching_the_documented_contract` passed. |
| ✅ | C-02 | The initial lifecycle specification required an information-request path. | Added Architect and Specialist information requests, Applicant resumption, history events, queue handling, API routes, and demo UI controls. A specialist-requested task becomes `WaitingForInformation` and is reopened when information is supplied. | AC-06 is specified; `CaseLifecycleEndpointTests` covers both paths; domain tests cover the transition and task guard. |
| ✅ | C-03 | The case lifecycle had no specified closure path. | Added the demo Administrator closure workflow, API route, UI control, history event, FR-015, and AC-07. | `CaseLifecycleEndpointTests.Ready_to_close_case_can_be_closed_through_the_demo_workflow` passed. |
| ✅ | C-04 | General comments were a confirmed retained-data need but had no MVP implementation or explicit exclusion. | The owner deferred general case/task comments from the MVP in D-12. The existing optional `ScreeningAnswer.Comment` remains answer-specific context, not a comment facility. | D-12, archived MVP out-of-scope boundary, data-model clarification, T-023, README, and logbook agree. |
| ✅ | C-06 | The application-shell boundary requirement was not met globally. | Moved the prototype boundary to `MainLayout` as the single app-wide notice and removed redundant page-level copies. | The original rendered-route tests verified the notice. D-16 later replaced the shared banner requirement with the compact Prototype label. |
| ✅ | C-07 | Requirement-to-implementation-to-test traceability was not centralised. | Created this canonical matrix and added the deterministic `005` gate for declared structural relationships. | The matrices map requirements to evidence; `tools/verify_spec_consistency.py` checks declared files, headings, identifiers, and references. |
| ✅ | C-09 | SQL Server was stated as a target while the implementation was SQLite-specific. | The owner declared SQLite the course prototype's sole supported persistence provider in D-13. No SQL Server portability claim remains. | D-13, archived MVP NFR/plan, T-023, README, and logbook agree. |
| ✅ | C-10 | `WaitingForInformation` existed as an unused enum/API state. | Made the status a reachable workflow state through the Specialist information-request flow. | Specialist information-request integration test passed. |
| ✅ | C-11 | Record the policy for the observed 80% Sonar new-code condition. | D-17 adopts the existing Sonar way gate as the manual feature-merge criterion. | SA-T07 records scope, small-change handling, and response to a failed gate. |

### Open policy and follow-up items

| Status | Task | Priority | Gap, orphan, or contradiction | Evidence | Required next action |
|---|---|---|---|---|---|
| 🟠 Future scope | C-05 | P2 | **Broader stakeholder need:** 004 delivers demo coordination and leaves the full operating model for a later increment. | Decision-log R-07 requires IT administration and departmental super-user task management. The demo Admin workspace supports manual coordination visibility and case closure. Real configuration, assignment, and departmental super-user workflows remain open. | 004 explicitly limits the exam MVP to demo coordination and closure. Confirm the full R-07 operating model before any production increment. |
| 🟠 Scope decision | C-08 | P2 | **Broader stakeholder need:** 004 defines seeded rules as the exam MVP boundary. | Decision-log R-03 says configurable dialogue tree; D-03, MVP plan decision 3, and code use EF seed configuration without an admin workflow. The real dialogue tree was not supplied. | Determine ownership and configuration requirements if the project proceeds beyond the exam MVP. |
| 🟠 External triage | C-12 | P2 | **Missing evidence:** the passing follow-up SonarCloud result reports two new issues, but their item-level details were unavailable through the unauthenticated non-main-branch API and the check emitted no annotations. | SonarCloud's passing result for `48d495e` reports “2 New issues”, 0 security hotspots, 83.5% coverage, and 0.0% duplication. The public issue API rejects non-main branch access without organization authorization. | A project owner with SonarCloud access must triage each issue as fixed, accepted with rationale, or follow-up work and record the result. Do not represent this run as zero-new-issue evidence. |

## Original MVP requirement and coverage matrix

Sources: [spec](archive/mvp/spec.md), [plan](archive/mvp/plan.md), [checked tasks](archive/mvp/tasks.md), [data model](archive/mvp/data-model.md), and [initial API contract](archive/mvp/contracts/openapi.yaml). Plan references name the original sections or numbered decisions. All 23 task checkboxes are complete. The matrix records what those tasks and the current evidence establish. IDs retain the archived spelling, including FR-013 through FR-015.

| Requirement | Original plan and completed tasks | Released implementation and evidence | Coverage |
|---|---|---|---|
| FR-01 — create a Draft and validate submission | Architecture, API contract, Test plan submission flow. T-001, T-005, T-006, T-014. | `NewCase.razor` holds an unsaved form. `CaseSubmissionService` validates initials, system name and purpose, creates a domain Draft and immediately submits it before saving. `CaseSubmissionEndpointTests` covers valid input and validation problems. `CaseLifecyclePageWorkflowTests` verifies form errors and navigation after saving. | **Covered under D-15.** Draft is a transient domain state. The MVP persists the case at submission and supports viewing it. Draft persistence, editing submitted intake and reopening cases are outside scope. |
| FR-02 — unique case number and Submitted status | Implementation decisions 1, 5 and 6, Test plan submission flow. T-003, T-004, T-005, T-006, T-014. | `GuidCaseNumberGenerator` supplies the `VK-YYYY-…` number and `ProcurementDbContext` defines a unique index. The submission endpoint test checks format, status and one stored history event. | **Covered.** The unique constraint is code/schema evidence. A forced duplicate or concurrent numbering test was not found. |
| FR-03 — persist supplied optional intake values | Architecture, project layout and API contract. T-004, T-005, T-006. Alignment MA-T07–08 add intake evidence. | `CreateProcurementCaseCommand`, `ProcurementCase`, EF, and `CaseQueryService` carry all five values. `CaseSubmissionEndpointTests` posts all five populated values together and asserts each on a separate case-detail GET backed by SQLite. A rendered-form test asserts saved budget. Separate route tests verify omitted and blank values render as `Not provided`. | **Covered for supplied and absent values.** |
| FR-04 — start, save and finish seeded screening | Decisions 3 and 6, Test plan screening flow. T-004, T-007, T-009, T-014. | `ArchitectScreening.razor`, `ScreeningWorkflowService` and `ScreeningSession`. The start/save/complete endpoint test checks persisted answers. Domain tests cover answer updates and required questions. | **Covered.** |
| FR-05 — one role task for each matching rule | Decisions 2 and 3, Test plan seeded routes and duplicate prevention. T-004, T-007, T-008, T-009. | `PrototypeScreeningConfiguration`, `ScreeningTaskPlanner` and the unique EF index on `(CaseId, RuleKey)`. Planner and endpoint tests cover GDPR, Procurement and repeated completion. The rendered lifecycle test exercises IT Security. The Finance endpoint test verifies that the budget answer alone creates one Finance task with its required checklist and makes Finance responsible in Governance review. | **Covered for the four seeded routes.** |
| FR-06 — move to Governance review or Ready to close after screening | Decisions 2 and 3, Test plan routing. T-003, T-007, T-008. | `ProcurementCase.CompleteScreening` and `WorkflowStateMachine` advance matched cases to Governance review. Domain and API tests verify the unmatched outcome, and lifecycle tests reject closing it. | **Covered with a superseding requirement.** MA-05 changes the unmatched outcome to Manual coordination required, with Admin responsible. |
| FR-07 — role-owner open queue | Decision 4, Architecture and API contract. T-010, T-011, T-018. | `EfTaskWorkflowStore` and `TaskWorkflowService` filter by role and open status. `SpecialistQueue.razor` selects the demo persona. `TaskWorkflowEndpointTests` checks the GDPR and Procurement queues and completed-task removal. | **Covered for demo roles.** |
| FR-08 — block completion until required checklist is complete | Test plan incomplete-checklist guard. T-010, T-011, T-014. | `GovernanceTask.Complete` guards completion. Domain and task API tests exercise rejection and successful completion. The queue page renders the checklist and error text. | **Covered.** |
| FR-09 — Ready to close after the last required task | Test plan last-required-task transition. T-003, T-008, T-010, T-014. These task entries trace the shared workflow without explicitly naming FR-09 beyond T-003. | `TaskWorkflowService.CompleteAsync` and `ProcurementCase.MarkReadyToClose`. The task integration test completes both routed tasks and checks Ready to close and `AllRequiredTasksCompleted`. | **Covered for seeded tasks.** The plan names a unit test for this transition. The verified assertion is at integration level. |
| FR-10 — status, responsibility, open tasks, due dates, screening and history on one view | Architecture and Test plan for case detail. T-012, T-014, T-015. Alignment MA-T11 and MA-T14 add responsibility/transparency evidence. | `CaseQueryService` orders open tasks by due date and `CaseDetail.razor` shows their details, screening responses and history. Answer context stays off the case-detail page. The task API test verifies DTO status, responsibility, count, dates and history. Feature 006 records the browser flow. The lifecycle page test verifies the rendered status, count, due-date text, earlier IT Security responsibility, screening summary, history and omission of answer context. | **Covered for the demo case view.** |
| FR-11 — submission, screening completion and status history | Domain architecture and Test plan submission/screening/lifecycle. T-003, T-005, T-007, T-012, T-022. | `ProcurementCase` writes history on transitions. Submission, screening, task and lifecycle tests assert events including `CaseSubmitted`, `ScreeningCompleted`, `AllRequiredTasksCompleted`, `InformationReceived` and `CaseClosed`. | **Covered by source and representative tests.** Assertions do not enumerate every legal transition. |
| FR-12 — document metadata | Architecture and archived data model. T-013 contains the explicit delivery check. | `CaseDetail.razor`, `DocumentReferenceService`, `EfDocumentReferenceStore` and `DocumentReferenceServiceTests` cover entry, validation and metadata persist/readback. | **Covered.** Binary upload is out of scope. The original plan has no dedicated document-reference test item. |
| FR-013 — return to overview | UI architecture and project layout. T-016, T-017 and queue-navigation follow-up T-018. | `CaseDetail.razor` and `SpecialistQueue.razor` link to `/cases`. `CaseNavigationPageTests` checks the links and case overview. | **Covered.** The original plan has no dedicated navigation test item. |
| FR-014 — request information and resume the right workflow | Test plan Architect and Specialist request/resume coverage. T-022. | `ScreeningWorkflowService`, `TaskWorkflowService`, `CaseWorkflowService` and their UI/API entry points. `CaseLifecycleEndpointTests` and page-handler tests exercise both return paths and specialist-queue removal and restoration. | **Covered for the demo workflow.** |
| FR-015 — demo Admin closure and history | Test plan Ready to close → Closed. T-022, followed by MA-T10–13 for unmatched-case protection and Admin entry. | `CaseWorkflowService`, `CaseEndpoints`, `CaseDetail.razor` and `ProcurementCase`. Lifecycle tests cover closure and history, early rejection and rejection from manual coordination. | **Covered for the demo workflow.** |

### Original acceptance scenarios

| Scenario | Completed task trace | Evidence and result |
|---|---|---|
| AC-01 — validated submission | T-005, T-006, T-014 | **Covered.** Submission API and form tests cover field feedback, persisted Submitted state, case number and submission history. |
| AC-02 — saved screening and idempotent routing | T-007–09, T-014 | **Covered.** Start/save/complete endpoint tests cover Screening, saved answers, one GDPR and one Procurement task, and retry. See FR-05 for separate IT Security and Finance evidence. |
| AC-03 — role queue and checklist guard | T-010–12, T-014 | **Covered.** Task API and domain evidence cover scoped queues, due dates, checklist rejection and work remaining until the second routed task completes. |
| AC-04 — transparent case detail | T-012, T-014–15 | **Covered.** The Governance review page test checks visible case progress and verifies that screening-answer context is absent from case detail. |
| AC-05 — Back to overview | T-016–18 | **Covered.** Rendered detail and overview route tests check the destination. |
| AC-06 — information requests | T-022 | **Covered.** API and page-handler tests cover Applicant responsibility, resuming saved screening and restoring the paused specialist task. |
| AC-07 — closure | T-022 | **Covered.** API and page-handler tests verify Closed and CaseClosed. The alignment adds the manual-coordination rejection case. |

### Original scope, non-functional requirements, and supporting tasks

| Requirement area | Plan and completed task trace | Evidence and coverage |
|---|---|---|
| Synthetic acquisition prototype and eight demo personas | Architecture, decision 4. T-011–12, T-015. MA-T02 and MA-T12–13 extend the demo boundaries. | **Covered in the demo scope.** `SpecialistQueue.razor` lists all eight personas. `MainLayout.razor` explains their role. Legal is selectable and has no seeded routing rule. |
| Four seeded screening rules and provisional workflow | Decisions 2–4, Test plan. T-003–04, T-007–10, T-022. | **Covered in source.** EF seed rows map personal data → GDPR/DPIA, sensitive data → IT Security, supplier → Procurement, and threshold → Finance. See FR-05 for test depth and FR-06 for the changed state model. Information and resume paths are reachable. Automatic reminders remain outside scope. |
| Blazor, ASP.NET Core Web API, EF Core, SQLite and xUnit | Architecture, project layout, decisions 6–7. T-001–04, T-014–15, T-021, T-023. | **Covered.** Solution, migrations, runtime registration and suites match the stack. D-13 and T-023 specify SQLite as the sole supported prototype provider. InMemory is a test dependency. |
| Server and form validation | API contract, decision 5, Test plan. T-005–07, T-010, T-013–14. | **Covered for reviewed forms.** Submission, screening, checklist and document-reference code enforce the constraints in server services. The API returns problem details for invalid submission. |
| Synthetic seed data and secrets outside source control | Decision 3. T-002, T-004, T-015 provide indirect setup/seed evidence. | **Covered by reviewed configuration and seed source.** CI references the secret through GitHub configuration. This review did not scan Git history for secrets or verify all stored data. |
| Shared prototype limitations | Architecture. T-011 and T-015 provide baseline evidence. MA-T18 records the current shell presentation. | **Covered under D-16.** The header identifies the prototype, and the relevant pages explain demo personas and seeded rules. |
| Labels and text equivalents for status | Blazor architecture. T-006, T-009, T-011–12, T-015 provide UI evidence; MA-T14 and VF-T09 record verification. | **Partial evidence.** Reviewed forms have labels and display statuses in text. The 006 keyboard, contrast and responsive checks are historical and sampled. No exhaustive accessibility audit was run. |
| Docker startup tests and SQLite retained on restart | Delivery → Container workflow. T-015 is the broad verification task. | **Covered in configuration.** `Dockerfile` gates publish on a tested stage. `scripts/container-start.sh` runs tests before web startup and `docker-compose.yml` mounts the named `procurement-data` volume. PR #42 verified the final image. A Compose stop/start persistence check was not rerun. |
| CI for pushes and pull requests | Delivery → Continuous integration. T-002, T-014–15 are general setup and verification tasks. | **Covered.** `ci.yml` runs on pushes, pull requests and manual dispatch, restores, builds Release, tests and builds the runtime image. Both build jobs passed on PR #42. |
| Branch flow and retention | Delivery → Branch strategy and Autonomy boundary. T-019–20. | **Covered as documented policy.** Constitution, README and AGENTS agree. PR #41 integrated the feature into `develop` and PR #42 released it. GitHub ruleset settings were outside this review. |
| Initial API and case overview | API contract and Test plan. T-005, T-014, T-021–22. | **Covered for reviewed routes.** `CaseOverviewEndpointTests` verifies `GET /api/v1/cases`. The archived status schema remains historical. It omits the additive live `ManualCoordinationRequired` value documented by 004. |
| Deferred scope and answer context | Decision 7, archived out-of-scope list and D-12. T-013, T-023. | **Documented.** Answer-specific context persists. General comments, file contents, real identity and integrations are outside the course MVP. |

## MVP alignment coverage (004)

Sources: [alignment specification](archive/004-mvp-alignment/spec.md), [plan](archive/004-mvp-alignment/plan.md), and [tasks](archive/004-mvp-alignment/tasks.md). PR #28 integrated the original 14 tasks and PR #31 released them. MA-09 adds the subsequent partial-screening save correction. The original plan's intake-file reference to `Home.razor` describes its historical location. Feature 006 moved intake to `NewCase.razor` at `/cases/new`.

| Requirement / acceptance | Alignment plan and completed tasks | Implementation and verification evidence | Coverage |
|---|---|---|---|
| MA-01 / MAC-01 — shared prototype boundary | Approach 1 and 8. Original delivery MA-T01–04 and MA-T14, updated by MA-T18. | Seven rendered routes, including error and not-found pages, assert the Prototype header label and absence of the separate banner. | **Covered under D-16.** |
| MA-02 / MAC-02 — valid initials and incomplete intake | Approach 3, 4 and 8. MA-T05–07, MA-T14. | `NewCase.razor` declares native initials validation. `CaseSubmissionService` enforces required fields and the server initials policy. API tests cover missing, invalid and valid values including Danish letters. Rendered-page tests verify guidance, and the form test exercises validation and save. | **Covered for the tested inputs.** |
| MA-03 / MAC-03 — show every absent optional value | Approach 4 and 8. MA-T05, MA-T07–08, MA-T14. | `CaseDetail.razor` renders all five fields. Rendered tests check `Not provided` on omitted and blank values. The budget value also has a rendered positive assertion. | **Covered for absence display.** FR-03 verifies persistence and readback for all five supplied values. |
| MA-04 / MAC-04 — visibly seeded demo configuration | Approach 2, 5 and 8. MA-T05, MA-T09, MA-T14. | EF seeds the configuration. The rendered screening test verifies the prototype wording. Planner and screening endpoint tests verify deterministic example routing and retries. | **Covered for the delivered seed boundary.** |
| MA-05 / MAC-05 — unmatched screening routes to Admin | Approach 6 and 8, Risks and safeguards. MA-T05, MA-T10–11, MA-T14. | The case becomes `ManualCoordinationRequired` with Admin responsible, zero tasks and one screening-complete event. Tests exercise persistence, retry and blocked closure. Case detail explains the outcome, and Admin lists the case. The plan documents the additive status and no reclassification of older records. | **Covered.** Supersedes the unmatched branch of FR-06. |
| MA-06 / MAC-06 — English Admin entry | Approach 7 and 8. MA-T05, MA-T12–14. | `MainLayout` links to `/admin`. Rendered tests verify the demo workspace and case links, including populated queues. The logbook records the manual browser path. | **Covered for demo navigation.** |
| MA-07 / MAC-07 — case transparency | Approach 2, 6 and 8. MA-T05, MA-T11, MA-T14. | Rendered case-detail assertions cover Submitted, Screening, Governance review, Waiting for information, Manual coordination required, Ready to close and Closed. Draft is transient under D-15. Closed shows that no further action is required. | **Covered for the represented states.** |
| MA-08 — evidence for each change | Approach 8. MA-T05, MA-T07–08, MA-T11, MA-T13–14. | Domain, API, rendered-route and page-handler suites passed again. The logbook records the original browser checks and Release runs. | **Covered.** Rendered evidence spans all seven user-visible states. FR-03 adds the supplied-value readback for all five optional fields. |
| MA-09 / MAC-08 — save and resume partial screening | Partial screening save steps 1–4. MA-T15–17. | `CaseLifecyclePageWorkflowTests` invokes the rendered form's submit handler, checks action feedback, and reads the saved answer and context through the SQLite-backed API. A Chrome flow verifies reload, the completion guard, and one GDPR task after completion. | **Covered for the demo Architect workflow.** Extends FR-04 and AC-02. |

Alignment preserves the stated prototype boundaries. UI text and the stakeholder decision log keep demo rules and statuses tied to the course implementation. The logo remains limited to Development loopback by feature 006, with rendered coverage. The no-match delta has focused tests and a documented API effect. A replacement live OpenAPI contract was outside this audit.

## Historical requirements traceability

These are potential links based on overlap in behaviour between the September 2026 [historical excerpt](archive/mvp/historical-requirements.md), the [original MVP](archive/mvp/spec.md), [004 alignment](archive/004-mvp-alignment/spec.md), and [006 frontend](archive/006-vejle-frontend/spec.md). They use the implementation evidence already recorded in this analysis. The links are non-normative and serve as historical context. Spaced identifiers such as `AC 01` belong to the excerpt. Hyphenated identifiers such as `AC-01` belong to the MVP. Similar numbering is coincidental.

| Historical story and selected criteria | Potential MVP links | Treatment and evidence |
|---|---|---|
| [US 01](archive/mvp/historical-requirements.md#us-01-create-a-procurement-case) · [AC 01](archive/mvp/historical-requirements.md#ac-01-form-validation) | FR-01, AC-01, MA-02 / MAC-02, VF-02 / VFA-02 | **Refined.** Intake requires initials, system name and purpose. FR-01 and AC-01 define rejection and field feedback. MA-02 adds initials-format rules. D-15 clarifies that Draft is transient, and 006 moves the form to a dedicated route. The historical criterion's broad wording maps here to intake validation. |
| US 01 · [AC 02](archive/mvp/historical-requirements.md#ac-02-case-creation) | FR-01, FR-02, AC-01, VF-02 / VFA-02 | **Carried forward.** A valid intake creates one persisted Submitted case with a unique number. The FR-02 coverage entry records the database uniqueness constraint and the limits of the test evidence. |
| [US 02](archive/mvp/historical-requirements.md#us-02-follow-case-status) | FR-10, AC-04, MA-05 / MAC-05, MA-07 / MAC-07 | **Carried forward for the demo.** Case detail shows status and the next responsible role. The alignment makes the unmatched-screening outcome visible and explains when information or manual coordination is required. |
| [US 03](archive/mvp/historical-requirements.md#us-03-perform-technical-screening) · [AC 03](archive/mvp/historical-requirements.md#ac-03-persistence-of-screening-answers) | FR-04, AC-02, MA-04 / MAC-04, MA-09 / MAC-08 | **Refined.** The Architect uses seeded technical questions. Answers persist for the case through its screening session. MA-09 allows explicit save and resume before every required question has been answered. |
| [US 04](archive/mvp/historical-requirements.md#us-04-configure-the-dialogue-tree) | FR-04, FR-05, MA-04 / MAC-04, C-08, D-03 | **Excluded as an administrator capability.** Data-seeded demo questions and rules support screening and routing. Administrator maintenance of the dialogue tree and a configuration-management UI are outside the exam MVP. The demo Admin entry under MA-06 serves coordination and closure. |
| [US 05](archive/mvp/historical-requirements.md#us-05-create-governance-tasks) · [AC 04](archive/mvp/historical-requirements.md#ac-04-automatic-task-creation) | FR-05, FR-06, AC-02, MA-04 / MAC-04, MA-05 / MAC-05 | **Carried forward for matching seeded rules.** Screening completion creates one task per matching rule, including on retry without duplicates. **Modified adjacent workflow.** MA-05 supersedes the no-match branch of FR-06. An unmatched case now goes to Admin for manual coordination with zero routed tasks. |
| [US 06](archive/mvp/historical-requirements.md#us-06-view-the-task-queue) · [AC 05](archive/mvp/historical-requirements.md#ac-05-role-based-task-queue) | FR-07, AC-03, MA-01 / MAC-01, VF-08 | **Partial.** The queue shows open tasks and deadlines for the selected demo role. Real identity and permission enforcement are outside the MVP, so the role filter covers the demo queue behaviour only. |
| [US 07](archive/mvp/historical-requirements.md#us-07-process-a-governance-task) · [AC 06](archive/mvp/historical-requirements.md#ac-06-mandatory-checklist) | FR-08, FR-09, FR-12, AC-03, R-04 | **Partial story, checklist criterion carried forward.** The completion guard requires all mandatory checklist items to be complete. FR-12 retains case-level document references. Task-scoped evidence attachments and binary upload are outside the delivered workflow. |
| [US 08](archive/mvp/historical-requirements.md#us-08-comment-on-a-case) | D-12, C-04, R-02, original MVP out-of-scope section | **Excluded.** D-12 defers general case and task comments. Optional context on an individual screening answer is the documented retained capability. |
| [US 09](archive/mvp/historical-requirements.md#us-09-view-all-cases) | FR-013, AC-05, C-01, VF-01 / VFA-01, VF-08 | **Carried forward as a demo overview.** The overview lists prototype cases and their statuses. FR-013 and AC-05 cover return navigation. C-01 supplies evidence for the overview API. Coordinator-specific permissions and reporting are outside the MVP. |
| US 02, US 09 · [AC 07](archive/mvp/historical-requirements.md#ac-07-visible-status) | FR-10, FR-013, AC-04, C-01, MA-07 / MAC-07, VF-08 | **Modified presentation.** The overview UI lists cases and their statuses. Its API summary includes open task count and next responsible role. Case detail presents the next responsible role, open task list and due dates under FR-10. The historical criterion combines that information in the overview. |
| [US 10](archive/mvp/historical-requirements.md#us-10-view-case-history) · [AC 08](archive/mvp/historical-requirements.md#ac-08-status-history) | FR-10, FR-11, FR-014, FR-015, AC-04, AC-06, AC-07 | **Carried forward.** Case detail exposes the timeline. The [MVP data model](archive/mvp/data-model.md) records previous status, new status and timestamp for transition events. FR-11 coverage cites representative lifecycle assertions. |

Decision and stakeholder-need identifiers in the table refer to the [requirements decision log](../docs/requirements-decision-log.md). C-series findings and supporting evidence are recorded in the consistency and coverage sections above.

## Confirmed business needs outside or only partly inside the MVP

| Confirmed/decision-log need | Actual treatment | Coverage status |
|---|---|---|
| R-01 structured intake | Implemented through FR-01 to FR-03. | **Covered** |
| R-02 retain cases, screening, tasks, statuses, comments, document information | Cases, screening answers (including answer-specific context), tasks, statuses, and document metadata are implemented. General case/task comments are explicitly deferred by D-12. | **Deferred by MVP boundary — C-04 resolved** |
| R-03 configurable dialogue tree | Four data-seeded demonstration questions/rules; no configuration management UI or owner workflow. | **Outside the exam MVP per MA-04 — C-08** |
| R-04 governance tasks with deadlines/checklists/evidence | Seed rules create deadline/checklist tasks; document reference is case-scoped metadata, not task-scoped evidence. | **Partial** |
| R-05 applicant/specialist/coordinator transparency | Case detail, role queue, and case overview implement the demonstration flow. There is no real identity/permission model. | **Covered for demo; deferred for real users** |
| R-06 initials important; other intake data optional initially | D-02 and FR-01 to FR-03 implement this decision. | **Covered** |
| R-07 administrator/super-user capability | Demo Admin lists coordination and closure cases. Real IT administration and departmental super-user capabilities are outside 004. | **Partial — C-05** |
| R-08 statuses not fixed | The provisional model is labelled as a prototype. 004 adds the manual-coordination state. D-15 clarifies the transient Draft state. MA-07 verifies the Closed outcome and other visible states. | **Covered as a prototype assumption** |
| R-09 required technology stack | Blazor, ASP.NET Core Web API, EF Core, SQLite and xUnit are all present. D-13 records SQLite support for the course prototype. | **Covered** |
| AFA/DPIA conditions | A demo DPIA checklist item exists. AFA remains an open question without a workflow trigger. | **Partial / assumption** |

## Static and dynamic analysis coverage

### Static analysis (`specs/changes/002-static-analysis`)

| Requirement group | Observed implementation/evidence | Status |
|---|---|---|
| SA-01 to SA-03 — coverage and scanner ordering/configuration | `coverlet.runsettings` creates OpenCover reports; CI installs SonarScanner, begins analysis before Release build, runs full tests with coverage, and uploads after tests. PR #20's follow-up analysis passed at 83.5% new-code coverage. Release PR #42 also passed SonarQube Cloud. | **Covered in configuration and recorded runs** |
| SA-04 and SA-07 — secret and visible failure handling | CI supplies `SONAR_TOKEN` through a GitHub secret environment variable; normal workflow step failure stops the job. No token value is in the reviewed repository. | **Covered in configuration** |
| SA-05, SA-06, SA-08, SA-10 to SA-13 — external result, baseline, and triage | Baseline/triage records and checked tasks exist. PR #20 initially failed at 63.0% coverage; follow-up `48d495e` passed the gate at 83.5%, but reports two new issues without available item-level triage evidence. | **Gate passed; issue triage pending — C-12** |
| SA-09 — cross-document consistency | D-17 records the existing Sonar way gate and its 80% new-code condition for manual feature-merge review. | **Covered — C-11** |
| SA-14 — cover a changed application path rather than lower a threshold | `NonRelationalStartupTests` exercises the non-relational `EnsureCreatedAsync` startup path. | **Covered in source and full-suite run** |
| SA-T07 — repository-specific quality threshold | D-17 records new-code scope, existing Sonar small-change handling, and the feature-merge procedure. | **Complete — C-11** |
| SA-T15 — live Dependabot updates | [NuGet run](https://github.com/mitanuriel/anskaffelsesplatform/actions/runs/46470541062) and [GitHub Actions run](https://github.com/mitanuriel/anskaffelsesplatform/actions/runs/46470541496) succeeded against `develop`. PRs #37–#40 targeted `develop`; [PR #41](https://github.com/mitanuriel/anskaffelsesplatform/pull/41) consolidated the checked updates. | **Covered by live job and PR evidence.** |

### Dynamic analysis (`specs/changes/003-dynamic-analysis`)

| Requirement group | Observed implementation/evidence | Status |
|---|---|---|
| DA-01 to DA-12 | `.github/workflows/dast.yml` is separate from CI and uses an official pinned ZAP image, an internal dedicated Docker network, a fresh unmounted SQLite database, a workflow-generated self-signed HTTPS target, a bounded readiness check, 14-day redacted reports, and unconditional cleanup. It has `contents: read` only and no GitHub secret. PR #26 run `45656422735` completed all DAST stages successfully, and the downloaded artifact passed the sensitive-marker check. | **Delivered and remotely verified; informational alert follow-up remains** |
| DA-T01 to DA-T06 | Specification, approval, local target/failure-path evidence, remote workflow evidence, alert triage, and cross-document review are recorded. | **Covered** |
| DA-F01–F03, DA-F05–F06 | [PR #47 passive run](https://github.com/mitanuriel/anskaffelsesplatform/actions/runs/46735573953) verifies the response-header fixes. The form-handler signal remains informational with its disposition and encoding evidence recorded in [the triage ledger](changes/003-dynamic-analysis/zap-triage.md). | **Verified and dispositioned.** |
| DA-F04, DA-T07–T08 | D-18 defers the antiforgery-cookie finding, real login and session design beyond the exam. Blocking policy and broader scanning remain deferred. | **Open future scope.** |

No contradiction was found between the dynamic-analysis specification and the implementation. It is remotely verified as a passive baseline, and it must not be described as a severity-based merge policy or as active/authenticated/production scanning.

### Continuous specification consistency (`specs/archive/005-continuous-spec-consistency`)

| Requirement group | Observed implementation/evidence | Status |
|---|---|---|
| SC-01 to SC-04 — structural consistency gate | `specs/consistency-contract.json` declares both active and completed numbered increments in their current locations; the standard-library checker validates required files, headings, identifiers, safe declared references, and task requirement IDs. Its 14-test suite covers normal and malformed-contract paths; CI runs it before restore and supplies a standard-library generic coverage report for the checker and fixtures to the existing analysis. PR #25 commit `235f0f9` passed both build/test/container jobs and SonarCloud at 98.4% new-code coverage. | **Covered — remote gate verified** |

The gate does not infer semantic contradictions, municipal policy, or requirement sufficiency. Those remain human-reviewed in this document and the decision log.

## Orphans and missing evidence

| Orphan | Effect |
|---|---|
| Administrator/departmental super-user operating model | The broader operating model lacks a specification and acceptance scenarios. The demo Admin path is covered in the 004 matrix. |
| AFA meaning/trigger | Still an open decision; no model/rule/test maps it. |

## Verification record for this review

| Check | Result |
|---|---|
| Released GitHub revisions | **PASS.** `main` at `650fb0e` is the PR #42 merge of `develop` at `502646d`. Their tree diff is empty. |
| Release build and full .NET suite | **PASS.** `dotnet test VejleProcurement.sln --no-restore -c Release -m:1 --disable-build-servers -p:UseSharedCompilation=false -v:minimal` built the clean released tree and passed 11 domain and 50 integration tests. |
| GitHub release checks | **PASS.** Both build/test/container jobs, SonarQube Cloud, passive OWASP ZAP and CodeRabbit passed on [PR #42](https://github.com/mitanuriel/anskaffelsesplatform/pull/42). |
| FR-01 and MA-07 follow-up | **PASS.** The same Release command passed 11 domain and 50 integration tests with the expanded state assertions. The checker and all 14 checker tests also passed. |
| Structural checker and checker tests | **PASS.** `python3 tools/verify_spec_consistency.py --root .` and `python3 -m unittest tools/tests/test_verify_spec_consistency.py` passed (14 tests). |
| Traceability and Markdown review | **PASS.** All 15 FRs, 7 ACs, 8 MAs and 7 MACs mapped. All 23 original and 14 alignment task IDs appear in the trace and were checked in their respective task files. Local links and whitespace verified. |
| Manual browser, Compose restart and exhaustive accessibility | **NOT RUN.** The review uses prior browser evidence from feature 006 and release CI image evidence. |
| Project reports | **NOT USED.** Outside scope. |
