using CoachForge.Application.Abstractions;
using CoachForge.Application.DependencyInjection;
using CoachForge.Application.Programs;
using CoachForge.Api.Middleware;
using CoachForge.Api.Telemetry;
using CoachForge.Infrastructure.Audit;
using CoachForge.Infrastructure.Ai;
using CoachForge.Infrastructure.Idempotency;
using CoachForge.Infrastructure.Messaging;
using CoachForge.Infrastructure.Persistence;
using CoachForge.Infrastructure.Security;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Formatting.Compact;

var builder = WebApplication.CreateBuilder(args);

// Serilog day-rotated JSON file sink (T017; Constitution Principle V).
Directory.CreateDirectory("logs/api");
Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.File(
        new RenderedCompactJsonFormatter(),
        path: $"logs/api/{DateTime.UtcNow:yyyy-MM-dd}.json",
        rollingInterval: RollingInterval.Day)
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<CoachForgeDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Postgres")
        ?? "Host=localhost;Database=coachforge;Username=coachforge;Password=coachforge_dev_only"));

builder.Services.AddScoped<IAuditWriter, AuditWriter>();
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
builder.Services.AddSingleton<IColumnEncryptor>(sp =>
    new KeyVaultColumnEncryptor(
        builder.Configuration["KeyVault:Uri"] ?? "https://kv-coachforge-dev.vault.azure.net/",
        sp.GetRequiredService<ILogger<KeyVaultColumnEncryptor>>()));

builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();
builder.Services.AddScoped<IAiProgramGenerator, ProgramGenerationClient>();

builder.Services.AddCoachForgeMessaging(builder.Configuration);
builder.Services.AddCoachForgeTelemetry(builder.Configuration);
builder.Services.AddCoachForgeApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<TenantResolutionMiddleware>();
app.UseMiddleware<TenantConnectionMiddleware>();
app.UseMiddleware<IdempotencyMiddleware>();
app.MapControllers();

app.Run();

// Make Program type visible to integration tests.
public partial class Program { }
