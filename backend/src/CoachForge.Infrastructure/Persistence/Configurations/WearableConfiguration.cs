using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoachForge.Infrastructure.Persistence.Configurations;

public sealed class WearableConnectionConfiguration : IEntityTypeConfiguration<CoachForge.Domain.Wearables.WearableConnection>
{
    public void Configure(EntityTypeBuilder<CoachForge.Domain.Wearables.WearableConnection> builder)
    {
        builder.ToTable("wearable_connections");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(c => c.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(c => c.AthleteId).HasColumnName("athlete_id").HasColumnType("uuid").IsRequired();
        builder.Property(c => c.Provider).HasColumnName("provider").IsRequired();
        builder.Property(c => c.ExternalUserId).HasColumnName("external_user_id").IsRequired();
        builder.Property(c => c.Status).HasColumnName("status").HasConversion<string>().IsRequired();
        builder.Property(c => c.LastSyncAt).HasColumnName("last_sync_at");
        builder.Property(c => c.Circuit).HasColumnName("circuit_state").HasConversion<string>().IsRequired();
        builder.Property(c => c.CreatedAt).HasColumnName("created_at");
        builder.Property(c => c.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(c => new { c.TenantId, c.AthleteId, c.Provider }).IsUnique().HasDatabaseName("uq_wearable_conn_tenant_athlete_provider");
    }
}

public sealed class WearableMetricConfiguration : IEntityTypeConfiguration<CoachForge.Domain.Wearables.WearableMetric>
{
    public void Configure(EntityTypeBuilder<CoachForge.Domain.Wearables.WearableMetric> builder)
    {
        builder.ToTable("wearable_metrics");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).HasColumnName("id").HasColumnType("uuid");
        builder.Property(m => m.TenantId).HasColumnName("tenant_id").HasColumnType("uuid").IsRequired();
        builder.Property(m => m.AthleteId).HasColumnName("athlete_id").HasColumnType("uuid").IsRequired();
        builder.Property(m => m.Provider).HasColumnName("provider").IsRequired();
        builder.Property(m => m.MetricType).HasColumnName("metric_type").IsRequired();
        builder.Property(m => m.MetricValue).HasColumnName("metric_value").HasColumnType("numeric");
        builder.Property(m => m.RecordedAt).HasColumnName("recorded_at");
        builder.Property(m => m.IngestedAt).HasColumnName("ingested_at");

        builder.HasIndex(m => new { m.TenantId, m.AthleteId, m.MetricType, m.RecordedAt }).HasDatabaseName("ix_wearable_metrics_tenant_athlete_type_recorded");
    }
}
