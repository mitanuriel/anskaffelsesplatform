using VejleProcurement.Application.Tasks;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Web.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/v1/tasks");

        group.MapGet("/", async (
            GovernanceRole? role,
            TaskWorkflowService taskWorkflowService,
            CancellationToken cancellationToken) =>
        {
            if (role is null)
            {
                return Results.ValidationProblem(
                    new Dictionary<string, string[]> { ["role"] = ["A valid governance role is required."] },
                    title: "Task queue request failed validation.");
            }

            return Results.Ok(await taskWorkflowService.GetOpenQueueAsync(role.Value, cancellationToken));
        });

        group.MapPost("/{taskId:guid}/complete", async (
            Guid taskId,
            TaskWorkflowService taskWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await taskWorkflowService.CompleteAsync(taskId, cancellationToken)));

        group.MapPost("/{taskId:guid}/request-information", async (
            Guid taskId,
            TaskWorkflowService taskWorkflowService,
            CancellationToken cancellationToken) =>
            ToResult(await taskWorkflowService.RequestInformationAsync(taskId, cancellationToken)));

        return endpoints;
    }

    private static IResult ToResult(TaskWorkflowResult result)
        => result.IsSuccess
            ? Results.Ok(result.Task)
            : Results.ValidationProblem(result.Errors, title: "Task completion failed validation.");
}
