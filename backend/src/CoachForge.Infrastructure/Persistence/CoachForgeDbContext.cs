using CoachForge.Domain.Common;
using CoachForge.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace CoachForge.Infrastructure.Persistence;

/// <summary>
/// EF Core <see cref="DbContext"/> for CoachForge. Carries
/// <c>tenant_id</c> as a shadow property on every aggregate and
/// applies a global query filter (research R-1; T010). The
/// <see cref="CurrentTenantId"/> and <see cref="CurrentActorUserId"/>
/// values are set by the tenant-scoping middleware (T013).
/// </summary>
public sealed class CoachForgeDbContext : DbContext
{
    /// <summary>Tenant identifier for the current request (set by T013).</summary>
    public Guid CurrentTenantId { get; set; }

    /// <summary>Acting user for the current request (set by T013).</summary>
    public Guid? CurrentActorUserId { get; set; }

    public CoachForgeDbContext(DbContextOptions<CoachForgeDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<CoachAccount> CoachAccounts => Set<CoachAccount>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("public");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoachForgeDbContext).Assembly);

        // Global tenant filter: every entity implementing ITenantScoped
        // is restricted to the current tenant.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantScoped).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(CoachForgeDbContext)
                    .GetMethod(nameof(ApplyTenantFilter),
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);
                method.Invoke(this, new object[] { modelBuilder });
            }
        }

        base.OnModelCreating(modelBuilder);
    }

    private void ApplyTenantFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, ITenantScoped
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => e.TenantId == CurrentTenantId);
    }
}
