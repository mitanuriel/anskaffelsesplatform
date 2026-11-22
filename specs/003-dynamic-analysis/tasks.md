# Tasks - dynamic application-security analysis

Tasks are staged to keep runtime scanning safe. Do not configure a scanner, alter CI, or make a finding merge-blocking before its stated approval and baseline check.

- [x] DA-T01 Record the DAST specification, technical plan, safety boundaries, acceptance scenarios, and staged tasks. Check: the documents clearly distinguish planned DAST from the current CI/SonarQube Cloud setup. (DA-01 to DA-12)
- [ ] DA-T02 Obtain owner approval for the reviewed ZAP action/container digest, the separate GitHub Actions workflow, its minimal permissions, report-artifact handling, and the anonymous passive-scan scope. Check: no secret, issue-writing permission, or production/shared target is needed. (DA-01, DA-06, DA-07, DA-12)
- [ ] DA-T03 Prove a disposable scan-target topology on a feature branch: build the final image, use a fresh temporary SQLite path, wait for readiness, and demonstrate scanner reachability through runner loopback or an explicit Docker network. Check: the target is not publicly exposed and cleanup removes all target resources. (DA-02 to DA-05)
- [ ] DA-T04 Add the independent passive-baseline DAST workflow only after DA-T02 and DA-T03 pass. Check: it scans the commit under test, preserves existing CI behaviour, uploads a redacted report, and visibly fails on target/scanner execution errors. (DA-01, DA-05 to DA-08, DA-11, DAC-01 to DAC-03)
- [ ] DA-T05 Run the workflow on a feature pull request and record the baseline findings. Check: each alert is fixed, accepted with evidence, or made a follow-up; no alert is silently ignored. (DA-07, DA-09, DAC-04)
- [ ] DA-T06 Complete the cross-document consistency review after the feature is implemented. Check: constitution, dynamic-analysis spec/plan/tasks, README, CI workflow, logbook, and any triage record describe the same delivered behaviour. (DA-11, DAC-05)
- [ ] DA-T07 Propose any merge-blocking DAST policy only after DA-T05 baseline review and explicit owner approval. Check: the proposal names confirmed severities, exceptions, evidence/triage process, reviewer, and merge effect. (DA-09, DA-10)
- [ ] DA-T08 Consider active, API, or authenticated DAST only through a new approved specification increment. Check: the update defines a safe scope, state-reset plan, test identities or contract inputs, and non-production target. (DA-06)
