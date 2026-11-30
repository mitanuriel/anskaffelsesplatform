# Technical plan — Vejle-inspired frontend

## Delivery approach

1. Inspect the current Blazor component and CSS ownership before moving routes or styles. Keep application services and domain workflows untouched. Use Vejle Kommune's public page only as a visual reference; navigation and workflow choices remain local product decisions. Record the source of the local official logo asset and preserve the visible prototype label.
2. Create CSS custom properties for the visual tokens in the existing stylesheet and replace only affected page-level colour literals.
3. Add the shared header in `MainLayout` without removing the MA-01 prototype notice, including the **Admin** entry defined in `MA-06`.
4. Introduce a reusable semantic task-card pattern. Build the root landing page with only destinations that currently work.
5. Move the intake form to its dedicated route and update links and rendered-route tests so existing entry paths remain discoverable.
6. Apply the shared visual hierarchy to case overview, case detail, architect screening, and specialist queue incrementally. Keep existing and newly added user-facing strings in English; do not alter stored enums or API data.
7. Verify the form, status/error messages, browser responsiveness, keyboard flow, colour contrast, and the existing core workflow. Update the frontend task list and logbook with actual evidence.

## Intended component impact

| Area | Expected change | Boundary |
|---|---|---|
| `MainLayout` and layout CSS | Header, local official logo, *IT Agendas — prototype* identity, navigation including Admin, retained prototype notice | No authentication/authorization or public-deployment claim |
| Root page | Task landing cards | No API or domain call needed to navigate |
| New intake page/route | Existing form moved without semantic changes | Same command and validation service |
| `app.css` | Central tokens, responsive card/grid, focus and state styling | No dependency or remote-font addition |
| Overview/detail/screening/queue pages | Reuse page hierarchy and tokenised components/styles | No workflow mutation |
| Existing integration tests | Rendered route/destination and submission regression coverage | No new test framework without approval |

## Verification plan

- Run the repository's specification-consistency checker after adding this increment and contract entry.
- Add rendered-route integration checks for `/`, the dedicated intake route, header links, and the three task-card destinations.
- Run the existing submission, screening, task-workflow, lifecycle, and navigation tests after any route or presentation change.
- Manually verify 320 px, 768 px, and 1280 px layouts; keyboard navigation; visible focus; and colour contrast for the primary button, cards, and errors.
- Run the actual Release build and relevant/full xUnit suite before the feature is marked complete. Do not report prior logbook evidence as verification of this redesign.

## Risks

- Moving the root intake form can break bookmarks, tests, and the five-step demo; keep `/` as the entry point with a direct card and header link to `/cases/new`; update every in-app intake link and the demo instructions.
- A CSS-only role presentation must not be mistaken for permission enforcement.
- The local exam logo lockup must remain visibly marked as a prototype and must not be used in a public deployment or presented as an official municipal service.
- A visual refactor can hide field errors or blur status meaning; validation, empty/error states, and text equivalents require explicit regression checks.

## Local logo source

The official logo comes from the inline header SVG on [Vejle Kommune’s procurement page](https://www.vejle.dk/da/service-og-selvbetjening/erhverv/udbud-og-indkoeb/). The local asset preserves the artwork. Its alternative text is “Vejle Kommune logo”. The header renders it only in Development on a loopback URL.
