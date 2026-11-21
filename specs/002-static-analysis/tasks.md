# Tasks - static analysis and coverage evidence

Tasks are intentionally staged. Completing documentation or a baseline does not mean a quality gate is enforced.

- [x] SA-T01 Record the static-analysis specification, technical plan, staged implementation sequence, and current-state evaluation. Check: planned behaviour is explicitly separated from the delivered CI/Docker behaviour. (SA-01 to SA-09)
- [x] SA-T02 Confirm SonarQube Cloud project ownership, GitHub connection, CI-based analysis, and secure `SONAR_TOKEN` secret. Check: token is never committed or exposed. (SA-04)
- [x] SA-T03 Inspect existing test dependencies and select a supported coverage collector/report format. The selected implementation is the existing `coverlet.collector` 6.0.4 with `tests/coverlet.runsettings` producing OpenCover XML; no package was added. Check: the local full test run produced importable reports; CI verification remains part of SA-T04. (SA-01, SA-03)
- [x] SA-T04 Add coverage collection and SonarScanner execution to the CI workflow on `feature/sonarcloud-ci`. Check: scanner runs after restore, Release build, and tests; failures are visible. (SA-02, SA-03, SA-04, SA-07)
- [x] SA-T05 Open a feature pull request to `develop` and verify the analysis result is linked to the commit and pull request. Check: existing build/test/container checks and analysis check all report their true state. PR #6's GitHub SonarQube Cloud report records a passing quality gate for the analysed commit. (SA-05, SAC-01, SAC-02)
- [x] SA-T06 Record the first baseline and triage findings as fixed, accepted with rationale, or follow-up work. Check: no unapproved threshold is presented as achieved or enforced. PR #6 baseline: passing quality gate; 0 new issues, 0 accepted issues, 0 security hotspots, `0.0%` new-code coverage, and `0.0%` new-code duplication. It is a configuration-only measurement, not overall application coverage; no findings require triage. (SA-06, SA-08, SAC-03)
- [ ] SA-T07 Propose any quality-gate threshold only after baseline review and owner approval. Check: the proposal identifies new-code versus overall-code scope, exceptions, and merge effect. (SA-06)
- [ ] SA-T08 Perform the final consistency review across constitution, specifications, plan, tasks, README, CI workflow, and logbook. Check: all active claims match the delivered configuration. (SA-09, SAC-05)
