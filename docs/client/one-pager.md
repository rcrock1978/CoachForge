# CoachForge — One-Pager

**AI training-program builder with athlete memory for online coaches.**

---

## The problem

Online coaches run their practice on a spreadsheet, a chat thread, and
a memory. The athlete has no memory in the system. The coach has no
leverage. The whole practice scales linearly with the coach's hours.

## What CoachForge does

Six core features, all in the MVP:

1. **Athlete profile & goal intake** (P1) — onboard in under 3 minutes
2. **Periodized program generation** (P1) — AI-built in <30s, coach-approved
3. **Progress tracking & auto-adjustment** (P2) — adherence-driven suggestions
4. **Exercise library with substitutions** (P2) — equipment + injury-aware
5. **Check-in summarization** (P3) — coach-ready in 30 seconds
6. **Wearable data ingestion** (P3) — Apple Health, Garmin, Fitbit

## Why it's different

| | CoachForge | All-in-one coaching platform | Spreadsheet + chat |
|---|---|---|---|
| AI program generation, per-athlete | ✅ | ⚠️ Generic | ❌ |
| Athlete memory across cycles | ✅ | ⚠️ | ❌ |
| Adherence-driven auto-adjustment | ✅ | ❌ | ❌ |
| Wearable integration with degradation | ✅ | ⚠️ | ❌ |
| AI evaluation-gated prompts | ✅ | ❌ | ❌ |

**Three structural differences:**

1. **The athlete has memory.** Every program, check-in, workout, and
   wearable metric in one longitudinal record.
2. **The coach is the gatekeeper.** AI suggests; the coach decides. The
   system never modifies an athlete's program unilaterally.
3. **The system degrades gracefully.** When a provider is down, the
   system shows a staleness indicator and keeps working on last-known
   data. When the provider recovers, the outbox replays missed work
   in the background.

## Tech stack

- **Backend**: .NET 10, ASP.NET Core, EF Core, MediatR, MassTransit
- **Frontend**: Blazor WebAssembly (PWA — installable on iOS/Android)
- **AI**: Python 3.12, LangChain, LlamaIndex, Semantic Kernel
- **Data**: PostgreSQL 16 + pgvector
- **Resilience**: Polly v8 per-provider circuit breakers
- **Observability**: OpenTelemetry → Azure Monitor
- **Hosting**: Azure Kubernetes Service

## Performance & scale (MVP target)

| Metric | Target |
|---|---|
| Coaches | 1,000 |
| Athletes | 50,000 |
| API read (p95) | < 200ms |
| Program generation (p95) | < 30s |
| Check-in summary (p95) | < 30s |
| Adherence dashboard (p95) | < 5s |
| Cross-tenant access | 0 (verified by automated tests) |

## Security & privacy

- Microsoft Entra ID (OIDC/OAuth2)
- PostgreSQL row-level security (database-enforced tenant isolation)
- AES-GCM PII column encryption with Azure Key Vault keys
- Append-only audit log (database rejects UPDATE/DELETE)
- GDPR / CCPA per-tenant export and deletion

## Pricing (beta)

| Tier | Coaches | Athletes | Monthly |
|---|---|---|---|
| Solo | 1 | ≤ 50 | $39 |
| Practice | 1 | ≤ 200 | $89 |
| Studio | 1–5 | ≤ 1,000 | $249 |

## Get involved

- 🧪 **Pilot program** — coachforge.example/pilot
- 💬 **Office hours** — every Friday 12:00 PT
- 📧 **Email** — hello@coachforge.example
- 🐦 **@CoachForgeApp**

---

*Last updated: 2026-07-02. v0.1.0-mvp pre-release.*
