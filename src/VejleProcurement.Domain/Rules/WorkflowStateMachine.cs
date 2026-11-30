using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Domain.Rules;

public static class WorkflowStateMachine
{
    public static void EnsureTransition(CaseStatus current, CaseStatus next)
    {
        if (current == next || !IsAllowed(current, next))
        {
            throw new InvalidOperationException($"The transition from {current} to {next} is not allowed.");
        }
    }

    public static bool IsAllowed(CaseStatus current, CaseStatus next) => (current, next) switch
    {
        (CaseStatus.Draft, CaseStatus.Submitted) => true,
        (CaseStatus.Submitted, CaseStatus.Screening) => true,
        (CaseStatus.Screening, CaseStatus.GovernanceReview) => true,
        (CaseStatus.Screening, CaseStatus.ManualCoordinationRequired) => true,
        (CaseStatus.Screening, CaseStatus.WaitingForInformation) => true,
        (CaseStatus.GovernanceReview, CaseStatus.WaitingForInformation) => true,
        (CaseStatus.GovernanceReview, CaseStatus.ReadyToClose) => true,
        (CaseStatus.WaitingForInformation, CaseStatus.Screening) => true,
        (CaseStatus.WaitingForInformation, CaseStatus.GovernanceReview) => true,
        (CaseStatus.ReadyToClose, CaseStatus.Closed) => true,
        _ => false
    };
}
