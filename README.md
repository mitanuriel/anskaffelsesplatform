# Vejle Kommune IT Agendas

An exam prototype for the AI Spec-Driven Development course. An applicant submits an IT acquisition request, an Architect screens it, and seeded rules create specialist tasks with deadlines and checklists. The case page shows status, next responsibility, and history. After all required tasks are complete, the demo Administrator can close the case.

The app uses Blazor, ASP.NET Core Web API, EF Core, SQLite, and xUnit. Use synthetic data. The role selector and screening rules are for the demo.

## Run locally

Install the **.NET 10 SDK**. From the project folder containing `VejleProcurement.sln`, run:

```sh
dotnet run --project src/VejleProcurement.Web/VejleProcurement.Web.csproj --urls http://127.0.0.1:5087
```

Open [IT Agendas](http://127.0.0.1:5087). The first run creates the local SQLite database. Cases persist between runs. Press **Ctrl+C** in the terminal to stop the app.

## Try the workflow

1. Choose **New case**. Enter synthetic initials such as `QA`, a system name, and a purpose. Submit the case.
2. Open **Architect screening**. Answer **Yes** to personal data and external supplier, and **No** to sensitive information and the demo budget threshold. Click **Complete screening** to create GDPR and Procurement tasks.
3. Open **Tasks** and switch between the **GDPR** and **Procurement** queues. For each task, tick its required checklist item and click **Complete task**.
4. Return to your case. After both tasks are complete, it shows **Ready to close**. Open it from **Admin** and click **Close case** to see the closure in the case history.

## Run the tests

```sh
dotnet test VejleProcurement.sln
```

For assessment evidence, see the [MVP specification](specs/archive/mvp/spec.md), [requirements and decisions](docs/requirements-decision-log.md), and [coverage matrix](specs/consistency-analysis.md).
