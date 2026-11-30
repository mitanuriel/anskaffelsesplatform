using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Web.Components.Shared;

internal static class WorkflowLabels
{
    public static string CaseStatusText(CaseStatus status) => status switch
    {
        CaseStatus.GovernanceReview => "Governance review",
        CaseStatus.ManualCoordinationRequired => "Manual coordination required",
        CaseStatus.ReadyToClose => "Ready to close",
        CaseStatus.WaitingForInformation => "Waiting for information",
        _ => status.ToString()
    };

    public static string TaskStatusText(GovernanceTaskStatus status) =>
        status == GovernanceTaskStatus.WaitingForInformation ? "Waiting for information" : status.ToString();

    public static string RoleText(string role) => role switch
    {
        nameof(GovernanceRole.Gdpr) => "GDPR",
        nameof(GovernanceRole.ItSecurity) => "IT Security",
        _ => role
    };

    public static string EventText(string eventType) => eventType switch
    {
        "CaseSubmitted" => "Case submitted",
        "ScreeningStarted" => "Screening started",
        "ScreeningCompleted" => "Screening completed",
        "InformationRequested" => "Information requested",
        "InformationReceived" => "Information received",
        "AllRequiredTasksCompleted" => "All required tasks completed",
        "CaseClosed" => "Case closed",
        _ => eventType
    };
}
