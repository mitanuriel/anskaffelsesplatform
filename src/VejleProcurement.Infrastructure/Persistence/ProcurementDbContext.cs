using Microsoft.EntityFrameworkCore;
using VejleProcurement.Domain.Configuration;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Domain.Rules;

namespace VejleProcurement.Infrastructure.Persistence;

public sealed class ProcurementDbContext(DbContextOptions<ProcurementDbContext> options) : DbContext(options)
{
    public DbSet<ProcurementCase> Cases => Set<ProcurementCase>();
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
            entity.Property(caseItem => caseItem.Status).HasConversion<string>().HasMaxLength(48).IsRequired();
            entity.Ignore(caseItem => caseItem.History);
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
        new("personal-data", "processes-personal-data", "Yes", GovernanceRole.Gdpr, "GDPR review", 10),
        new("sensitive-data", "processes-sensitive-data", "Yes", GovernanceRole.ItSecurity, "IT Security review", 7),
        new("external-supplier", "uses-external-supplier", "Yes", GovernanceRole.Procurement, "Procurement review", 10),
        new("budget-threshold", "exceeds-demo-budget-threshold", "Yes", GovernanceRole.Finance, "Finance review", 10)
    ];
}
