using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachForge.Infrastructure.Persistence.Configurations;

public sealed class ExerciseConfiguration : IEntityTypeConfiguration<CoachForge.Domain.Exercises.Exercise>
{
    public void Configure(EntityTypeBuilder<CoachForge.Domain.Exercises.Exercise> builder)
    {
        builder.ToTable("exercises");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(e => e.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(e => e.Name).HasColumnName("name").IsRequired();
        builder.Property(e => e.Category).HasColumnName("category").IsRequired();
        builder.Property(e => e.PrimaryMuscles).HasColumnName("primary_muscles").HasColumnType("text[]");
        builder.Property(e => e.EquipmentRequired).HasColumnName("equipment_required").HasColumnType("text[]");
        builder.Property(e => e.Contraindications).HasColumnName("contraindications").HasColumnType("text[]");
        builder.Property(e => e.Difficulty).HasColumnName("difficulty");
        builder.Property(e => e.MediaUrl).HasColumnName("media_url");
        builder.Property(e => e.CreatedAt).HasColumnName("created_at");
        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasDatabaseName("uq_exercises_tenant_name");
    }
}
