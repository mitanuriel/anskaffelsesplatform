# 004 — Plan

## Approach

1. Retain the completed application-shell work as historical evidence. Apply D-16 by removing the banner and its dedicated styles, then check the Prototype header label and absence of the banner on the existing rendered routes.
2. Implement the project-defined MVP baseline in `spec.md`; no external Vejle Kommune validation or approval is expected for this exam prototype. Treat the stakeholder transparency need as a presentation need, not a claim about a real-world state model.
3. For the intake delta, keep validation in `CaseSubmissionService` and its API boundary, then make the Blazor form expose the same field errors. Do not let client validation be the only enforcement.
4. For optional intake data, verify persistence and render a consistent absence value on the case-detail UI. Do not create placeholder data.
5. Keep the dialog tree and routing deterministic/configuration-driven. Label all questions and rules as project prototype configuration; do not build a workflow designer.
6. Implement the `MA-05` no-route path as a small, explicit state-machine/application-service/API/UI change with a migration review only if persisted data changes. Do not overload an existing status without documenting the meaning.
7. Add the visible Admin navigation entry and its dedicated demo starting route. Server-side role enforcement, identity, and permission design remain a future security increment.
8. Add tests beside each change: unit/domain validation and transition tests, API/persistence tests, rendered-route tests, and a manual browser path for status text and responsive UI.

## Partial screening save (MA-09)

1. Reproduce the rejected save by choosing one answer in `ArchitectScreening.razor` and leaving the other questions blank. Confirm where the existing error renders and inspect the save request passed to `ScreeningWorkflowService`.
2. Build the save command from selected answers and their context. Use the existing service and SQLite persistence. Leave context for unanswered questions in the current form and explain how to save it. Show confirmation or validation beside the action buttons.
3. Before completion, identify unanswered required questions and show completion guidance. Retain the existing server completion check and seeded routing.
4. Run the rendered form regression through its submit handler, confirm persisted data through the screening API, and run MAC-08 in a browser using a disposable SQLite database. Run the Release suite and the structural spec checker.

## Affected implementation areas when scheduled

| Concern | Existing area to inspect first | Expected evidence |
|---|---|---|
| Intake validation | `CaseSubmissionService`, `CreateProcurementCaseCommand`, `Home.razor` | API and rendered-form validation tests |
| Optional-data display | `CaseQueryService`, `CaseDetail.razor` | Integration persistence assertion and rendered text check |
| Dialog-tree boundary | `ScreeningWorkflowService`, persisted seed configuration, `ArchitectScreening.razor` | Deterministic screening/routing test plus prototype label check |
| Partial screening save | `ArchitectScreening.razor` and the existing screening service | Rendered feedback, SQLite-backed answer readback, and the MAC-08 browser flow |
| No-route/manual coordination | `WorkflowStateMachine`, `ProcurementCase`, screening workflow, case-detail UI | Domain transition and end-to-end integration tests |
| Admin entry | `MainLayout`, Admin route, case overview/task queue links | Rendered-route/navigation test; no authorization claim |

## Risks and safeguards

- The stakeholder clarification is not permission to represent prototype statuses, routing, or roles as real-world municipal policy. Its confirmed contribution is the transparency need, not a status model.
- A no-rule result currently has a materially different meaning from manual coordination; implement the specified outcome deliberately and protect it with regression tests.
- Changing required fields, states, or role behaviour may affect the public API and persisted database. Inspect the migration and data impact before applying a local migration; never apply a shared/production migration.
- MA-05 adds the additive JSON status value `ManualCoordinationRequired`. Statuses and history statuses are already persisted as strings with sufficient length, so no EF schema migration is required. The change is forward-only: existing `ReadyToClose` records cannot safely be inferred to be no-route cases and are not reclassified. The archived MVP OpenAPI contract remains historical; this active specification and its tests record the live prototype delta.
- Preserve visible validation, navigation, and the existing prototype explanations on the relevant screens.
