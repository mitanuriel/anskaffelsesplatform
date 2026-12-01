using VejleProcurement.Web.Components;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using VejleProcurement.Application.Cases;
using VejleProcurement.Application.Documents;
using VejleProcurement.Application.Screening;
using VejleProcurement.Application.Tasks;
using VejleProcurement.Application.Time;
using VejleProcurement.Infrastructure.DependencyInjection;
using VejleProcurement.Infrastructure.Persistence;
using VejleProcurement.Infrastructure.Repositories;
using VejleProcurement.Web.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddProcurementInfrastructure(
    builder.Configuration.GetConnectionString("Procurement") ?? "Data Source=vejle-procurement.db");
builder.Services.AddScoped<IProcurementCaseStore, EfProcurementCaseStore>();
builder.Services.AddScoped<ICaseWorkflowStore, EfCaseWorkflowStore>();
builder.Services.AddScoped<IDocumentReferenceStore, EfDocumentReferenceStore>();
builder.Services.AddScoped<CaseSubmissionService>();
builder.Services.AddScoped<CaseQueryService>();
builder.Services.AddScoped<CaseWorkflowService>();
builder.Services.AddScoped<DocumentReferenceService>();
builder.Services.AddScoped<IScreeningWorkflowStore, EfScreeningWorkflowStore>();
builder.Services.AddScoped<ScreeningWorkflowService>();
builder.Services.AddScoped<ScreeningTaskSummaryService>();
builder.Services.AddScoped<ITaskWorkflowStore, EfTaskWorkflowStore>();
builder.Services.AddScoped<TaskWorkflowService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<ICaseNumberGenerator, GuidCaseNumberGenerator>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
    if (dbContext.Database.IsRelational())
    {
        await dbContext.Database.MigrateAsync();
    }
    else
    {
        await dbContext.Database.EnsureCreatedAsync();
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.Use(async (context, next) =>
{
    context.Response.OnStarting(() =>
    {
        var headers = context.Response.Headers;
        headers["Cross-Origin-Embedder-Policy"] = "require-corp";
        headers["Cross-Origin-Opener-Policy"] = "same-origin";
        headers["Cross-Origin-Resource-Policy"] = "same-origin";
        headers["Permissions-Policy"] =
            "accelerometer=(), autoplay=(), camera=(), display-capture=(), geolocation=(), gyroscope=(), " +
            "magnetometer=(), microphone=(), payment=(), usb=()";
        headers.XContentTypeOptions = "nosniff";
        return Task.CompletedTask;
    });

    await next();
});

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode(options => options.ContentSecurityFrameAncestorsPolicy = "'none'");
app.MapCaseEndpoints();
app.MapTaskEndpoints();

await app.RunAsync();

public partial class Program;
