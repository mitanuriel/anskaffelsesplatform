# 004 — Tasks

## Delivered shell boundary

- [x] MA-T01 Approve the shell-boundary increment. (MA-01)
- [x] MA-T02 Add the shared prototype notice. (MA-01)
- [x] MA-T03 Add the rendered-route regression test. (MA-01)
- [x] MA-T04 Record C-06 evidence. (MA-01)

## Stakeholder alignment

- [x] MA-T05 Compare the stakeholder clarification with the archived MVP, decision log, current implementation, and test coverage. Record confirmed stakeholder needs separately from project-defined prototype choices in this increment. (MA-02 to MA-08)
- [x] MA-T06 Implement the defined initial-character policy in client and server validation while retaining the required/optional intake-field baseline. (MA-02)
- [x] MA-T07 Add server, API, and rendered-form tests for the defined initial policy and optional-intake persistence. (MA-02, MA-03, MA-08)
- [x] MA-T08 Make the case-detail absence display consistent for all optional intake fields and verify it in a rendered-route test. (MA-03, MA-08)
- [x] MA-T09 Keep the seeded screening questions and routing rules labelled as project prototype configuration and retain their deterministic test coverage. (MA-04)
- [x] MA-T10 Implement the no-route/manual-coordination outcome with the specified **Admin** responsibility; assess API, schema, migration, and rollback impact. (MA-05)
- [x] MA-T11 Test the no-route behaviour without changing existing seeded-rule idempotence. (MA-05, MA-07, MA-08)
- [x] MA-T12 Add the visible English **Admin** navigation entry and dedicated demo starting route with the explicit no-authentication boundary. (MA-06)
- [x] MA-T13 Add rendered-route and manual-browser evidence for the Admin entry; create a separate security specification before real authorization. (MA-06, MA-08)
- [x] MA-T14 Run the relevant build, domain/integration tests, rendered-route tests, and manual browser flow; update the logbook with actual PASS/FAIL/BLOCKED evidence. (MA-01 to MA-08)

## Partial screening save

- [x] MA-T15 Reproduce the failed partial save and identify why the page submits unanswered questions. (MA-09)
- [x] MA-T16 Save selected answers and their context, place feedback beside the actions, and keep completion gated on every required answer. (MA-09)
- [x] MA-T17 Verify empty and partial saves, persisted answers and context, incomplete completion, and successful seeded routing. Record the Release suite and browser results in the logbook. (MA-08, MA-09)

## Shared banner removal

- [x] MA-T18 Apply D-16 by removing the shared banner and its styles. Verify the Prototype label and banner absence on the seven rendered routes. (MA-01, MA-08)
