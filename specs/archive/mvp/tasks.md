# Implementation tasks

Tasks are ordered by dependency. Do not start a later task until its stated check passes.

## Foundation

- [x] T-001 Create the .NET solution and four source projects described in `plan.md`. Check: `dotnet build` passes. (FR-01)
- [x] T-002 Add formatting, test commands, `.gitignore`, and a short setup guide. Check: a fresh clone has deterministic commands. (Constitution 5)
- [x] T-003 Create domain enums/entities and legal state-transition service. Check: invalid transitions are rejected by xUnit. (FR-02, FR-06, FR-09)
- [x] T-004 Add EF Core SQLite context, configuration, migration, and seed data. Check: a new database contains questions and rules. (FR-03, FR-04)

## Vertical slice

- [x] T-005 Implement `POST /api/v1/cases` and submission application service. Check: AC-01 integration test passes. (FR-01 to FR-03, FR-11)
- [x] T-006 Build the Applicant submission page and case confirmation/detail route. Check: browser form shows field errors and case number. (AC-01)
- [x] T-007 Implement screen-start, answer-save, and screen-complete commands. Check: answers persist. (FR-04)
- [x] T-008 Implement tested routing service and task/checklist creation. Check: AC-02 unit tests pass. (FR-05, FR-06)
- [x] T-009 Build Architect screening page. Check: selected answers produce expected task summary. (AC-02)
- [x] T-010 Implement role queue query and task-completion guard. Check: AC-03 unit test passes. (FR-07, FR-08)
- [x] T-011 Build specialist queue/task page and visible demo-persona switch. Check: wrong-role task is not shown. (AC-03)
- [x] T-012 Build case detail: status, next role, tasks, screening summary, history. Check: AC-04 manual check passes. (FR-10, FR-11)

## Finish and evidence

- [x] T-013 Add document-reference metadata only if T-001 to T-012 pass. Check: reference persists and displays. (FR-12)
- [x] T-014 Add API error responses and the core integration test. Check: invalid command returns problem details; happy path passes. (NFR)
- [x] T-015 Run build, tests, and manual demo script; record results and known limits in README. Check: evidence is reproducible. (Constitution 5)

## Specification updates

- [x] T-016 Implement a case overview route and a case-detail "Back to overview" navigation link. Check: AC-05 navigation target is available. (FR-013, AC-05)
- [x] T-017 Add rendered-route integration coverage for the overview and return navigation. Check: AC-05 tests pass. (FR-013, AC-05)
- [x] T-018 Add a specialist-task-queue return link to the case overview. Check: `/tasks` navigation route test passes. (Navigation follow-up)
- [x] T-019 Define the feature-branch lifecycle: after verified merge into `develop`, remove eligible remote and local feature refs; preserve `main`, `develop`, unmerged feature branches, and any owner-retained branch. Check: the specification, plan, constitution, AGENTS.md, and README agree. (Constitution 8, 9, 10)
- [x] T-020 Make permanent branch protection explicit: `main` and `develop` are never deletable locally or remotely, without exception or owner override; only an eligible merged `feature/*` branch may be removed after the documented checks. Check: the specification, plan, constitution, AGENTS.md, README, and logbook use the same absolute rule. (Constitution 10)
- [x] T-021 Align the case-list API contract by implementing and integration-testing `GET /api/v1/cases`. Check: the documented OpenAPI response is returned for submitted cases. (NFR, API contract)
- [x] T-022 Implement and test the documented Waiting for information and Closed lifecycle paths. Check: AC-06 and AC-07 pass through UI/API-facing application workflows without changing the seeded municipal-rule assumptions. (FR-014, FR-015, AC-06, AC-07)
- [x] T-023 Record the owner-approved MVP boundaries for C-04 and C-09: defer general case/task comments while retaining screening-answer context, and support SQLite only. Check: the decision log, MVP specification, plan, data model, README, logbook, and consistency analysis agree. (C-04, C-09)
