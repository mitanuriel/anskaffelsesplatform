# Feature specification - static analysis and coverage evidence

## Status and purpose

**Active follow-up.** Coverage and Sonar analysis are running in CI. The initials regex and intake-test findings cleared in release PR #31, which passed at 83.3% new-code coverage. D-17 and SA-T07 record the decision to use the existing Sonar way gate for the exam project. The older findings in the consistency matrix remain separate triage work.

The delivery-quality infrastructure is implemented: CI generates coverage with Coverlet and executes SonarQube Cloud analysis after a successful Release build and full test run. It does not change the procurement workflow. The initial pull-request result in PR #6 proved the integration but measured configuration/documentation lines only.

This triage increment is implemented and remotely verified on `feature/sonar-triage`. PR #11 remediates the five open Security and Reliability findings reported on `main` and the two temporary Maintainability findings introduced during remediation, while preserving the informational, owner-approved nature of any future quality threshold.

The purpose is to add an independent, repeatable quality signal for AI-assisted changes. Build and behaviour tests remain the evidence that the implemented workflow meets its specification. Static analysis is supplementary evidence that can make maintainability risks, potential bugs, security hotspots, duplicated code, and untested code visible for review.

## User story

As a contributor, I want CI to publish static-quality evidence so I can review risks before merge.

## Non-functional requirements

- Scanner failures remain visible.
- Tokens remain secret.
- Baselines precede policy changes.

## Baseline evidence and limitation

The GitHub app records a quality-gate result for each analysed pull request. PR #6 passed with no new issues or hotspots, but it changed only CI configuration and documentation: its `0.0%` coverage-on-new-code measure applies to those 20 non-testable lines and must not be presented as the application's overall coverage.

The verified `main` analysis is the first interpretable overall-code baseline: its quality gate passed, overall coverage was `70.9%`, and it reported 2 low-severity Security issues, 3 medium-severity Reliability issues, and 25 Maintainability issues (30 open/confirmed issues in total). It has no Security Hotspots and a Security Review rating of A. This baseline records observed results; it does not create an overall-coverage threshold or merge-blocking policy.

## Scope

- Produce a deterministic coverage report from the existing .NET test run in a format supported by the selected scanner.
- Analyse the repository in SonarQube Cloud from CI after a successful build and test run.
- Publish the analysis outcome as a visible GitHub pull-request/commit check.
- Establish a baseline before proposing an enforced coverage percentage or other quality-gate threshold.
- Record the analysis outcome and any accepted findings in the existing logbook.
- Triage and resolve the five Security and Reliability findings in the main-branch baseline, with their evidence and intended remediation recorded in `sonar-triage.md`.
- Verify that a later analysis of the changed code no longer reports the remediated findings.
- Triage and resolve any new finding introduced by this remediation before the feature is merged; it is not acceptable to rely on a passing Quality Gate while leaving a newly introduced issue open.
- After a release reaches `main`, record the actual Security, Reliability, and quality-gate result. If an uncovered changed application path causes a coverage-condition failure, add a focused behaviour test before considering a threshold change.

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
| SA-10 | Each in-scope Security or Reliability finding shall have a stable issue identifier, file/line, analyser message, code-path assessment, and documented disposition in `sonar-triage.md`. |
| SA-11 | A finding selected for remediation shall receive the smallest safe code or container-configuration change and focused automated evidence where changed behaviour is meaningfully testable. |
| SA-12 | The next successful SonarQube Cloud analysis shall be reviewed to confirm that each remediated finding is absent; unrelated issue counts are reported rather than silently treated as resolved. |
| SA-13 | A new SonarQube Cloud finding caused by this increment shall be added to the triage record and remediated or explicitly justified before the feature is merged. |
| SA-14 | When the main-branch quality gate fails solely because a changed application path is uncovered, the implementation shall add focused test evidence for that path before proposing a lower threshold or an exception. |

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

### SAC-06 Main-branch finding remediation is verifiable

Given the five Security and Reliability findings in the main-branch baseline, when the documented remediation and its local checks complete, then a later CI/SonarQube Cloud analysis is reviewed to confirm that the corresponding findings are absent without changing the quality profile, issue filters, or token handling.

## Dependency update template

[dependabot.example.yml](dependabot.example.yml) is an inactive GitHub Dependabot configuration example for the repository's NuGet package declarations and GitHub Actions workflows. Routine version-update checks run at 09:00 Copenhagen time every Monday. The proposals target `develop` and are reviewed through the existing PR checks. The activation file is `.github/dependabot.yml`. GitHub starts scheduled updates when the file reaches the default branch, `main`. Dependabot security updates are configured separately and use the default branch.

The configuration example includes no credentials. The current Sonar workflow expects `SONAR_TOKEN` from GitHub Actions secrets. Dependabot-triggered workflows receive secrets from the Dependabot secret store. Review this difference before enabling the template and keep the current gate in place. See [GitHub's Dependabot workflow guidance](https://docs.github.com/en/code-security/reference/supply-chain-security/troubleshoot-dependabot/dependabot-on-actions).

## Exam quality policy

D-17 adopts the existing Sonar way gate as the manual feature-merge criterion. Where the coverage condition applies, it requires at least 80% on new code. Report overall coverage as evidence. Let Sonar apply its current handling of small changes. If the gate fails, review the cause, address it and rerun checks before merging. Existing CI and GitHub settings implement the same workflow as before this decision. [Sonar way documentation](https://docs.sonarsource.com/sonarqube-cloud/standards/managing-quality-gates/introduction-to-quality-gates)
