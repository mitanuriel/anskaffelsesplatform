using Microsoft.EntityFrameworkCore;
using VejleProcurement.Domain.Configuration;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Domain.Rules;

namespace VejleProcurement.Infrastructure.Persistence;

public sealed class ProcurementDbContext(DbContextOptions<ProcurementDbContext> options) : DbContext(options)
{
    public DbSet<ProcurementCase> Cases => Set<ProcurementCase>();
    public DbSet<GovernanceTask> GovernanceTasks => Set<GovernanceTask>();
    public DbSet<DocumentReference> DocumentReferences => Set<DocumentReference>();
    public DbSet<ScreeningSession> ScreeningSessions => Set<ScreeningSession>();
    public DbSet<ScreeningQuestion> ScreeningQuestions => Set<ScreeningQuestion>();
    public DbSet<RoutingRule> RoutingRules => Set<RoutingRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProcurementCase>(entity =>
        {
            entity.ToTable("ProcurementCases");
            entity.HasKey(caseItem => caseItem.Id);
            entity.Property(caseItem => caseItem.CaseNumber).HasMaxLength(32).IsRequired();
            entity.HasIndex(caseItem => caseItem.CaseNumber).IsUnique();
            entity.Property(caseItem => caseItem.ApplicantInitials).HasMaxLength(12).IsRequired();
            entity.Property(caseItem => caseItem.SystemName).HasMaxLength(160).IsRequired();
            entity.Property(caseItem => caseItem.Purpose).HasMaxLength(1000).IsRequired();
            entity.Property(caseItem => caseItem.CreatedAtUtc).IsRequired();
            entity.Property(caseItem => caseItem.DepartmentLocation).HasMaxLength(160);
            entity.Property(caseItem => caseItem.Supplier).HasMaxLength(160);
            entity.Property(caseItem => caseItem.DataCategories).HasMaxLength(500);
            entity.Property(caseItem => caseItem.Budget).HasPrecision(18, 2);
            entity.Property(caseItem => caseItem.Timeline).HasMaxLength(200);
            entity.Property(caseItem => caseItem.Status).HasConversion<string>().HasMaxLength(48).IsRequired();
            entity.HasMany(caseItem => caseItem.History)
                .WithOne()
                .HasForeignKey("CaseId")
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(caseItem => caseItem.History)
                .HasField("_history")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<CaseHistoryEvent>(entity =>
        {
            entity.ToTable("CaseHistoryEvents");
            entity.HasKey(historyEvent => historyEvent.Id);
            entity.Property(historyEvent => historyEvent.EventType).HasMaxLength(80).IsRequired();
            entity.Property(historyEvent => historyEvent.PreviousStatus).HasConversion<string>().HasMaxLength(48);
            entity.Property(historyEvent => historyEvent.NewStatus).HasConversion<string>().HasMaxLength(48).IsRequired();
            entity.Property(historyEvent => historyEvent.OccurredAtUtc).IsRequired();
            entity.Property(historyEvent => historyEvent.ActorRole).HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<ScreeningSession>(entity =>
        {
            entity.ToTable("ScreeningSessions");
            entity.HasKey(session => session.Id);
            entity.HasIndex(session => session.CaseId).IsUnique();
            entity.Property(session => session.StartedAtUtc).IsRequired();
            entity.HasMany(session => session.Answers)
                .WithOne()
                .HasForeignKey("ScreeningSessionId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(session => session.Answers)
                .HasField("_answers")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<ScreeningResponse>(entity =>
        {
            entity.ToTable("ScreeningResponses");
            entity.HasKey(answer => answer.Id);
            entity.HasIndex("ScreeningSessionId", nameof(ScreeningResponse.QuestionKey)).IsUnique();
            entity.Property(answer => answer.QuestionKey).HasMaxLength(80).IsRequired();
            entity.Property(answer => answer.Value).HasMaxLength(50).IsRequired();
            entity.Property(answer => answer.Comment).HasMaxLength(1000);
            entity.Property(answer => answer.SavedAtUtc).IsRequired();
        });

        modelBuilder.Entity<GovernanceTask>(entity =>
        {
            entity.ToTable("GovernanceTasks");
            entity.HasKey(task => task.Id);
            entity.HasIndex(task => new { task.CaseId, task.RuleKey }).IsUnique();
            entity.Property(task => task.RuleKey).HasMaxLength(80).IsRequired();
            entity.Property(task => task.Role).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(task => task.Title).HasMaxLength(160).IsRequired();
            entity.Property(task => task.DueDateUtc).IsRequired();
            entity.Property(task => task.Status).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.HasMany(task => task.Checklist)
                .WithOne()
                .HasForeignKey("GovernanceTaskId")
                .IsRequired()
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(task => task.Checklist)
                .HasField("_checklist")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<ChecklistItem>(entity =>
        {
            entity.ToTable("ChecklistItems");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Text).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<DocumentReference>(entity =>
        {
            entity.ToTable("DocumentReferences");
            entity.HasKey(documentReference => documentReference.Id);
            entity.HasIndex(documentReference => documentReference.CaseId);
            entity.Property(documentReference => documentReference.DisplayName).HasMaxLength(200).IsRequired();
            entity.Property(documentReference => documentReference.DocumentType).HasMaxLength(100).IsRequired();
            entity.Property(documentReference => documentReference.ExternalReference).HasMaxLength(1000).IsRequired();
            entity.Property(documentReference => documentReference.AddedAtUtc).IsRequired();
            entity.HasOne<ProcurementCase>()
                .WithMany()
                .HasForeignKey(documentReference => documentReference.CaseId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ScreeningQuestion>(entity =>
        {
            entity.ToTable("ScreeningQuestions");
            entity.HasKey(question => question.Key);
            entity.Property(question => question.Key).HasMaxLength(80);
            entity.Property(question => question.Text).HasMaxLength(500).IsRequired();
            entity.HasData(PrototypeScreeningConfiguration.Questions);
        });

        modelBuilder.Entity<RoutingRule>(entity =>
        {
            entity.ToTable("RoutingRules");
            entity.HasKey(rule => rule.Key);
            entity.Property(rule => rule.Key).HasMaxLength(80);
            entity.Property(rule => rule.QuestionKey).HasMaxLength(80).IsRequired();
            entity.Property(rule => rule.ExpectedValue).HasMaxLength(50).IsRequired();
            entity.Property(rule => rule.TargetRole).HasConversion<string>().HasMaxLength(40).IsRequired();
            entity.Property(rule => rule.TaskTitle).HasMaxLength(160).IsRequired();
            entity.Property(rule => rule.ChecklistItemText).HasMaxLength(500).IsRequired();
            entity.HasData(PrototypeScreeningConfiguration.Rules);
        });
    }
}

public static class PrototypeScreeningConfiguration
{
    // Demonstration configuration only. Replace with approved Vejle Kommune rules when supplied.
    public static readonly ScreeningQuestion[] Questions =
    [
        new("processes-personal-data", "Does the solution process personal data?", 10, true),
        new("processes-sensitive-data", "Does the solution process confidential or sensitive information?", 20, true),
        new("uses-external-supplier", "Is an external supplier involved?", 30, true),
        new("exceeds-demo-budget-threshold", "Does the expected cost exceed the demo threshold?", 40, true)
    ];

    public static readonly RoutingRule[] Rules =
    [
        new("personal-data", "processes-personal-data", "Yes", GovernanceRole.Gdpr, "GDPR review", 10, "Assess whether a DPIA is required."),
        new("sensitive-data", "processes-sensitive-data", "Yes", GovernanceRole.ItSecurity, "IT Security review", 7, "Review security classification and required controls."),
        new("external-supplier", "uses-external-supplier", "Yes", GovernanceRole.Procurement, "Procurement review", 10, "Review the supplier and procurement route."),
        new("budget-threshold", "exceeds-demo-budget-threshold", "Yes", GovernanceRole.Finance, "Finance review", 10, "Confirm funding and budget approval.")
    ];
}
