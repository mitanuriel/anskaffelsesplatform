# Feature specification — Vejle-inspired frontend

## Status and purpose

**Completed.** PR #30 delivered all nine tasks to `develop`, and PR #31 released the feature to `main`. The verified frontend moves intake to `/cases/new`.

The feature reworks the prototype's frontend into an English-language, task-oriented entry experience using Vejle Kommune's public procurement page strictly as a visual reference. The feature may draw from the reference's warm neutral surfaces, dark teal actions, compact header, restrained typography, and clear card treatment; it does not copy the site's information architecture, code, content, or workflow. The local, non-deployed exam prototype may use the official logo under the boundary in VF-09.

This feature depends on `specs/archive/004-mvp-alignment/` for the MVP behaviour it presents. It changes presentation and route orientation only unless a separate scheduled MVP task explicitly changes workflow behaviour.

## User story

As a prototype user, I want the landing page to offer three recognisable, clickable paths to existing capabilities: create an acquisition, view cases, and work on the governance queue. This is the minimum presentation baseline needed to give the visual card layout a real destination; it does not create a new workflow or change existing behaviour.

## Scope

- Replace the current root-route intake-first page with a task-oriented landing page.
- Move the existing intake experience to a dedicated, discoverable route without changing its submission behaviour.
- Add a compact shared header and consistent page hierarchy.
- Introduce reusable visual tokens and task-card presentation across the landing page and existing workflow pages, using the Vejle reference only for visual direction.
- Keep all touched interface text in English and retain clear prototype-boundary wording.
- Display the local exam-prototype logo lockup and the **IT Agendas — prototype** identity in the shared header.
- Include the **Admin** shared-header entry defined by `MA-06`; it is navigation to the dedicated demo Admin route, not a fourth task card or an access-control mechanism.
- Verify keyboard flow, small/medium/large layouts, visual contrast, and the existing case-submission/screening/task workflow after the redesign.

### Prototype navigation

| Landing card | Destination | Current capability |
|---|---|---|
| Submit a new IT procurement request | `/cases/new` | Existing submission workflow |
| View cases and status | `/cases` | Existing case overview and case detail |
| Work on governance tasks | `/tasks` | Existing specialist queue |

The prototype navigation and cards are local product choices, not an adoption of Vejle Kommune's public-site architecture. **Admin** is a shared-header entry defined by `MA-06`, not a task card. Other cards for configuration, real administration, or departmental-super-user management are deliberately excluded because they are outside this increment. The redesign must not create a navigable-looking dead end.

## Non-functional requirements

- Use existing Blazor, CSS, and test tooling. Adding a UI library, font package, image pipeline, or testing framework requires separate approval.
- A keyboard user must reach the header and every landing-card destination in a logical order with visible focus.
- Text, status, errors, and required/optional fields must not be communicated by colour alone.
- Preserve the shared prototype notice as part of the original frontend delivery. D-16 later supersedes this banner requirement under MA-01.
- The frontend remains a demo persona experience; hiding or showing a card is not authorization.
- For this local, non-deployed exam prototype, use a locally stored official Vejle Kommune logo asset in the header alongside a visible prototype label. Record the asset source and meaningful alternative text. Do not publish, deploy, or present the prototype as an official Vejle Kommune service.

## Requirements

| ID | Requirement |
|---|---|
| VF-01 | The root route shall be an English task-oriented landing page containing the three working destinations listed in the prototype-navigation table. Each card shall use one semantic link and shall describe its destination. |
| VF-02 | The current intake form shall move to a dedicated route reached from the landing page and header. Its command, validation, API call, submission outcome, and required-field semantics shall remain unchanged except for separately scheduled `MA-*` work. |
| VF-03 | The shared layout shall provide a compact, accessible header with the logo/text prototype identity defined in VF-09, a home link, links to the available working destinations, and the **Admin** entry defined in `MA-06`. |
| VF-04 | The feature shall centralise visual tokens: canvas `#F7F5F3`, primary teal `#004D52`, stronger teal `#07373C`, card surface `#EAE1D6`, divider `#C3BAB0`, primary ink `#171821`, and card ink `#2E2D2C`. Components shall consume tokens instead of isolated colour literals. |
| VF-05 | A task card shall have square corners, no decorative shadow, a prominent heading, concise English supporting text, a separated action row, and a directional text/pictogram affordance. It shall not contain competing nested links or buttons. |
| VF-06 | The landing page shall show one column at narrow widths and a two-column card grid when space permits. Existing forms, details, screening questions, and task controls shall remain readable without horizontal scrolling at 320 px, 768 px, and 1280 px viewport widths. |
| VF-07 | Touched pages shall render English interface text for headings, actions, validation guidance, empty states, and workflow status labels. Existing domain enum values may be mapped for display; the redesign shall not change their stored values. |
| VF-08 | Case overview, detail, screening, and specialist queue shall use the shared hierarchy, status presentation, cards, empty states, and error treatment while preserving their established navigation and workflow results. |
| VF-09 | The shared header shall display the locally stored official Vejle Kommune logo together with the text identity *IT Agendas — prototype*. The logo shall have meaningful alternative text and a local source record. This lockup is for the local, non-deployed exam prototype only and must not imply an official public service. |
| VF-10 | The redesign shall have requirement-linked rendered-route and manual-browser evidence that the three task cards and the Admin header entry work, the moved intake route submits a case, focus is visible, responsive layouts work, and no existing core workflow regresses. |

## Acceptance scenarios

### VFA-01 — Task-oriented landing page

Given a user opens `/`, when the page renders, then it presents the three English task cards and each entire card can be activated with mouse, Enter, or Space to its documented destination.

### VFA-02 — Preserved intake workflow

Given a user opens the dedicated intake route, when they submit valid existing MVP input, then the same case-creation command, validation errors, case number, and destination behaviour are used as before the redesign.

### VFA-03 — Responsive and accessible navigation

Given viewport widths of 320 px, 768 px, and 1280 px, when the shared header, cards, form, case detail, screening, and task queue are viewed, then content does not require horizontal scrolling, task cards are one-column then two-column as space permits, and keyboard focus is visible in a logical order.

### VFA-04 — Vejle-inspired visual system

Given the landing page and a touched workflow page, when they render, then they use the central tokens, warm rectangular card pattern, restrained dividers, and dark teal action surfaces without gradients, glass effects, rounded-card treatment, non-logo copied branding, or copied public-site structure. The official local logo is the explicit VF-09 exception; otherwise, the Vejle page remains a visual reference only.

### VFA-05 — English and honest prototype language

Given a touched page renders headings, status, empty/error messages, or the shared notice, when a user reads it, then the interface is English and makes the demo/prototype boundary explicit where relevant. It does not claim that demo-persona visibility is authorization.

### VFA-06 — Local-exam logo boundary

Given the local exam prototype renders its shared header, when the page is opened on localhost, then it displays the official Vejle Kommune logo with *IT Agendas — prototype*. The asset has meaningful alternative text and a local source record, and the page does not present itself as an official public Vejle Kommune service.

### VFA-07 — No workflow regression

Given a user completes the existing submission, screening, routing, checklist, information-request, and closure paths after the redesign, when the relevant tests and manual flow run, then the API/domain results match the documented MVP baseline except for separately scheduled `MA-*` changes.

## Out of scope

- Public deployment, publication, or representation as an official Vejle Kommune service.
- New role permissions, hiding/showing cards as access control, or real authentication.
- New domain statuses, routing rules, task assignment, or data migrations.
- A generic admin/configuration dashboard before `MA-06` is implemented.
