using VejleProcurement.Application.Cases;
using VejleProcurement.Application.Screening;

namespace VejleProcurement.Web.Endpoints;

public static class CaseEndpoints
{
    public static IEndpointRouteBuilder MapCaseEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/cases");

        group.MapPost("/", async (
            CreateProcurementCaseCommand command,
            CaseSubmissionService submissionService,
            CancellationToken cancellationToken) =>
        {
            var result = await submissionService.SubmitAsync(command, cancellationToken);
            return result.IsSuccess
                ? Results.Created($"/api/v1/cases/{result.Case!.Id}", result.Case)
                : Results.ValidationProblem(result.Errors, title: "Case submission failed validation.");
        });

        group.MapGet("/", async (
            CaseQueryService caseQueryService,
            CancellationToken cancellationToken) =>
            Results.Ok(await caseQueryService.GetSummariesAsync(cancellationToken)));

        group.MapGet("/{caseId:guid}", async (
            Guid caseId,
            CaseQueryService caseQueryService,
            CancellationToken cancellationToken) =>
        {
            var procurementCase = await caseQueryService.GetByIdAsync(caseId, cancellationToken);
            return procurementCase is null ? Results.NotFound() : Results.Ok(procurementCase);
        });

        group.MapPost("/{caseId:guid}/screening/start", async (
            Guid caseId,
            ScreeningWorkflowService screeningWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await screeningWorkflowService.StartAsync(caseId, cancellationToken)));

        group.MapPost("/{caseId:guid}/screening/request-information", async (
            Guid caseId,
            ScreeningWorkflowService screeningWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await screeningWorkflowService.RequestInformationAsync(caseId, cancellationToken)));

        group.MapGet("/{caseId:guid}/screening", async (
            Guid caseId,
            ScreeningWorkflowService screeningWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await screeningWorkflowService.GetAsync(caseId, cancellationToken)));

        group.MapPut("/{caseId:guid}/screening/answers", async (
            Guid caseId,
            SaveScreeningAnswersCommand command,
            ScreeningWorkflowService screeningWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await screeningWorkflowService.SaveAnswersAsync(caseId, command, cancellationToken)));

        group.MapPost("/{caseId:guid}/screening/complete", async (
            Guid caseId,
            ScreeningWorkflowService screeningWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await screeningWorkflowService.CompleteAsync(caseId, cancellationToken)));

        group.MapPost("/{caseId:guid}/information-supplied", async (
            Guid caseId,
            CaseWorkflowService caseWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await caseWorkflowService.MarkInformationSuppliedAsync(caseId, cancellationToken)));

        group.MapPost("/{caseId:guid}/close", async (
            Guid caseId,
            CaseWorkflowService caseWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await caseWorkflowService.CloseAsync(caseId, cancellationToken)));

        return endpoints;
    }

    private static IResult ToResult(ScreeningWorkflowResult result)
        => result.IsSuccess
            ? Results.Ok(result.Session)
            : Results.ValidationProblem(result.Errors, title: "Screening request failed validation.");

    private static IResult ToResult(CaseWorkflowResult result)
        => result.IsSuccess
            ? Results.Ok(new { result.Status })
            : Results.ValidationProblem(result.Errors, title: "Case workflow request failed validation.");
}
