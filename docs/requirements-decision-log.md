# Requirements and decisions

## Evidence hierarchy

The two-page project description defines the required platform and technology stack. The use-case document supplies the business problem. Stakeholder answers clarify priority and uncertainty. The draft is a useful proposal, but it is not proof that an unconfirmed workflow or business rule is final.

## Confirmed needs

| ID | Need | Evidence |
| --- | --- | --- |
| R-01 | A structured entry point must replace the fragmented intake of forms, email, phone, and meetings. | Project description and use case |
| R-02 | Cases, screening answers, tasks, statuses, comments, and document information must be retained together. | Project description |
| R-03 | Architecture performs technical screening through a configurable dialog tree. | Project description |
| R-04 | Screening must create relevant governance tasks with deadlines, checklists, and evidence requirements. | Project description |
| R-05 | Applicant, specialist, and coordinator views must make current state, outstanding work, and responsibility clear. | Project description and use case |
| R-06 | Staff initials are important. Department/location and supplier are desired intake data; not every applicant can complete every field. | Stakeholder answers |
| R-07 | VK IT needs administrative access; other departments need a superuser for task management. | Stakeholder answers |
| R-08 | The status model is not fixed; transparency is a high stakeholder priority. | Stakeholder answers |
| R-09 | Required stack: Blazor, ASP.NET Core Web API, EF Core, SQLite for development, xUnit. | Project description |

## Prototype decisions

| ID | Decision | Reason and impact |
| --- | --- | --- |
| D-01 | Use an Interactive Server Blazor Web App and minimal API endpoints in one host. | Meets the specified stack with less deployment complexity in two days. |
| D-02 | Require applicant initials, system name, and purpose; retain department/location, supplier, data categories, budget, and timeline as optional at first intake. | Balances the mandated structured form with stakeholder guidance that users may not know all details. |
| D-03 | Use a seeded demo dialog tree and routing rules. | The real tree was not supplied. Rules must be clearly marked as examples, not municipal policy. |
| D-04 | Use these provisional case statuses: Draft, Submitted, Screening, Governance review, Waiting for information, Ready to close, Closed. | Mirrors the draft's proposed model while preserving a single documented assumption. |
| D-05 | Assign MVP tasks to a role, not a named person. | Stakeholders confirmed the need for admin and departmental superuser access but did not fix individual assignment. |
| D-06 | Use a selectable demo persona (Applicant, Architect, GDPR, Security, Legal, Finance, Procurement, Administrator) rather than real authentication. | A safe way to demonstrate role views with synthetic data; explicitly non-production. |
| D-07 | Store a document reference (name, type, URL/identifier) instead of binary file upload. | Demonstrates traceability without implementing unsafe or time-consuming file handling. |
| D-08 | Generate one required, seeded prototype checklist item with each rule-created task. The GDPR task includes a DPIA assessment item; all checklist text is demonstration-only. | The supplied rules did not include full checklists, but the course specification requires task/checklist creation. Keeping the template on the seeded rule makes the assumption visible and replaceable. |
| D-09 | Adopt a staged SonarQube Cloud and coverage-analysis feature in `specs/changes/002-static-analysis`. Use the existing Coverlet collector to create OpenCover reports and run SonarScanner in CI; establish a baseline before proposing any repository-specific threshold. | The project owner configured the external service, CI-based analysis, and secret. PR #6 produced a linked passing quality-gate result, but its `0.0%` new-code coverage concerns configuration/documentation lines, not application code. The branch configuration preserves existing build, test, and container evidence while making scanner failures visible. |
| D-10 | Define a staged DAST feature in `specs/changes/003-dynamic-analysis`, beginning only with a passive OWASP ZAP baseline scan of a disposable, non-production runtime target. Keep it separate from existing CI, use synthetic data only, and defer active scanning and merge enforcement. On 25 November 2026, the owner approved the pinned official ZAP image, separate `contents: read` workflow, dedicated Docker network, disposable HTTPS target, and 14-day redacted-report policy. | Runtime testing provides an independent signal for exposed application behaviour that source analysis cannot prove. The delivered initial workflow has no GitHub secret, issue-writing permission, public target, active/authenticated scan, or severity-based merge policy; later modes and enforcement still require a separate decision. |
| D-11 | Implement the existing provisional Waiting for information/Closed state model as a demo workflow. An Architect request returns to Screening when the Applicant marks information supplied; a Specialist request pauses the requesting task and returns to Governance review when supplied; the demo Administrator closes only a Ready to close case. | Resolves the documented but previously unreachable state-model paths without representing the actors, statuses, or task-pausing policy as approved municipal policy. Real authorization remains out of scope. |
| D-12 | Defer general case and task comments from the course MVP. Retain only the already implemented optional context attached to an individual screening answer; it is not a general comment facility. | Resolves C-04 without erasing the original retained-data need. A future comments increment must define scope, authorship/visibility, retention, API/UI behaviour, and real authorization before implementation. |
| D-13 | Support SQLite only as the persistence provider for this course prototype. | Resolves C-09 by making the actual EF Core SQLite implementation the declared prototype boundary. SQL Server portability, provider configuration, and migration compatibility require a separate approved and verified increment. |
| D-14 | Add a deterministic, offline consistency gate to the existing CI workflow. It validates declared structural specification relationships and fails the workflow on violations. | The owner approved this quality gate for push, pull-request, and manual workflow runs. It uses no AI, secret, token, external service, or Sonar-policy change, and it does not replace human semantic consistency review. |
| D-15 | Keep FR-01 as a single submission. The intake form holds unsaved data, and the domain's Draft state is transient. Applicants can view submitted cases. Saving and reopening an unsubmitted draft, editing submitted intake details, and reopening a case are outside the course MVP. | Owner clarification on 1 December 2026. The existing information-request response remains part of FR-014. |
| D-16 | Remove the shared prototype boundary banner. Keep the compact Prototype label in the header and the existing explanations on the screens that use demo personas or seeded rules. | Owner request on 3 December 2026. Updates the presentation required by MA-01 and MAC-01. |

| D-17 | Use the existing Sonar way quality gate for exam project review. It checks at least 80% coverage on new code where Sonar applies the condition. | A failed gate pauses feature merge for review and remediation. Overall coverage remains a reported metric. Use Sonar’s existing small-change handling and add no project-specific exceptions or GitHub branch rules. See SA-T07. |
| D-18 | Keep real login, session design, and antiforgery-cookie policy changes outside the exam prototype. | Demo personas suffice for the synthetic-data walkthrough. ZAP alert `10011` remains recorded under deferred DA-F04. Revisit it if the project moves toward real users. |

## Open questions to validate later

1. Which exact intake fields are mandatory beyond staff initials?
2. What are the actual dialog-tree questions, answer choices, and conditional branches?
3. Which answer causes which role(s), checklist(s), deadline(s), and document requirements?
4. What final statuses, transitions, and closure authority are used in practice?
5. Should a superuser only manage tasks or also manage cases in their department?
6. What does AFA mean in this process, and when are AFA/DPIA required?
7. Is a document reference sufficient for the course demo, or is upload explicitly required?
