# OWASP ZAP baseline triage record

## Scope

This record receives the first passive, anonymous baseline result from the approved DAST workflow. Scanner alerts are review input, not confirmed vulnerabilities or a merge-blocking policy.

## Approved scan boundary

- Scanner: `ghcr.io/zaproxy/zaproxy@sha256:9624669db72f54d86c4b46a7064518bd9bf79d8c61a4c31befa9923489f328af`.
- Target: the final application image on a dedicated, disposable Docker network with fresh SQLite data inside the target container.
- Data and identity: synthetic data only; no secret, credentials, or authenticated scan.
- Evidence: redacted HTML and JSON reports retained for 14 days.

## Baseline results

The verified baseline is PR #26, commit `78c08894e6b7bc17d8e4359f9622b915b89803a4`, workflow run `45656422735`. The workflow completed successfully on 25 November 2026, including HTTPS readiness, passive scanning, sensitive-marker review, HTML/JSON artifact upload, and unconditional target/network/certificate cleanup. Its 14-day artifact is `dast-zap-baseline-45656422735`; the downloaded artifact passed the same sensitive-marker review.

| ZAP reference | Risk / instances | Disposition | Evidence-based rationale or follow-up |
| --- | --- | --- | --- |
| `10055-13` | Medium (High) / 2 | Follow-up `DA-F01` | CSP header policy has not been designed for the Blazor runtime. |
| `10055-4` | Medium (High) / 2 | Follow-up `DA-F01` | CSP header policy has not been designed for the Blazor runtime. |
| `10055-5` | Medium (High) / 2 | Follow-up `DA-F01` | CSP header policy has not been designed for the Blazor runtime. |
| `10055-6` | Medium (High) / 2 | Follow-up `DA-F01` | CSP header policy has not been designed for the Blazor runtime. |
| `10011` | Low (Medium) / 1 | Follow-up `DA-F04` | The alert names the ASP.NET antiforgery cookie. Its final secure-transport policy requires the future real authentication/session design; changing it is outside this anonymous MVP scan. |
| `90004-1` | Low (Medium) / 5 | Follow-up `DA-F02` | Cross-origin resource policy needs an application-level interoperability decision. |
| `90004-2` | Low (Medium) / 2 | Follow-up `DA-F02` | Cross-origin embedder policy needs an application-level interoperability decision. |
| `90004-3` | Low (Medium) / 2 | Follow-up `DA-F02` | Cross-origin opener policy needs an application-level interoperability decision. |
| `10063-1` | Low (Medium) / 5 | Follow-up `DA-F03` | Permissions policy has not been defined for this prototype. |
| `10035-1` | Low (High) / 5 | Accepted for the disposable DAST target | The scanner runs with `ASPNETCORE_ENVIRONMENT=Development`, where the application intentionally does not emit HSTS; the target has a fresh self-signed certificate, no public port, and is destroyed after the run. This is not a production HSTS acceptance. |
| `10021` | Low (Medium) / 5 | Follow-up `DA-F05` | `X-Content-Type-Options` needs an explicit response-header policy and test. |
| `10027` | Informational (Medium) / 1 | Accepted for this baseline | The instance is the framework-generated `ReconnectModal...razor.js` comment and contains no application secret or municipal data. |
| `10049-1` | Informational (Medium) / 5 | Accepted for this baseline | The instance is the dynamic root response's deliberate `no-store` directive. |
| `10015` | Informational (Low) / 1 | Accepted for this baseline | The instance is the root response's `no-cache, no-store, max-age=0` header; no sensitive data is cached. |
| `10112` | Informational (Medium) / 1 | Accepted for this baseline | Detection is based on the antiforgery cookie, not a real authenticated user session; authentication testing is out of scope. |
| `10049-3` | Informational (Medium) / 3 | Accepted for this baseline | The instance is the static framework `ReconnectModal...razor.js` asset with a long-lived cache header. |
| `10031` | Informational (Low) / 1 | Follow-up `DA-F06` | The passive alert is on the Blazor form handler POST with no evidence value. It is not treated as confirmed XSS; review the relevant server validation and output-encoding paths before a disposition. |

## Local topology validation — 25 November 2026

The local topology proof is not the feature-pull-request baseline. It verified the target and scanner wiring before CI configuration is relied on:

- The final image build completed with 0 warnings/errors and its image test stage passed 11 domain and 24 integration tests.
- The target used `Data Source=/tmp/vejle-procurement-dast.db` without a volume or published port. The pinned ZAP image reached it only through the dedicated Docker network after the bounded readiness loop.
- The passive baseline completed with ZAP exit code `2`: eight warning categories and no configured failures. The warnings were `X-Content-Type-Options Header Missing`, `Information Disclosure - Suspicious Comments`, `User Controllable HTML Element Attribute (Potential XSS)`, `Non-Storable Content`, `CSP: Failure to Define Directive with No Fallback`, `Permissions Policy Header Not Set`, `Session Management Response Identified`, and `Cross-Origin-Embedder-Policy Header Missing or Invalid`.
- Both reports existed and the sensitive-marker check passed. The validation target, network, SQLite database, and temporary reports were removed afterwards.
- An unreachable target produced ZAP exit code `3`, confirming the workflow's execution-failure path remains visible while unconditional cleanup removes the network.

These local observations do not replace the verified remote baseline above.

## Follow-up passive scan — 1 December 2026

[PR #47 passive run](https://github.com/mitanuriel/anskaffelsesplatform/actions/runs/46735573953) scanned commit `883641ac82193a574c112f12da174b4b9c67f05a`. The final image built, the disposable HTTPS target reached readiness, and passive scanning, sensitive-marker review, artifact upload, and cleanup succeeded. The downloaded JSON report contained nine alert references.

| ZAP reference | Instances | Disposition and evidence |
|---|---:|---|
| `10055-13`, `10055-4`, `10055-5`, `10055-6` | 0 | Fixed under DA-F01. The report omits the original CSP findings. Integration tests assert one response policy with a fresh nonce matching the generated import map. Chrome verified intake and the same-origin Blazor circuit. |
| `90004-1`, `90004-2`, `90004-3` | 0 | Fixed under DA-F02. The report omits the original cross-origin header findings. Integration tests assert the resource, embedder, and opener policies. |
| `10063-1` | 0 | Fixed under DA-F03. The report omits the missing Permissions-Policy finding. Integration tests verify restricted camera and microphone access. |
| `10021` | 0 | Fixed under DA-F05. The report omits the missing content-type options finding. Integration tests verify `nosniff`. |
| `10011` | 1 | Deferred beyond the exam under D-18 and DA-F04. The finding identifies the framework’s antiforgery cookie. Revisit it with identity, session and transport design before real use. |
| `10035-1` | 5 | Accepted for the isolated Development target. The original boundary and rationale for HSTS still apply. |
| `10027` | 1 | Accepted. The reported text is a reconnect-script comment about reloading the page. |
| `10109` | 5 | Accepted as informational framework detection. The instances identify the Blazor reconnect modal's Reload link. |
| `10049-1`, `10015` | 5 each | Accepted. The observed dynamic responses specify `no-store` or `no-cache, no-store, max-age=0`. |
| `10112` | 1 | Accepted as informational antiforgery detection in the anonymous prototype. |
| `10049-3` | 4 | Accepted. Long-lived caching applies to fingerprinted JavaScript and CSS assets. |
| `10031` | 1 | DA-F06 reviewed and accepted as an informational signal. The reported location is the `_handler` field on POST `/cases/new`, with no evidence value. The form name is fixed in `NewCase.razor`. The page uses server-side submission validation and Razor renders the stored case name as literal text. The integration test and Chrome synthetic intake exercise this display path. |

## Superseded remote evidence

The first feature-pull-request workflow completed the original HTTP topology and uploaded a report, but the PR SonarCloud gate failed on two clear-text internal URL findings and a world-writable report directory. The workflow was changed to the documented self-signed HTTPS target and restricted report ownership.

The first HTTPS workflow run (`45655291537`) reached and scanned the internal target, passed the report-marker check, uploaded the HTML/JSON artifact, and removed the target, network, certificate, and SQLite data. ZAP returned its informational warning result with these 11 categories: `Cookie Without Secure Flag`, `Re-examine Cache-control Directives`, `X-Content-Type-Options Header Missing`, `Information Disclosure - Suspicious Comments`, `User Controllable HTML Element Attribute (Potential XSS)`, `Strict-Transport-Security Header Not Set`, `Non-Storable Content`, `CSP: Failure to Define Directive with No Fallback`, `Permissions Policy Header Not Set`, `Session Management Response Identified`, and `Cross-Origin-Embedder-Policy Header Missing or Invalid`.

That run intentionally failed overall because the workflow attempted to remove ZAP's extra `zap.yaml` from a scanner-owned directory after the scan. This is a visible workflow failure, not a clean result. The corrected workflow leaves that unuploaded file in the disposable runner workspace and restricts both redaction and upload to the approved HTML/JSON reports. The successful run recorded above supersedes this attempt.
