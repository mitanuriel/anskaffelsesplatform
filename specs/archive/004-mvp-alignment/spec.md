# 004 — MVP alignment with stakeholder clarifications

## Summary

**Original alignment completed.** PR #28 delivered the original 14 tasks to `develop`. PR #31 released the alignment to `main`. The no-match outcome routes to demo Admin for manual coordination. Real administrator and departmental super-user capabilities remain outside this increment. MA-09 records the subsequent partial-screening save correction.

Align the delivered course MVP with the clarified stakeholder needs without presenting prototype assumptions as Vejle Kommune policy. The existing shared prototype notice remains delivered; this increment records the project-defined MVP choices, implementation work, and focused tests that accompany the work. In particular, the stakeholder answers establish a need for case transparency; they do not establish a status vocabulary or transition model.

## User story

As a Vejle Kommune stakeholder, I want the MVP to make a case understandable even when information is incomplete, while clearly showing who must clarify, coordinate, or act next.

## Non-functional requirements

- Stakeholder facts and project-defined prototype decisions must remain distinguishable in UI and documentation.
- Demo personas are presentation-only. A role-oriented screen must not be described as authentication or server-side authorization.
- No real personal data or municipal rules may be added to the prototype. The local-exam logo boundary is defined in `specs/archive/006-vejle-frontend/`.
- Existing API, persistence, and workflow behaviour remains unchanged until the associated requirement task is implemented. Every behaviour change requires a requirement-linked test.
- The shared prototype notice remains accessible text on every route.

## Baseline

- `specs/archive/mvp/` is the behavioural record for the completed MVP.
- `docs/requirements-decision-log.md` records the evidence hierarchy, including R-06 through R-08 and D-02 through D-08.
- The currently implemented intake requires initials, system name, and purpose; department/location, supplier, data categories, budget, and timeline are optional. The stakeholder clarification confirms that initials are important and applicants cannot always complete every field; this specification retains that existing project baseline.

## Stakeholder-evidence boundary

The stakeholder answers confirm that the case process should be transparent: a reader should be able to understand the case situation and see who needs to clarify, coordinate, or act next. They do **not** provide specific status names, their order, permitted transitions, closure criteria, or an authoritative status model. This is the stakeholder evidence recorded as R-08 in `docs/requirements-decision-log.md`.

| Evidence type | Interpretation in this specification |
|---|---|
| Confirmed stakeholder input | The MVP needs understandable, non-colour-only case transparency and visible next responsibility. |
| Existing MVP behaviour | Labels such as Submitted, Screening, Governance review, Waiting for information, provisionally ready to close, and Closed are current demo/prototype states. |
| Project-defined prototype behaviour | The existing labels remain prototype labels. The no-route outcome and Admin entry are defined below as project choices, not as stakeholder-provided policy. |

## Scope

- Make the stakeholder clarification explicit in requirements, implementation tasks, and acceptance scenarios.
- Strengthen intake validation and evidence for incomplete-but-valid cases.
- Define the project treatment of demo screening, no-route coordination, the Admin entry, and case transparency.
- Keep seed questions, routes, statuses, deadlines, and checklists visibly labelled as prototype configuration.
- Add focused tests for each MVP delta.

## Out of scope

- Real identity, authentication, authorization, or departmental data segregation.
- A production workflow designer, file upload, ESDH, e-mail, calendar, finance, or notification integrations.
- Treating the current seed data as real-world municipal policy.
- Inferring a stakeholder-approved status vocabulary or transition from the stated transparency need.
- Implementing a behaviour change without its associated test evidence.

## Requirement

| ID | Requirement |
|---|---|
| MA-01 | The shared application layout shall state that the prototype uses synthetic data, demo personas are not authentication, and seeded rules are course examples rather than municipal policy. |
| MA-02 | The intake shall validate employee initials on both client and server as a required alphabetic identifier. For this MVP, initials may contain letters including `Æ`, `Ø`, and `Å` in either case, with spaces, periods, and hyphens as separators; digits and other punctuation are invalid. System name and purpose remain required, while the other intake fields remain optional. |
| MA-03 | Department/location, supplier, data categories, budget, and timeline shall remain optional at intake. When a value is absent, the case detail shall consistently present it as not supplied rather than inventing or silently omitting information that is relevant to the reader. |
| MA-04 | The screening shall continue to use the project-owned seeded demonstration configuration. The MVP must label it as a prototype example and must not claim that its questions, routes, deadlines, or checklists are real-world municipal policy. A configuration-management UI is not required. |
| MA-05 | A screening with no matching seeded routing rule shall be treated as a visible manual-coordination outcome, not evidence that the acquisition is ready to close. The case shall show **Manual coordination required** and identify **Admin** as the next responsible prototype role. |
| MA-06 | The MVP shall provide a visible English **Admin** entry in the shared navigation. It shall open a dedicated Admin starting page, present the prototype boundary, and provide a discoverable starting point for the existing demonstration administration flow. It is navigation for a demo persona only and must not claim real authentication or authorization. |
| MA-07 | The UI shall make the represented case situation transparent by showing its currently represented label (if any), open work, next responsible role, and a clear explanation when information or manual coordination is required. This is a presentation requirement based on the stakeholder transparency need; it does not define or claim a real-world status vocabulary or transitions. |
| MA-08 | Each alignment change shall have positive, negative, and regression evidence at the appropriate domain, API/integration, and rendered-page/manual-browser level. |
| MA-09 | The Architect shall be able to save selected screening answers and their associated context while required questions remain unanswered. The page shall show save feedback or actionable validation beside the controls. A saved screening remains available to resume in Screening. Completion requires an answer to every required question. |

## Acceptance

### MAC-01 — Visible prototype boundary

Given any application route, when it renders, then the shared prototype notice is visible as accessible text. This is already delivered and remains a regression check.

### MAC-02 — Initials and incomplete intake

Given an applicant creates a case, when initials are empty, contain digits, or contain punctuation outside the defined character policy, then the UI and API return a field-specific validation error. When initials, system name, and purpose are supplied and optional values are empty, the case is created and the empty optional values remain absent after retrieval.

### MAC-03 — Honest case detail

Given a submitted case omits department/location, supplier, data categories, budget, or timeline, when its detail page renders, then each relevant missing item is represented consistently as not supplied and no value is fabricated.

### MAC-04 — Demo screening configuration

Given an Architect opens the screening, when questions and routing results are displayed, then the UI identifies the configuration as a prototype example. A test proves the existing deterministic seed behaviour; no test claims it represents a real-world municipal workflow.

### MAC-05 — No matching rule

Given a completed screening has no matching routing rule, when its result is displayed, then the case shows **Manual coordination required**, identifies **Admin** as the next responsible prototype role, and does not move to Ready to close solely because no demo rule matched.

### MAC-06 — Admin entry

Given a user selects **Admin** from the shared navigation, when the route renders, then a dedicated English Admin starting page is available, makes its demo/prototype boundary clear, and gives the demo Administrator persona a discoverable starting point. It does not imply real authorization.

### MAC-07 — Transparency without a status-model claim

Given a case is in any state currently represented by the MVP, when an involved demo persona opens the case, then the reader can identify the currently represented situation, open work, and next responsible role or manual-coordination need without relying on colour alone. This scenario verifies transparency only; it does not state that the current labels or transitions came from stakeholder answers or are real-world municipal policy.

### MAC-08 — Save and resume partial screening

1. As the demo Architect, open screening for a submitted synthetic case. Select **Yes** for personal data and add answer context. Leave the other questions blank.
2. Select **Save answers**. A confirmation appears beside the buttons. Reopen or reload screening and verify the saved answer and its context. The case remains in Screening and has zero governance tasks.
3. If no answer is selected, **Save answers** displays guidance to select at least one answer. Context entered for an unanswered question stays on the page during a save and the feedback explains how to save it with a selection.
4. With required questions unanswered, **Complete screening** displays guidance and leaves the case in Screening. Answer **No** to the remaining questions and complete screening. The case moves to Governance review and gains exactly one GDPR task.

## Project-defined MVP baseline

| Concern | Project choice |
|---|---|
| Required intake fields | Initials, system name, and purpose remain required. Department/location, supplier, data categories, budget, and timeline remain optional. |
| Initial character policy | Accept letters including `Æ`, `Ø`, and `Å`, plus spaces, periods, and hyphens; reject digits and other punctuation. This makes common forms such as `AB`, `A.B.`, and `A-B` valid without treating the check as identity verification. |
| Demo screening configuration | Retain the four seeded questions and rules as project-owned prototype configuration. No external source-content owner, version-control process, or configuration-management screen is needed for this exam MVP. |
| No-route outcome | Show **Manual coordination required** and **Admin** as the next responsible prototype role instead of Ready to close. |
| Admin entry | Add a visible English **Admin** navigation entry and dedicated starting route for the demo Administrator persona. It is not authentication or access control. |
| Status transparency | Retain the existing prototype labels as display labels and show open work and next responsibility. The labels are not presented as stakeholder-defined municipal policy. |
