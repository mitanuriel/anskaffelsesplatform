# Historical user stories and acceptance criteria

Source: Project draft - Procurement Platform for Vejle Kommune, September 2026, sections 10–11 (pp. 8–10). Transcribed from the supplied English-language PDF excerpt.

**Historical excerpt (non-normative).** The excerpt was translated from Danish into English. Its wording and document-local identifiers are preserved below. The [MVP specification](spec.md) and its later applicable changes define the approved scope. The [traceability review](../../consistency-analysis.md#historical-requirements-traceability) records potential links for reference only.

## User stories

### US 01 Create a procurement case

As a municipal employee, I want to be able to submit a request for an IT acquisition so that the governance process can begin.

### US 02 Follow case status

As an applicant, I want to see the current case status and who is responsible for the next step so that I know what is happening in the process.

### US 03 Perform technical screening

As an architect, I want to be able to perform a technical screening so that relevant risks and governance areas can be identified.

### US 04 Configure the dialogue tree

As an administrator, I want to be able to maintain the questions and rules in the dialogue tree so that the screening can be changed without major code changes.

### US 05 Create governance tasks

As the system, I want to create relevant governance tasks based on screening answers so that the appropriate specialist areas are involved.

### US 06 View the task queue

As a specialist, I want to see my open tasks and their deadlines so that I can prioritise my work.

### US 07 Process a governance task

As a specialist, I want to be able to complete a checklist and attach documentation so that my assessment is recorded.

### US 08 Comment on a case

As an involved user, I want to be able to add comments to a case so that the discussion is consolidated in one place.

### US 09 View all cases

As a coordinator, I want to see all procurement cases and their statuses so that I can identify bottlenecks.

### US 10 View case history

As an involved user, I want to see key status changes so that the progression of the case can be understood.

## Selected acceptance criteria

### AC 01 Form validation

When a user attempts to submit a form with missing mandatory information, the form must be rejected and the missing fields must be highlighted.

### AC 02 Case creation

When a valid form is submitted, exactly one case must be created with a unique case number and the status Submitted.

### AC 03 Persistence of screening answers

When the architect answers a screening question, the answer must be saved and associated with the correct case.

### AC 04 Automatic task creation

When a screening answer matches a configured rule, the relevant governance task must be created exactly once.

### AC 05 Role-based task queue

A user must only be able to see the tasks that their role is permitted to access.

### AC 06 Mandatory checklist

A governance task must not be completed if a mandatory checklist item has not been addressed.

### AC 07 Visible status

The case overview must show the current case status, open tasks, deadlines and responsible roles.

### AC 08 Status history

When a case changes status, the previous status, new status and timestamp must be recorded.
