using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachForge.Infrastructure.Persistence.Configurations;

public sealed class ProgramConfiguration : IEntityTypeConfiguration<CoachForge.Domain.Programs.Program>
{
    public void Configure(EntityTypeBuilder<CoachForge.Domain.Programs.Program> builder)
    {
        builder.ToTable("programs");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(p => p.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(p => p.AthleteId).HasColumnName("athlete_id").HasColumnType("uuid").IsRequired();
        builder.Property(p => p.State).HasColumnName("state").HasConversion<string>().IsRequired();
        builder.Property(p => p.Title).HasColumnName("title").IsRequired();
        builder.Property(p => p.GoalType).HasColumnName("goal_type").IsRequired();
        builder.Property(p => p.DurationWeeks).HasColumnName("duration_weeks");
        builder.Property(p => p.StartDate).HasColumnName("start_date");
        builder.Property(p => p.EndDate).HasColumnName("end_date");
        builder.Property(p => p.ApprovedAt).HasColumnName("approved_at");
        builder.Property(p => p.ApprovedByUserId).HasColumnName("approved_by_user_id");
        builder.Property(p => p.CompletedAt).HasColumnName("completed_at");
        builder.Property(p => p.ArchivedAt).HasColumnName("archived_at");
        builder.Property(p => p.CreatedAt).HasColumnName("created_at");
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at");

        builder.Ignore(p => p.Phases); // phases are part of the program but stored separately (denormalized JSON for MVP).

        builder.HasIndex(p => new { p.TenantId, p.AthleteId, p.State }).HasDatabaseName("ix_programs_tenant_athlete_state");
    }
}
