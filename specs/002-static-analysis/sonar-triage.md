# SonarQube Cloud finding triage record

## Status

SA-T09 and SA-T10 are complete on `feature/sonar-triage`; the source/configuration changes for the five findings have passed local build, test, final-image, non-root, SQLite-write, and development-HTTPS checks. SA-T11 remains pending feature-branch CI and post-analysis verification. This record does not change finding status, the quality profile, CI configuration, or any coverage threshold.

## Baseline

- Project: `mitanuriel_anskaffelsesplatform`
- Analysed branch: `main`
- Captured: 21 November 2026
- Quality Gate: passed
- Overall coverage: `70.9%`
- Open/confirmed issues: 30 total: 2 Security, 3 Reliability, and 25 Maintainability
- Security Hotspots: 0; Security Review rating: A

The Security and Reliability result list was read from the authenticated project dashboard. The items below are the entire in-scope set. The 25 Maintainability issues remain visible but are not silently accepted or resolved by this feature.

## Findings and planned remediation

| ID | Sonar issue | Category / severity | Location | Code-path assessment | Planned disposition |
| --- | --- | --- | --- | --- | --- |
| ST-01 | `AaH_ICioZ0QmHVDJMQ8z` — image runs as `root` by default | Security / Low | `Dockerfile:42` | The final ASP.NET runtime image has no `USER` instruction. It could run the web process and create the default SQLite database as root. | Fix: copy published files with ownership for the official image's existing non-root account and set that account as the final image user. Verify application startup, migration, write access, and process identity. |
| ST-02 | `AaH_ICinZ0QmHVDJMQ8y` — clear-text protocol safety must be established | Security / Low | `scripts/container-start.sh:8` | The development container explicitly starts Kestrel with an HTTP URL. Its published port is intended for local development, but the image does not provide transport encryption. | Fix: generate an ephemeral development certificate at startup and bind the development target to HTTPS. Update compose and documentation so the local endpoint and browser-certificate expectation are explicit. |
| ST-03 | `AaH_ICiWZ0QmHVDJMQ8q` — await `MigrateAsync` | Reliability / Medium | `src/VejleProcurement.Web/Program.cs:44` | Synchronous migration blocks during application startup and defeats the asynchronous EF Core API's cancellation-aware execution path. | Fix: await `MigrateAsync` in top-level startup code. Existing integration tests exercise application startup against isolated SQLite databases. |
| ST-04 | `AaH_ICiWZ0QmHVDJMQ8r` — await `EnsureCreatedAsync` | Reliability / Medium | `src/VejleProcurement.Web/Program.cs:48` | The non-relational test-provider setup is synchronous despite an asynchronous EF Core alternative. | Fix: await `EnsureCreatedAsync` in the alternate startup path; retain existing provider selection semantics. |
| ST-05 | `AaH_ICiWZ0QmHVDJMQ8s` — await `RunAsync` | Reliability / Medium | `src/VejleProcurement.Web/Program.cs:70` | The host lifetime is started synchronously at the application's top level. | Fix: await `RunAsync`; this preserves the endpoint pipeline and enables asynchronous host lifetime management. |

## Verification evidence required before completion

1. Release build and the complete xUnit suite pass.
2. The final Docker target starts as the configured non-root user, accepts a SQLite migration/write, and serves an HTTP response over its internal configured endpoint where applicable.
3. The development Docker target starts with its generated HTTPS certificate; its documented local endpoint is reachable with a development-certificate trust exception during automated smoke verification.
4. Feature-branch CI completes its normal restore, build, test, coverage, scanner, and Docker stages.
5. The next SonarQube Cloud analysis no longer lists the five issue identifiers above. Quality-Gate status and unrelated issue totals are recorded exactly as observed.

## Constraints

- Do not suppress, mark false positive, accept, or otherwise alter these issues in the SonarQube Cloud UI.
- Do not change quality profiles, issue filters, `SONAR_TOKEN`, CI workflow, or any quality-gate threshold in this feature.
- Do not interpret disappearance from the default issue view alone as resolution; the result must be checked against the individual identifiers after CI analysis.
