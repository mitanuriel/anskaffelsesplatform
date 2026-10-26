# Review of the project draft

## Overall assessment

The draft is a strong foundation. It correctly turns the project brief into a traceable workflow, names sensible actors, and already contains valuable user stories, acceptance criteria, a draft data model, a test strategy, and risks. It is well aligned with an AI spec-driven development course because it separates requirements, plans, tasks, implementation, and review.

Its main risk is not technical quality; it is scope. The current MVP list reads like an eight-week product backlog, while the available build window is 10-14 hours. The build should prove one vertical slice convincingly rather than create unfinished versions of every capability.

## Keep

- The central workflow: intake -> screening -> governance tasks -> transparent status.
- The explicit prototype boundary and synthetic data.
- User stories, acceptance criteria, data model, risks, and test strategy.
- The separation of domain tests, integration tests, UI tests, and manual demo validation.
- The plan to record AI-agent work behind specifications and review gates.

## Correct before implementation

| Topic | Finding | Course-safe correction |
| --- | --- | --- |
| Mandatory intake fields | The draft treats a broad form as MVP, while stakeholders say users may not be able to fill every field and identify initials as important. | Require initials, system name, and purpose; mark the rest as optional or requested later. |
| Statuses | The draft proposes statuses, but stakeholders confirm no final status model exists. | Label the state machine as a prototype assumption and make its transitions explicit in the spec. |
| Dialog tree | The draft relies on a configurable dialog tree but no actual tree was supplied. | Seed 3-4 demonstration questions and version the configuration. Do not claim the questions are real municipal rules. |
| Routing | Governance routing is central but its answer-to-role mappings are unknown. | State example routing rules in the spec and add domain tests for them. |
| Authentication | The draft considers login open. | Use a visible demo-persona switch and document it as a non-production constraint. |
| Documents | Full upload is too large for the build window and has security implications. | Persist a document reference only unless upload is explicitly required. |
| Administration | Full rule/configuration administration is a separate product feature. | Seed configuration; expose only a read-only rule view or one small admin edit if time remains. |

## Build priority

**Must demonstrate:** validated case creation, persistent data, screening answers, deterministic task creation, a role task queue, a case timeline/status view, and automated tests for routing/status rules.

**Only if time remains:** comments, document references, a filtered dashboard, a small configuration view, and polished error states.

**Do not build in this iteration:** real authentication/authorization, uploads, external integrations, notifications, free-form workflow designer, full administration, advanced reporting, or production security controls.

