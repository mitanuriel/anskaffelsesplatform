# OWASP ZAP baseline triage record

## Scope

This record receives the first passive, anonymous baseline result from the approved DAST workflow. Scanner alerts are review input, not confirmed vulnerabilities or a merge-blocking policy.

## Approved scan boundary

- Scanner: `ghcr.io/zaproxy/zaproxy@sha256:9624669db72f54d86c4b46a7064518bd9bf79d8c61a4c31befa9923489f328af`.
- Target: the final application image on a dedicated, disposable Docker network with fresh SQLite data inside the target container.
- Data and identity: synthetic data only; no secret, credentials, or authenticated scan.
- Evidence: redacted HTML and JSON reports retained for 14 days.

## Baseline results

No fully successful remote baseline has run yet. Record each alert after the feature pull request workflow completes as fixed, accepted with evidence, or follow-up work.

## Local topology validation — 25 November 2026

The local topology proof is not the feature-pull-request baseline. It verified the target and scanner wiring before CI configuration is relied on:

- The final image build completed with 0 warnings/errors and its image test stage passed 11 domain and 24 integration tests.
- The target used `Data Source=/tmp/vejle-procurement-dast.db` without a volume or published port. The pinned ZAP image reached it only through the dedicated Docker network after the bounded readiness loop.
- The passive baseline completed with ZAP exit code `2`: eight warning categories and no configured failures. The warnings were `X-Content-Type-Options Header Missing`, `Information Disclosure - Suspicious Comments`, `User Controllable HTML Element Attribute (Potential XSS)`, `Non-Storable Content`, `CSP: Failure to Define Directive with No Fallback`, `Permissions Policy Header Not Set`, `Session Management Response Identified`, and `Cross-Origin-Embedder-Policy Header Missing or Invalid`.
- Both reports existed and the sensitive-marker check passed. The validation target, network, SQLite database, and temporary reports were removed afterwards.
- An unreachable target produced ZAP exit code `3`, confirming the workflow's execution-failure path remains visible while unconditional cleanup removes the network.

These observations are not triage dispositions. DA-T05 remains open until the feature pull request executes the actual workflow and its artifact is reviewed.

## Preliminary remote evidence — rerun required

The first feature-pull-request workflow completed the original HTTP topology and uploaded a report, but the PR SonarCloud gate failed on two clear-text internal URL findings and a world-writable report directory. The workflow was changed to the documented self-signed HTTPS target and restricted report ownership.

The first HTTPS workflow run (`45655291537`) reached and scanned the internal target, passed the report-marker check, uploaded the HTML/JSON artifact, and removed the target, network, certificate, and SQLite data. ZAP returned its informational warning result with these 11 categories: `Cookie Without Secure Flag`, `Re-examine Cache-control Directives`, `X-Content-Type-Options Header Missing`, `Information Disclosure - Suspicious Comments`, `User Controllable HTML Element Attribute (Potential XSS)`, `Strict-Transport-Security Header Not Set`, `Non-Storable Content`, `CSP: Failure to Define Directive with No Fallback`, `Permissions Policy Header Not Set`, `Session Management Response Identified`, and `Cross-Origin-Embedder-Policy Header Missing or Invalid`.

That run intentionally failed overall because the workflow attempted to remove ZAP's extra `zap.yaml` from a scanner-owned directory after the scan. This is a visible workflow failure, not a clean result. The corrected workflow leaves that unuploaded file in the disposable runner workspace, restricts both redaction and upload to the approved HTML/JSON reports, and is awaiting a rerun before alert dispositions are recorded.
