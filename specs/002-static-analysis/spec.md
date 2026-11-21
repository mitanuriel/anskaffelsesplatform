# Feature specification - static analysis and coverage evidence

## Status and purpose

This delivery-quality feature is being implemented on `feature/sonarcloud-ci`. It does not change the procurement workflow. The branch configures CI to generate coverage with Coverlet and execute SonarQube Cloud analysis, but it does not claim a successful analysis, a baseline, or an enforced quality gate before the feature pull request has completed its CI run.

The purpose is to add an independent, repeatable quality signal for AI-assisted changes. Build and behaviour tests remain the evidence that the implemented workflow meets its specification. Static analysis is supplementary evidence that can make maintainability risks, potential bugs, security hotspots, duplicated code, and untested code visible for review.

## Current delivery constraint

The current private SonarQube Cloud plan processes the scanner upload but exposes detailed analysis only for `main`. It does not display a feature-branch or pull-request coverage result. Consequently, the CI scanner remains a visible failure gate on every branch, while the first viewable coverage baseline and detailed triage must wait for the project owner's next `develop`-to-`main` release merge. Pull-request analysis becomes fully deliverable only if the plan is changed to include private pull-request/branch analysis.

## Scope

- Produce a deterministic coverage report from the existing .NET test run in a format supported by the selected scanner.
- Analyse the repository in SonarQube Cloud from CI after a successful build and test run.
- Publish the analysis outcome as a visible GitHub pull-request/commit check.
- Establish a baseline before proposing an enforced coverage percentage or other quality-gate threshold.
- Record the analysis outcome and any accepted findings in the existing logbook.

## Out of scope

- Treating a passing quality gate as proof of correct municipal rules, security compliance, or production readiness.
- Replacing specification review, code review, xUnit tests, browser checks, or server-side security controls.
- Copying thresholds from another repository without a baseline for this repository.
- Sending source code, tokens, or secrets outside the approved SonarQube Cloud integration.

## Requirements

| ID | Requirement |
| --- | --- |
| SA-01 | The implementation shall generate a coverage report from the full solution test run without changing the existing test semantics. |
| SA-02 | The CI workflow shall run static analysis only after restore, Release build, and tests have completed successfully. |
| SA-03 | The scanner configuration shall identify source and test projects correctly and shall import the generated coverage report. |
| SA-04 | The SonarQube Cloud token shall be stored only as a GitHub Actions secret; it must not appear in source, logs, Docker images, or documentation examples. |
| SA-05 | Pull requests and branch builds shall expose a linkable analysis result associated with the analysed commit. |
| SA-06 | The first successful analysis shall be recorded as a baseline. No repository-specific coverage percentage, issue threshold, or quality gate may be asserted before that review. |
| SA-07 | A scanner execution or report-import failure shall be visible as a failed CI step; it must not be silently ignored. |
| SA-08 | Findings shall be triaged: fixed, accepted with a written reason, or converted into a follow-up task. |
| SA-09 | After the feature is introduced, a consistency review shall confirm that the constitution, this specification, plan, tasks, README, CI workflow, and logbook describe the same active behaviour. |

## Acceptance scenarios

### SAC-01 Coverage and analysis on a feature pull request

Given a feature branch contains a code change and its tests pass, when its CI workflow runs, then it produces the configured coverage report, uploads the static analysis, and associates the analysis with that commit and pull request.

### SAC-02 Safe secret handling

Given the workflow invokes the external analysis service, when logs and repository files are reviewed, then no analysis token is present and the token is supplied only through the configured GitHub secret.

### SAC-03 Baseline before policy

Given the first analysis has completed, when coverage and issues are reviewed, then the observed values are recorded as a baseline and no arbitrary threshold is described as achieved or enforced.

### SAC-04 Failed analysis is visible

Given coverage-report import or scanner execution fails, when CI runs, then the quality-analysis step reports a failure rather than allowing the workflow to appear fully verified.

### SAC-05 Documentation remains aligned

Given a quality gate or coverage policy is later adopted, when the implementation is reviewed, then the policy, baseline, CI behaviour, task status, and logbook evidence agree.

## Open implementation decisions

1. After baseline review, which metrics, if any, should block a feature merge rather than only report information?
2. Should the first enforcement focus on new code only, overall code, or no threshold until more project history exists?
