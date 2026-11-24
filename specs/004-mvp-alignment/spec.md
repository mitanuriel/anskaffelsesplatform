# 004 — MVP shell alignment

## Summary

Add one app-wide prototype notice. The archived MVP remains the behavioural baseline.

## Baseline

`specs/archive/mvp/`

## Scope

- Resolve C-06.
- Show the prototype boundary on every route.
- Add one rendered-route test.
- Update the consistency analysis and logbook.

## Out of scope

- Admin/super-user capability (C-05).
- Configurable dialogue tree (C-08).
- Comments, SQL Server, static analysis, and DAST.

## Requirement

| ID | Requirement |
|---|---|
| MA-01 | The shared application layout shall state that the prototype uses synthetic data, demo personas are not authentication, and seeded rules are not municipal policy. |

## Acceptance

Given any application route, when it renders, then the shared prototype notice is visible.
