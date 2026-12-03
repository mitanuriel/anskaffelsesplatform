# Feature specification - dynamic application-security analysis

## Status and purpose

**Active follow-up.** The passive ZAP baseline shipped in PR #27. The header and encoding work exists in a separate local checkout. Its recorded focused tests passed, and the final passive rescan and alert dispositions remain open. Identity and policy work remain deferred in the task list.

This is an approved delivery-quality feature. At the start of this increment no Dynamic Application Security Testing (DAST) workflow, scanner action, container image, GitHub permission, secret, or external environment was configured. The approved, limited passive baseline documented below is delivered and remotely verified; its alert dispositions and remaining follow-up work are recorded in `zap-triage.md`.

The passive baseline adds an independent runtime security signal for the ASP.NET Core web application. It complements—not replaces—xUnit behaviour tests, manual specification review, SonarQube Cloud analysis, dependency review, container review, or human security design. It is particularly useful for AI-assisted changes because it assesses the running application's externally observable behaviour instead of relying on generated source code or an agent's assessment alone.

The initial delivery is intentionally limited to an OWASP ZAP passive baseline scan against a disposable, non-production instance of the application's final runtime image. An active attack scan, production/staging scanning, authenticated scanning, and merge-blocking security policy are separate, owner-approved decisions.

## User story

As a security reviewer, I want a safe runtime signal without exposing a real environment.

## Non-functional requirements

- Targets are disposable and non-public.
- Scan failures remain visible.
- No secret or real data is used.

## Terminology

- **DAST**: automated analysis that interacts with a running application from its HTTP interface.
- **Passive baseline scan**: crawl and passive checks that do not intentionally mutate application state.
- **Active scan**: attack-oriented probes that can create, alter, or otherwise affect state; it is not part of the initial delivery.
- **Ephemeral target**: a short-lived runtime container and disposable test database created only for one scan job and destroyed in cleanup.
- **Finding**: scanner output requiring review; a finding is not automatically a confirmed vulnerability.

## Scope

- Add a separate, visible DAST workflow that is triggered independently of the existing CI workflow and does not alter that workflow's build, test, coverage, SonarQube Cloud, or production-image checks.
- Build the application version under test into its final runtime image and run it only inside the GitHub Actions runner's isolated Docker environment.
- Bind any host port to the runner loopback interface only, or use a dedicated Docker network and an internal service name. The target must not be publicly exposed.
- Use a fresh, synthetic, disposable SQLite database for every scan; never mount the local-development volume, a shared database, or production data.
- Wait for a bounded readiness check before scanning, retain a redacted scanner report as a workflow artifact, and always remove containers, networks, and disposable data.
- Start with a passive baseline scan of the anonymous application surface. Record and triage findings before deciding whether a confirmed severity should block a merge.
- Keep scanner results visible when the scanner or target setup fails. A scan execution failure must not be silently ignored.

## Approved implementation boundary

- Use the official OWASP ZAP OCI image `ghcr.io/zaproxy/zaproxy@sha256:9624669db72f54d86c4b46a7064518bd9bf79d8c61a4c31befa9923489f328af`. The digest was inspected on 25 November 2026; it is the reviewed scanner dependency for this baseline.
- Add `.github/workflows/dast.yml` as a separate workflow for pull requests, pushes to `develop`, and manual dispatch. It has `contents: read` permission only and uses no secret, issue-writing, pull-request-writing, or deployment permission.
- Build the final application image in the scan job, then place it and the pinned scanner container on a run-specific dedicated Docker network. The target has no published host port and is addressed only by its internal container name.
- Give the target a new SQLite path inside its disposable container for each run. Do not mount a named volume, local-development database, shared database, or host data directory.
- Generate a fresh self-signed certificate and random PFX password inside each workflow run. Mount the PFX read-only into the target and use HTTPS for readiness and scanning. The scanner accepts that self-signed certificate only within the dedicated disposable network; no real certificate, non-disposable credential, or GitHub secret is used.
- Retain only the HTML and JSON baseline reports for 14 days. The workflow rejects reports containing credential or connection-string markers before upload. Scanner logs remain in the failed job if setup or scanning fails.
- Treat ZAP exit codes `1` (alerts configured as fail) and `2` (warnings) as completed informational baseline results that require triage. Treat exit code `3`, or any other unexpected exit code, as a visible scan-execution failure. This is not a merge-blocking finding policy.
- Teardown always removes the target container and dedicated network. Removing the target also removes its unmounted disposable SQLite file.

## Approved passive-baseline follow-up

The owner directed the response-header and form-encoding follow-ups on 25 November 2026. DA-F01–F03 and DA-F05 cover a nonce-based Content Security Policy for the Blazor HTML document, same-origin cross-origin policies, a restrictive Permissions-Policy, and `X-Content-Type-Options: nosniff`. DA-F06 covers server-side intake validation and Razor output encoding. The existing passive workflow supplies the fresh report for reviewing each alert disposition. D-18 defers real login, session design and antiforgery-cookie policy changes beyond the exam. DA-F04 tracks the existing finding for a future project with real users.

## Out of scope

- Scanning production, a shared development environment, or any endpoint containing real municipal or personal data.
- Active scanning, authenticated scanning, authorization testing, rate-limit testing, or business-logic penetration testing. The MVP has no real authentication or authorization to exercise.
- Treating a clean DAST report as proof of application security, policy compliance, or correctness of the procurement workflow.
- Automatically opening GitHub issues, changing pull-request permissions, adding secrets, or making DAST findings merge-blocking without a later owner decision.

## Requirements

| ID | Requirement |
| --- | --- |
| DA-01 | The implementation shall run DAST in a workflow separate from the existing CI workflow, with its own visible status and report. |
| DA-02 | The scan target shall be built from the commit under test and run as the final application image in an ephemeral, isolated environment. |
| DA-03 | The target shall be reachable only from the scan job: through runner loopback or an explicitly dedicated Docker network. It shall never be publicly exposed. |
| DA-04 | Each scan shall use only synthetic, disposable data and a new disposable SQLite database; no local named volume, shared database, production system, secret, or live personal data may be used. |
| DA-05 | The job shall perform a bounded application-readiness check before starting the scanner and shall remove the target, network, and temporary data in unconditional cleanup. |
| DA-06 | The first scanner mode shall be a passive OWASP ZAP baseline scan of the anonymous HTTP surface. Active, authenticated, and state-changing scans require a separate approved specification update. |
| DA-07 | Scanner reports shall be retained as workflow artifacts with sensitive request data and credentials excluded. Scanner findings shall be visible for review. |
| DA-08 | Failure to build, start, reach, or scan the target shall make the DAST workflow visibly fail; it must not be converted into a passing or skipped security result. |
| DA-09 | Each reported finding shall be triaged as fixed, accepted with an evidence-based reason, or recorded as a follow-up task. A scanner alert alone is not treated as a confirmed vulnerability. |
| DA-10 | Initial scan findings shall be informational rather than merge-blocking until the project has recorded a baseline, reviewed false positives, and the owner approves a specific blocking policy. |
| DA-11 | The DAST implementation shall not weaken, replace, or suppress existing tests, SonarQube Cloud analysis, secret handling, or branch protections. |
| DA-12 | The implementation shall use a pinned, reviewed scanner action or container image. Adding the action/image and changing GitHub Actions configuration require explicit owner approval. |

## Acceptance scenarios

### DAC-01 Local-only disposable target

Given a pull request changes the application, when the independent DAST workflow runs, then it starts the final image and a fresh SQLite database only within the runner and scans an internal or loopback-only target. No externally reachable deployment is created.

### DAC-02 Safe passive baseline

Given the anonymous MVP application is ready, when the first DAST scan runs, then it performs the configured passive baseline scan and does not depend on authenticated credentials or mutate a persistent data store.

### DAC-03 Visible and recoverable evidence

Given the scanner completes or the target cannot be scanned, when the workflow ends, then the report or setup failure is visible in GitHub Actions and the ephemeral containers, network, and data are cleaned up.

### DAC-04 Findings are reviewed before enforcement

Given a baseline scan reports an alert, when the alert is evaluated, then it is documented as fixed, accepted with a reason, or a follow-up task. The alert does not automatically change merge policy.

### DAC-05 Existing evidence remains independent

Given the DAST workflow is introduced, when the existing CI workflow runs, then its restore, Release build, xUnit, coverage, SonarQube Cloud, and production-image stages retain their present behaviour.

## Open implementation decisions

1. The owner approved the official pinned OWASP ZAP image, dedicated Docker-network topology, minimal workflow permissions, 14-day redacted report artifact policy, and anonymous passive-scan scope on 25 November 2026. The exact implementation boundary is recorded above.
2. The passive baseline runs for pull requests, pushes to `develop`, and manual dispatch. A `main` or scheduled scan is deferred until a later owner decision.
3. After at least one baseline, which confirmed severities—if any—should fail the DAST workflow or block a feature merge?
