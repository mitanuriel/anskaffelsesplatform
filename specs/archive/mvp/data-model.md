# Data model for the MVP

| Entity | Key fields | Notes |
| --- | --- | --- |
| ProcurementCase | Id, CaseNumber, ApplicantInitials, SystemName, Purpose, DepartmentLocation?, Supplier?, DataCategories?, Budget?, Timeline?, Status, CreatedAtUtc | Root aggregate for the workflow. |
| ScreeningSession | Id, CaseId, Status, StartedAtUtc, CompletedAtUtc? | One active session per case in this MVP. |
| ScreeningQuestion | Id, Key, Text, SortOrder, IsActive | Seeded configuration, not hard-coded UI copy. |
| ScreeningAnswer | Id, SessionId, QuestionKey, Value, Comment? | Immutable enough to explain routing. `Comment` is optional context for this answer only, not a general case or task comment. |
| RoutingRule | Id, QuestionKey, ExpectedValue, TargetRole, TaskTitle, DueDays, ChecklistItemText | Seeded demonstration configuration. |
| GovernanceTask | Id, CaseId, Role, Title, Status, DueDateUtc, CompletedAtUtc?, RuleKey | `CaseId + RuleKey` is unique to enforce idempotence. A task may be WaitingForInformation and is not in an open role queue until information is supplied. |
| ChecklistItem | Id, TaskId, Text, IsRequired, IsComplete | Used for completion guard. |
| CaseHistoryEvent | Id, CaseId, EventType, PreviousStatus?, NewStatus?, OccurredAtUtc, ActorRole | Provides the visible timeline. |
| DocumentReference | Id, CaseId, DisplayName, DocumentType, ExternalReference, AddedAtUtc | Metadata only. |

## Integrity rules

1. Case number is unique.
2. A rule may generate no more than one task for the same case.
3. A task cannot be completed while a required checklist item is incomplete.
4. Task completion cannot move a case to Ready to close while any required task is open.
5. Only legal state transitions defined in `spec.md` may be persisted.
6. Supplying information returns an Architect-requested case to Screening; it returns a Specialist-requested case to Governance review and reopens its waiting task.
