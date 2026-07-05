using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachForge.Infrastructure.Persistence.Configurations;

public sealed class CheckInConfiguration : IEntityTypeConfiguration<CoachForge.Domain.CheckIns.CheckIn>
{
    public void Configure(EntityTypeBuilder<CoachForge.Domain.CheckIns.CheckIn> builder)
    {
        builder.ToTable("check_ins");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(c => c.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(c => c.AthleteId).HasColumnName("athlete_id").HasColumnType("uuid").IsRequired();
        builder.Property(c => c.PeriodStart).HasColumnName("period_start");
        builder.Property(c => c.PeriodEnd).HasColumnName("period_end");
        builder.Property(c => c.MoodScore).HasColumnName("mood_score");
        builder.Property(c => c.SorenessScore).HasColumnName("soreness_score");
        builder.Property(c => c.EnergyScore).HasColumnName("energy_score");
        builder.Property(c => c.FreeText).HasColumnName("free_text");
        builder.Property(c => c.SelfReportedAdherence).HasColumnName("self_reported_adherence");
        builder.Property(c => c.Summary).HasColumnName("summary");
        builder.Property(c => c.SummaryGeneratedAt).HasColumnName("summary_generated_at");
        builder.Property(c => c.SummaryCitations).HasColumnName("summary_citations").HasColumnType("jsonb");
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(c => new { c.TenantId, c.AthleteId, c.PeriodStart }).IsUnique().HasDatabaseName("uq_check_ins_tenant_athlete_period");
    }
}
