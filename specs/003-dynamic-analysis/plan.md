# Technical plan - dynamic application-security analysis

## Current-state evaluation

The existing `Continuous integration` workflow (`.github/workflows/ci.yml`) runs on push, pull request, and manual dispatch. It restores dependencies, builds the solution in Release mode, runs the full xUnit suite with OpenCover coverage, uploads SonarQube Cloud analysis, and builds the final Docker image. It intentionally has no dynamic application-security scan, scan-specific runtime target, or DAST report: those concerns are delivered by the separate `.github/workflows/dast.yml` workflow.

The final image binds Kestrel internally on port `8080` and runs as the image's non-root account. The development Compose service uses HTTPS and a named local-development SQLite volume, both of which are intentionally unsuitable for DAST because the scan target must be disposable. The anonymous MVP exposes the Blazor application and its minimal `/api/v1` endpoints; real authentication and authorization are explicitly out of scope.

## Architecture and isolation boundary

The future implementation adds a workflow such as `.github/workflows/dast.yml`; it does not modify the responsibilities of `.github/workflows/ci.yml`.

```text
pull request / push
    ├── Continuous integration
    │     restore -> Release build -> xUnit + coverage -> Sonar -> final image build
    └── Dynamic application security analysis
          build final image -> start isolated target -> readiness check
          -> passive ZAP baseline -> redacted report artifact -> unconditional teardown
```

The DAST workflow builds the revision it scans so it can run independently and in parallel with normal CI. Sharing the current CI image would require an artifact/registry handoff and would make DAST wait for CI; that is not part of the initial design.

The target uses one of two safe, implementation-validated topologies:

1. A runner-loopback port published only as `127.0.0.1:<ephemeral-port>:8080`, when the selected scanner action supports a locally accessible runner target.
2. A dedicated Docker network containing the target and scanner, with the scanner using the target container's internal service name and port.

The implementation must prove the selected topology in CI. It must not assume that `localhost` inside an arbitrary scanner container refers to the GitHub Actions runner or the target container.

## Approved delivery parameters

The owner approved this initial delivery on 25 November 2026. The workflow uses the official OWASP ZAP OCI image pinned to `ghcr.io/zaproxy/zaproxy@sha256:9624669db72f54d86c4b46a7064518bd9bf79d8c61a4c31befa9923489f328af`. The digest was inspected against the registry before use; the workflow never follows the mutable `stable` tag.

`.github/workflows/dast.yml` is independent of `.github/workflows/ci.yml`, runs for pull requests, pushes to `develop`, and manual dispatch, and has `contents: read` as its only GitHub permission. It builds the final image under test, starts it on a dedicated run-specific Docker network without a published host port, and uses the target container's internal name for both readiness and scanning. The target receives `Data Source=/tmp/vejle-procurement-dast.db`; it has no database volume, so the fresh database is removed when the target container is removed. A workflow-generated self-signed certificate and random PFX password are mounted read-only only for the target's disposable HTTPS endpoint; the scanner accepts that certificate only inside the same private network.

The workflow writes an HTML and JSON ZAP report, checks both files for credential and connection-string markers, and uploads them for 14 days. It runs cleanup with `always()` semantics. ZAP's documented baseline result codes `1` and `2` indicate completed alert/warning results and are preserved as informational baseline evidence; code `3` or another unexpected code is an execution failure and fails the job. This distinction keeps scanner findings reviewable without turning the first baseline into a severity-based merge policy.

## Delivery approach

1. **Record the approved tool and workflow scope.** The owner approved the reviewed pinned ZAP image, the separate workflow, `contents: read` permission only, 14-day redacted report artifacts, dedicated-network topology, and anonymous passive scope. No secret is needed.
2. **Prove the disposable target.** Build the existing final image, start it with an explicit test-only connection string and fresh temporary SQLite path, use a bounded HTTP readiness check, and confirm a scanner can reach it without public exposure. Use no named volume.
3. **Add passive baseline DAST.** Run only the ZAP baseline/passive scan initially. Store a redacted report as an artifact and keep scanner-output failure distinct from alert findings.
4. **Establish and triage a baseline.** Review every initial alert against the actual running application, record disposition in the logbook or a dedicated triage record, and correct scanner configuration only when the rationale is documented.
5. **Decide enforcement separately.** After a stable baseline, the owner may approve an explicit policy for confirmed findings. This policy must identify severity, evidence, exceptions, retention, review ownership, and merge effect before the workflow becomes blocking.
6. **Consider advanced modes separately.** Active, API, and authenticated scans are future increments. They require a scoped test account or API specification where relevant, a state-reset strategy, and a threat-model update; they are not implied by the passive baseline.

## Security and operational safeguards

- Never target a production, shared, or public endpoint. The DAST target and data exist only for the workflow run.
- Do not pass credentials, production connection strings, `SONAR_TOKEN`, or any non-public secret to the scanner. The anonymous MVP baseline scan needs none.
- Treat reports as potentially sensitive: do not log request bodies containing synthetic case details unnecessarily, and review artifacts before changing retention or visibility.
- Use a bounded startup wait and scan timeout. A timeout or unreachable target is a visible DAST failure, not evidence of a clean scan.
- Teardown runs with `always()` semantics so runtime containers, networks, and temporary database files do not survive failed scans.
- Pin and review third-party action/container revisions. Do not grant issue-writing, pull-request-writing, or broad repository permissions merely to publish a report.
- A DAST finding is input to triage. It does not override the specifications, authorize a security-config change, or prove exploitability without review.

## Verification plan

| Evidence | Expected result |
| --- | --- |
| Target-isolation smoke check | The scanner reaches the ephemeral target; the target is not reachable outside the runner/network. |
| Passive baseline workflow | The scanner produces a report for the revision under test without using persistent data or secrets. |
| Failure-path check | An unreachable target or scanner failure visibly fails the DAST workflow and still triggers cleanup. |
| Report review | The artifact contains no credentials or real data; every alert has a documented disposition. |
| CI-regression check | Existing CI stages and their results are unchanged by the independent DAST workflow. |
| Consistency review | Constitution, dynamic-analysis specification/plan/tasks, README, CI workflow, and logbook accurately distinguish planned and implemented behaviour. |
