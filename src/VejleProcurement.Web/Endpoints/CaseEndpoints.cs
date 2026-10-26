using VejleProcurement.Application.Cases;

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

        return endpoints;
    }
}
