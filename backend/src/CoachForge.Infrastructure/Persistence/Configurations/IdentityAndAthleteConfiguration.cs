using CoachForge.Domain.Athletes;
using CoachForge.Domain.Identity;
using CoachForge.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachForge.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");
        builder.HasKey(u => u.Id);
        builder.Property(u => u.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(u => u.EntraOid).HasColumnName("entra_oid").IsRequired();
        builder.Property(u => u.Email).HasColumnName("email").IsRequired();
        builder.Property(u => u.DisplayName).HasColumnName("display_name").IsRequired();
        builder.Property(u => u.CreatedAt).HasColumnName("created_at");
        builder.Property(u => u.UpdatedAt).HasColumnName("updated_at");
        builder.HasIndex(u => u.EntraOid).IsUnique();
    }
}

public sealed class CoachAccountConfiguration : IEntityTypeConfiguration<CoachAccount>
{
    public void Configure(EntityTypeBuilder<CoachAccount> builder)
    {
        builder.ToTable("coach_accounts");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(c => c.DisplayName).HasColumnName("display_name").IsRequired();
        builder.Property(c => c.OwnerUserId).HasColumnName("owner_user_id").HasColumnType("uuid");
        builder.Property(c => c.SubscriptionState).HasColumnName("subscription_state").HasConversion<string>().IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");
    }
}

public sealed class AthleteConfiguration : IEntityTypeConfiguration<Athlete>
{
    public void Configure(EntityTypeBuilder<Athlete> builder)
    {
        builder.ToTable("athletes");
        builder.HasKey(a => a.Id);
        builder.Property(a => a.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(a => a.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(a => a.Email).HasColumnName("email").IsRequired();
        builder.Property(a => a.DisplayName).HasColumnName("display_name").IsRequired();
        builder.Property(a => a.DateOfBirth).HasColumnName("date_of_birth");
        builder.Property(a => a.Sex).HasColumnName("sex");
        builder.Property(a => a.HeightCm).HasColumnName("height_cm").HasColumnType("numeric(5,2)");
        builder.Property(a => a.WeightKg).HasColumnName("weight_kg").HasColumnType("numeric(5,2)");
        builder.Property(a => a.TrainingExperience).HasColumnName("training_experience").HasConversion<string>().IsRequired();
        builder.Property(a => a.Goals).HasColumnName("goals").HasColumnType("jsonb");
        builder.Property(a => a.HealthContext).HasColumnName("health_context").HasColumnType("jsonb");
        builder.Property(a => a.Timezone).HasColumnName("timezone").IsRequired();
        builder.Property(a => a.CheckInCadence).HasColumnName("check_in_cadence").IsRequired();
        builder.Property(a => a.DeletedAt).HasColumnName("deleted_at");
        builder.Property(a => a.CreatedAt).HasColumnName("created_at");
        builder.Property(a => a.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(a => new { a.TenantId, a.Email }).IsUnique().HasDatabaseName("uq_athletes_tenant_email");
    }
}
