# SonarQube Cloud finding triage record

## Status

SA-T09 through SA-T13 are complete. The source/configuration changes for the five baseline findings passed local build, test, final-image, non-root, SQLite-write, and development-HTTPS checks. PR #11's first analysis verified the baseline findings were absent but exposed two Medium Maintainability findings caused by the certificate configuration exports. The all-caps remediation passed a local development-image HTTPS smoke test, then PR #11's second analysis passed its Quality Gate with 0 new issues, 0 accepted issues, 0 Security Hotspots, `66.7%` coverage on new code, and `0.0%` duplication on new code. PR #14 verified the focused non-relational startup test in both normal CI runs and passed its SonarQube Cloud Quality Gate with 0 new issues, 0 accepted issues, and 0 Security Hotspots. After the owner merged release PR #16, the `main` SonarQube Cloud check passed its Quality Gate with `100.0%` coverage on new code. This record does not change finding status, the quality profile, CI configuration, or any coverage threshold.

## Post-release main result and coverage follow-up

After release PR #13 reached `main`, SonarQube Cloud showed 0 open Security issues, 0 open Reliability issues, 25 open Maintainability issues, `70.9%` overall coverage, and no Security Hotspots. The Quality Gate failed only because Sonar way requires at least `80.0%` coverage on new code and the three new startup lines in `Program.cs` measured `66.7%`: `MigrateAsync` was covered, while the non-relational `EnsureCreatedAsync` path at `Program.cs:48` was not.

SA-T13 adds a test-only EF Core InMemory provider and an application factory that uses it. Its focused test proves startup selects the non-relational provider and finds seeded `ScreeningQuestions` after startup, which requires the real `EnsureCreatedAsync` path to have run. The local OpenCover report records `vc="2"` for `Program.cs:48`. PR #14's two normal CI runs passed and its SonarQube Cloud Quality Gate reported 0 new issues, 0 accepted issues, and 0 Security Hotspots. Its `0.0%` coverage on new code is expected because the pull request changes only test/documentation code and Sonar measures new application code relative to `develop`; it does not reclassify the already-released `Program.cs` lines. After the owner merged release PR #16, the `main` SonarQube Cloud check passed its Quality Gate with `100.0%` coverage on new code, confirming that the original gate condition is resolved. The change neither lowers the configured Sonar condition nor adds a repository-specific coverage threshold; SA-T07 remains open.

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

## Findings introduced by the first remediation analysis

The first PR analysis for `feature/sonar-triage` (PR #11) passed its Quality Gate, reported no new Security or Reliability issues, and showed the five baseline identifiers above as absent from its new-code issue result. It also reported the following two new Maintainability findings. They were remediated in commit `c687bfb`, and the second PR analysis reported 0 new issues.

| ID | Sonar issue | Category / severity | Location | Code-path assessment | Planned disposition |
| --- | --- | --- | --- | --- | --- |
| ST-06 | `AaH_uFfBMDFofecq3csU` — `ASPNETCORE_Kestrel__Certificates__Default__Path` should use ALL_CAPS naming | Maintainability / Medium | `scripts/container-start.sh:12` | The ASP.NET Core configuration environment-variable key uses the documented mixed-case spelling. On Linux, .NET configuration keys are case-insensitive, so an all-caps spelling preserves the mapped Kestrel configuration path. | Fix: change the exported key to `ASPNETCORE_KESTREL__CERTIFICATES__DEFAULT__PATH`; rerun the development-container HTTPS smoke test and Sonar analysis. |
| ST-07 | `AaH_uFfBMDFofecq3csV` — `ASPNETCORE_Kestrel__Certificates__Default__Password` should use ALL_CAPS naming | Maintainability / Medium | `scripts/container-start.sh:13` | The same mixed-case convention issue affects the ephemeral certificate-password configuration key. The generated value is not logged. | Fix: change the exported key to `ASPNETCORE_KESTREL__CERTIFICATES__DEFAULT__PASSWORD`; preserve non-logging and rerun the development-container HTTPS smoke test and Sonar analysis. |

## Verification evidence required before completion

1. Release build and the complete xUnit suite pass.
2. The final Docker target starts as the configured non-root user, accepts a SQLite migration/write, and serves an HTTP response over its internal configured endpoint where applicable.
3. The development Docker target starts with its generated HTTPS certificate; its documented local endpoint is reachable with a development-certificate trust exception during automated smoke verification.
4. Both feature-branch CI cycles completed their normal restore, build, test, coverage, scanner, and Docker stages in their `push` and `pull_request` runs for PR #11.
5. The second SonarQube Cloud analysis no longer lists the five baseline identifiers or the two introduced Maintainability identifiers above: it passed with 0 new issues, 0 accepted issues, and 0 Security Hotspots. Its `66.7%` coverage-on-new-code and `0.0%` duplication-on-new-code results are recorded observations, not thresholds.

## Constraints

- Do not suppress, mark false positive, accept, or otherwise alter these issues in the SonarQube Cloud UI.
- Do not change quality profiles, issue filters, `SONAR_TOKEN`, CI workflow, or any quality-gate threshold in this feature.
- Do not interpret disappearance from the default issue view alone as resolution; the result must be checked against the individual identifiers after CI analysis.

## Feature 006 PR findings

| Analysis | Sonar issue | Location at detection | Disposition |
| --- | --- | --- | --- |
| PR #30, `436d7a1` | `AaIs3eFhflkVjdWNJXCO`, generate the fixed test regex at compile time | `tests/VejleProcurement.IntegrationTests/Cases/CaseNavigationPageTests.cs:22` | The route test uses a generated regex. The finding was absent from the next PR analysis. |
| PR #30, `8ca9c41` | `AaIs4ulkk_XajyhhLQWC`, clarify the assertion on the form model | `tests/VejleProcurement.IntegrationTests/Cases/CaseLifecyclePageWorkflowTests.cs:46` | Check the condition the test needs with `Assert.NotNull`. The type guard was redundant because every model is assignable to `object`. |

## Release PR #31 findings

| Sonar issue | Location at detection | Remediation |
| --- | --- | --- |
| `AaIs67jbVuk4xB5JKASe`, limit regex execution time | `CaseSubmissionService.cs:12` | Configure a 250 ms match timeout. A timeout returns a field validation error. |
| `AaIs67jbVuk4xB5JKASf`, generate the regex at compile time | `CaseSubmissionService.cs:12` | Use `GeneratedRegex` with the existing initials pattern and culture option. |
| `AaIs67k2Vuk4xB5JKASg`, clarify the form-model assertion | `CaseLifecyclePageWorkflowTests.cs:46` | Bring forward the null check from the frontend follow-up. |
