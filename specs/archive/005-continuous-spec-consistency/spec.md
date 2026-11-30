# 005 — Continuous specification consistency

## Summary

**Completed.** PR #25 delivered all six tasks. CI runs the read-only checker before restore. The checker follows the current manifest for numbered features in `specs/changes/` and `specs/archive/`. Earlier Sonar findings are tracked in the repository consistency matrix.

CI checks declared specification relationships. It never decides policy or rewrites documents.

## User story

As a contributor, I want CI to detect objective specification drift before merge.

## Scope

- Check required spec, plan, and task files.
- Check declared references and identifiers.
- Fail visibly on deterministic violations.

## Non-functional requirements

- Offline, deterministic, and read-only.
- No AI, secret, token, or external dependency.
- Runs on existing push, pull-request, and manual CI triggers.
- Uses standard-library trace data to report checker and fixture coverage to the existing analysis.
- Does not change Sonar policy.

## Requirements

| ID | Requirement |
|---|---|
| SC-01 | The repository shall declare each tracked specification increment and its required files, headings, identifiers, and references in a versioned consistency contract. |
| SC-02 | A local checker shall fail when a declared increment, file, heading, identifier, or reference is missing. |
| SC-03 | CI shall run the checker and its tests, producing checker coverage evidence, before dependency restore, build, tests, analysis, and image creation. |
| SC-04 | The gate shall report actionable file-and-rule failures and shall not claim to detect semantic or policy disagreements. |

## Acceptance

Given valid declared relationships, when CI runs, then the check passes.

Given a missing required file or stale declared reference, when the check runs, then it fails with the file and rule.
