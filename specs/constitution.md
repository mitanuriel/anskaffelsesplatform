# Constitution for the course prototype

## Purpose

Build a small but working prototype that proves a single acquisition-governance workflow and makes its decisions inspectable. The repository is evidence of spec-driven development, not a claim that artificial-intelligence output is correct by default.

## Principles

### 1. Specification before implementation

Every feature begins with a behavioural specification, acceptance scenarios, an implementation plan, and small tasks. Code must link to the requirement or acceptance criterion it satisfies. A change to behaviour changes the spec first.

### 2. One demonstrable vertical slice

The non-negotiable demo is: submit case -> screen case -> create tasks -> complete a checklist -> view the changed case state. Nice-to-have features may not delay this route.

### 3. Make uncertainty explicit

Unknown municipal rules are recorded as assumptions or open questions. The prototype must never represent seeded dialog-tree questions, routing rules, status names, or document requirements as approved Vejle Kommune policy.

### 4. Deterministic domain rules

Workflow decisions must be expressed in ordinary code and tested. A screening answer must produce the same routing result every time. AI may help propose code or tests, but it must not decide case routing at runtime.

### 5. Evidence over agent confidence

AI-generated code requires a review against the spec, compiler/build feedback, and relevant automated tests. Prompts, generated changes, decisions, and test results must be summarised in the implementation log or commit messages.

### 6. Independent quality signals

Builds and behaviour tests are necessary but do not reveal every maintainability, duplication, coverage, potential-bug, security-hotspot, configuration, or runtime-exposure risk in AI-assisted code. Where a quality-analysis feature is adopted, static analysis, coverage reporting, and safe non-production dynamic analysis provide additional review signals. They never replace specification review, code review, tests, manual flow checks, or security design. A baseline and explicit approval are required before a repository-specific threshold or DAST finding becomes an enforced quality gate.

### 7. Safe prototype data

Use synthetic cases and personas only. Do not add secrets to Git. Do not add real municipal personal data. A demo role selector is not authentication and must be labelled accordingly.

### 8. Small, reviewable changes

Each task should change one concern, include a check, and avoid unrelated refactoring. Do not start parallel implementation until contracts, domain vocabulary, test command, and file ownership are fixed.

### 9. Owner-controlled release boundary

The agent autonomously handles feature branches and their integration into `develop`: creating branches, pushing reviewed commits, opening pull requests, and merging only after the required CI checks pass. The project owner controls release pull requests from `develop` to `main` and alone merges them. The agent may create or update one only when the owner explicitly delegates that identified action in the current task; it must never merge it or alter branch/auto-merge settings to bypass this boundary.

### 10. Minimal, recoverable branch set

`main` and `develop` are permanently undeletable both locally and remotely, without exception or owner override. After a verified feature-to-`develop` merge, the agent removes a remote `feature/*` branch and all local tracking copies only after confirming that no unpublished commits, open pull request, or owner-retention instruction remains. Feature branches remain while active and unmerged or when the owner explicitly retains them.

## Quality gates

Before a task is marked complete:

1. Its relevant acceptance criterion can be traced to a test or a written manual check.
2. The code compiles and the relevant test suite passes.
3. The UI has clear validation/error text for the affected user action.
4. Prototype assumptions remain visible to the viewer.
5. The decision log is updated if scope or behaviour changed.
6. For an adopted cross-cutting quality feature, its configured evidence is run and the result is recorded. A coverage percentage or quality threshold is not claimed before its baseline and policy have been approved.
7. When a change affects specifications, delivery infrastructure, or governance rules, the affected constitution, specification, plan, tasks, README, and logbook are checked for consistency.

