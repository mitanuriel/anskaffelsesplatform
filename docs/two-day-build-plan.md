# Two-day build plan

Target: a reliable 10-14 hour vertical-slice demo, not a broad but untestable platform.

## Day 1 - prove the core workflow

| Time | Small task | Definition of done |
| --- | --- | --- |
| 0:00-0:45 | Freeze scope and assumptions | Constitution, spec, API contract, data model, and task list agree. |
| 0:45-1:30 | Create solution and test project | Blazor host, domain/application project, test project, format/build/test commands work. |
| 1:30-2:30 | Model persistence | SQLite schema and deterministic seed data exist; case and task data can be queried. |
| 2:30-4:00 | Implement submission vertical slice | Form validates, creates a case number, persists it, writes a history event, and shows a confirmation/detail view. |
| 4:00-5:30 | Implement screening and routing | Architect can answer seeded questions; completion invokes a tested rule service exactly once. |
| 5:30-7:00 | Implement role queue | Specialist sees only task(s) for selected demo role, can see checklist and deadline. |

## Day 2 - make the slice demonstrable and trustworthy

| Time | Small task | Definition of done |
| --- | --- | --- |
| 0:00-1:30 | Complete task and case status update | Required checklist completion changes task state and case summary reflects remaining work. |
| 1:30-2:30 | Case detail and timeline | Applicant sees status, next responsible role, tasks, and history in one screen. |
| 2:30-3:30 | API and error handling | Core endpoints match the contract; invalid requests give clear validation errors. |
| 3:30-4:45 | Tests | Domain routing and state-transition tests pass; one persistence/API happy-path test passes. |
| 4:45-5:45 | Manual demo QA | Run the 5-step script below without reset or hidden manual database edits. |
| 5:45-7:00 | Course evidence and cleanup | Update traceability, record AI-assisted changes, document limits, and make a clean demo commit. |

## Manual demo script

1. Select the Applicant persona and submit a valid case.
2. Open the case as Architect and complete the screening with personal-data and external-supplier answers.
3. Show that only one GDPR and one Procurement task were created, with checklists and deadlines.
4. Select GDPR, finish the required checklist, and show the task and case views update.
5. Return to Applicant and show the timeline, active tasks, status, and next responsible role.

## Stop rule

If the core workflow or its tests are not working by the end of Day 1, do not add comments, documents, filters, or admin UI. Finish and test the vertical slice first.

