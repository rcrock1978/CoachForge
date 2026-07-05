using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachForge.Infrastructure.Persistence.Configurations;

public sealed class WorkoutConfiguration : IEntityTypeConfiguration<CoachForge.Domain.Workouts.Workout>
{
    public void Configure(EntityTypeBuilder<CoachForge.Domain.Workouts.Workout> builder)
    {
        builder.ToTable("workouts");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(w => w.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(w => w.AthleteId).HasColumnName("athlete_id").HasColumnType("uuid").IsRequired();
        builder.Property(w => w.ProgramId).HasColumnName("program_id");
        builder.Property(w => w.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        builder.Property(w => w.PerformedAt).HasColumnName("performed_at");
        builder.Property(w => w.Rpe).HasColumnName("rpe").HasColumnType("numeric(3,1)");
        builder.Property(w => w.Notes).HasColumnName("notes");
        builder.Property(w => w.CreatedAt).HasColumnName("created_at");
        builder.Property(w => w.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(w => new { w.TenantId, w.AthleteId, w.PerformedAt }).HasDatabaseName("ix_workouts_tenant_athlete_performed");
    }
}
