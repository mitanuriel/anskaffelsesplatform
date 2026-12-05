# Feature specification - acquisition workflow MVP

**Completed baseline.** This record preserves the original MVP requirements. [004 MVP alignment](../004-mvp-alignment/spec.md) records the later no-match workflow and Admin entry. [006 English frontend](../006-vejle-frontend/spec.md) records the updated routes and presentation.

The [historical requirements excerpt](historical-requirements.md) provides non-normative context. The [traceability review](../../consistency-analysis.md#historical-requirements-traceability) records potential links to this baseline and later MVP changes.

## Scope

Deliver a synthetic-data prototype for the lifecycle of one IT acquisition. The application has eight selectable demo personas: Applicant, Architect, GDPR, IT Security, Legal, Finance, Procurement, and Administrator. The selector only demonstrates views; it is not authentication.

## Domain vocabulary

- **Case**: an acquisition request with a case number and lifecycle status.
- **Screening**: architect answers to a configured set of technical questions.
- **Routing rule**: a deterministic mapping from a screening answer to one governance role and checklist.
- **Governance task**: role-owned work with a status, due date, checklist, and optional evidence reference.
- **Screening-answer context**: optional explanatory text attached to one screening answer. It is not a general case or task comment.
- **Next responsible role**: the role with the earliest open required task; Architect while a submitted case is awaiting screening.

## Functional requirements

| ID | Requirement |
| --- | --- |
| FR-01 | The system shall allow an Applicant to create a Draft case and submit it only when applicant initials, system name, and purpose are present. |
| FR-02 | The system shall allocate a unique, human-readable case number when a case is submitted and set its status to Submitted. |
| FR-03 | The system shall persist optional department/location, supplier, data categories, budget, and timeline where provided. |
| FR-04 | The system shall let an Architect open a Submitted case, complete the seeded screening questions, save answers, and finish screening. |
| FR-05 | On first successful completion of screening, the system shall evaluate the seeded rules and create each matching role task exactly once. |
| FR-06 | The system shall set the case to Governance review when at least one governance task is open after screening. If no rule matches, it shall set the case to Ready to close. |
| FR-07 | The system shall show a role task queue that contains open tasks owned by the selected specialist role and no tasks of other roles. |
| FR-08 | The system shall prevent a specialist from completing a task until every required checklist item is completed. |
| FR-09 | The system shall set a case to Ready to close when all of its required governance tasks are completed. |
| FR-10 | The system shall show the case status, next responsible role, open tasks, due dates, screening summary, and status history on one case-detail view. |
| FR-11 | The system shall record a history event whenever a case is submitted, screening is completed, or case status changes. |
| FR-12 | The system shall retain a document reference (display name, type, URL/identifier) when a user supplies it; it shall not upload file contents in this MVP. |
| FR-013 | Users must be able to return from a case details page to the case overview. |
| FR-014 | The system shall let an Architect request missing information while a case is in Screening and let a Specialist request missing information while a governance task is open. It shall set the case to Waiting for information and, when the Applicant marks the information supplied, resume Screening or Governance review respectively. |
| FR-015 | The system shall let the demo Administrator close a case only when it is Ready to close and shall record the closing history event. |

## Prototype screening configuration

These are demonstration rules only. They must be data-driven/seeded so they can be replaced once the real dialog tree is available.

| Question | Answer that routes work | Created task |
| --- | --- | --- |
| Does the solution process personal data? | Yes | GDPR review, including a DPIA assessment checklist item |
| Does the solution process confidential or sensitive information? | Yes | IT Security review |
| Is an external supplier involved? | Yes | Procurement review |
| Does the expected cost exceed the demo threshold? | Yes | Finance review |

## State model

`Draft -> Submitted -> Screening -> Governance review -> Ready to close -> Closed`

`Waiting for information` is allowed only when an Architect or Specialist requests missing information. It returns to Screening or Governance review when information is supplied. The MVP does not implement reminder automation.

## Acceptance scenarios

### AC-01 Validated submission

Given an Applicant is creating a case, when initials are missing, then the case cannot be submitted and the initials field identifies the error.

Given initials, system name, and purpose are supplied, when the Applicant submits, then exactly one persistent case has a unique case number, Submitted status, and history event.

### AC-02 Saved screening and idempotent routing

Given an Architect opens a Submitted case, when screening starts, then the status becomes Screening.

Given the Architect answers Yes to personal data and external supplier, when screening is completed, then the answers persist and exactly one GDPR task and exactly one Procurement task exist.

When the same screening completion is retried, then no duplicate task is created.

### AC-03 Role queue and checklist guard

Given a GDPR task is open, when the GDPR persona views the task queue, then the task appears with role, due date, and checklist.

When the checklist's required item is incomplete and completion is requested, then the task remains open and a useful validation message is returned.

When all required items are complete and the task is completed, then the task status changes and the case detail reflects the remaining work.

### AC-04 Transparent case detail

Given a case has an open role-owned task, when the Applicant views the case, then they can see the current case status, open task count, next responsible role, due date, and history without seeing internal specialist-only notes.

### AC-05 Usability
Given I am viewing a case details page,
When I click the "Back to overview" button,
Then I am returned to the case overview.

### AC-06 Information request lifecycle

Given an Architect is screening a case, when the Architect requests missing information, then the case moves to Waiting for information and the Applicant is shown as next responsible.

When the Applicant marks the requested information as supplied, then the case returns to Screening and the saved screening session remains available.

Given a Specialist has an open governance task, when the Specialist requests missing information, then the task is no longer in the open role queue and the case moves to Waiting for information.

When the Applicant marks the requested information as supplied, then the case returns to Governance review and the waiting specialist task returns to the open role queue.

### AC-07 Case closure

Given a case is Ready to close, when the demo Administrator closes it, then its status becomes Closed and a CaseClosed history event is recorded.

## Non-functional requirements

- Use Blazor, ASP.NET Core Web API, EF Core, SQLite, and xUnit. SQLite is the sole supported persistence provider for this course prototype; SQL Server compatibility is not claimed.
- Validate commands on the server as well as in the form.
- Use synthetic seed data and no secrets in source control.
- Display prototype/demo limitations in the application shell.
- All important actions must have accessible labels and a text equivalent for status colour.
- The application must be runnable in Docker. The development container must run the full test suite before starting the web application, and its SQLite data must survive ordinary container restarts in a named volume.
- Every pushed commit and pull request must be verified by CI: restore dependencies, build the solution in Release mode, run the full xUnit suite, and build the production runtime image.
- Development must use the documented branch flow: `feature/<short-description>` branches start from `develop`, and the coding agent merges them into `develop` through a pull request only after CI passes. The project owner controls `develop`-to-`main` release pull requests and alone merges them. The coding agent may create or update one only when the owner explicitly delegates that identified release action in the current task; it must never merge it. `main` and `develop` are permanently undeletable both locally and remotely, with no exception or owner override. After a verified feature-to-`develop` merge, delete the remote feature branch and its local tracking copies only after confirming that it has no unpublished commits and no open or explicitly retained pull request. Retain active unmerged feature branches.

## Out of scope

Real authentication, authorization enforcement, general case/task comments or comment threads, file upload, email/calendar/ESDH/economy integration, notifications, configurable workflow designer, production retention policy, legal assessment, reporting, and deployment are outside this two-day MVP.

- Redesigning the entire navigation system.
- Changing unrelated UI components.
