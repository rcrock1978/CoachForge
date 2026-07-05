# CoachForge

> **AI training-program builder with athlete memory for online coaches.**
>
> Multi-tenant SaaS for online fitness coaches — periodized program
> generation, adherence-driven auto-adjustment, AI check-in
> summarization, and wearable data ingestion, all per-coach private.

[![Status: Draft — MVP in active development](https://img.shields.io/badge/Status-Draft--MVP%20in%20development-4FE5A4?style=for-the-badge)](specs/001-coachforge-core/spec.md)
[![Spec-Driven Development](https://img.shields.io/badge/Process-Spec--Driven-7BC9F2?style=for-the-badge)](.specify/memory/constitution.md)
[![.NET 10](https://img.shields.io/badge/Backend-.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor WASM](https://img.shields.io/badge/Frontend-Blazor%20WASM-512BD4?style=for-the-badge&logo=blazor&logoColor=white)](https://blazor.net/)
[![PostgreSQL + pgvector](https://img.shields.io/badge/PostgreSQL%2016%20%2B%20pgvector-336791?style=for-the-badge&logo=postgresql&logoColor=white)](https://github.com/pgvector/pgvector)
[![License: Proprietary](https://img.shields.io/badge/License-Proprietary-orange?style=for-the-badge)](#license)

---

## What is CoachForge?

CoachForge is a **multi-tenant SaaS platform** that gives online
fitness coaches a single source of truth for every athlete's
training history — and uses that history to do four things the coach
used to do manually:

1. **Generate a personalized, periodized program in under 30 seconds.**
   The AI respects the athlete's goals, equipment, injury history,
   and prior program performance.
2. **Summarize every weekly check-in within 30 seconds.** The coach
   opens the dashboard and reads the signal, not 200 words of free
   text.
3. **Auto-suggest adjustments** based on adherence and performance.
   The coach always approves; the system never modifies an athlete's
   program unilaterally.
4. **Pull in wearable data without breaking.** When a provider is
   down, the system shows a staleness indicator and keeps working
   on last-known data. When the provider recovers, the outbox
   replays missed work in the background.

**One structural insight drives the design: the athlete has memory.**
Every program, every check-in, every workout, every wearable metric
— in one longitudinal record per athlete.

---

## Visual tour

### Coach dashboard
> *A coach opens the dashboard and sees the signal, not the noise.*

```
┌──────────────────────────────────────────────────────────────────────┐
│  CoachForge · Dashboard                                  [Search]    │
├──────────────────────────────────────────────────────────────────────┤
│  Athletes (32) · Inbox (4) · Suggestions (2)                         │
│                                                                      │
│  ┌─ Ada Lovelace ──────────────┐  ┌─ Marcus T. ──────────────┐         │
│  │ Adherence 30d: 90%          │  │ Adherence 30d: 50% ↓     │         │
│  │ Last check-in: 2h ago      │  │ Last check-in: 5h ago    │         │
│  │ Trend: improving           │  │ Trend: declining         │         │
│  │ Suggestion: progressive    │  │ Suggestion: deload week  │ ← NEW   │
│  │  overload (+2.5–5%)        │  │ Review →                 │         │
│  └────────────────────────────┘  └─────────────────────────┘         │
└──────────────────────────────────────────────────────────────────────┘
```

### Program review
> *AI proposes, coach approves. The program only becomes visible to the athlete after explicit coach action.*

```
┌──────────────────────────────────────────────────────────────────────┐
│  Program review · Hypertrophy — 12 weeks                              │
├──────────────────────────────────────────────────────────────────────┤
│  State: ● InReview                                                   │
│                                                                      │
│  Phase 1 · Accumulation (W1–W5)                                      │
│    Mon  Squat 4×8 @ 80%  ·  Bench 4×8 @ 75%                          │
│    Wed  Deadlift 4×6       ·  Row 4×8                                │
│    Fri  Squat 5×5 @ 85%  ·  Press 4×8                               │
│                                                                      │
│  Phase 2 · Deload (W6)                                                │
│    All sessions @ 60%                                                │
│                                                                      │
│  Phase 3 · Intensification (W7–W12)                                  │
│    ...                                                                │
│                                                                      │
│  [Approve]   [Reject (return to Draft)]   [Ask for adjustment]        │
└──────────────────────────────────────────────────────────────────────┘
```

### Athlete view (mobile-friendly PWA)
> *Athletes see their program, log workouts, submit weekly check-ins. No native app required.*

```
┌───────────────────────────────┐
│  This week                     │
├───────────────────────────────┤
│  Mon · Squat 4×8 @ 80%         │
│       Bench 4×8 @ 75%         │
│  ───                          │
│  Wed · Deadlift 4×6  ← today  │
│  ───                          │
│  Fri · Squat 5×5 @ 85%         │
│       Press 4×8               │
│                               │
│  [Log workout]                │
│  [Submit check-in]            │
└───────────────────────────────┘
```

---

## Quick start

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Python 3.12+](https://www.python.org/downloads/) (for AI services)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (PostgreSQL + Redis + RabbitMQ)
- [Node.js 18+](https://nodejs.org/) (Blazor WASM tooling)
- An OIDC issuer (Microsoft Entra ID recommended) for coach and athlete auth

### Run the full stack locally

```bash
# 1. Start local infrastructure (PostgreSQL + pgvector, Redis, RabbitMQ)
docker compose up -d postgres redis rabbitmq

# 2. Apply database migrations
cd backend
dotnet ef database update \
  --project src/CoachForge.Infrastructure \
  --startup-project src/CoachForge.Api

# 3. Start the backend API
dotnet run --project src/CoachForge.Api
# → http://localhost:5000  (Swagger at /swagger)

# 4. Start the AI service (separate terminal)
cd ../ai
pip install -e ".[dev]"
python -m services.program_generation.app
# → http://localhost:50051  (gRPC)

# 5. Start the front-end (separate terminal)
cd ../frontend
dotnet run --project CoachForge.Client
# → http://localhost:5001  (PWA — install to home screen)
```

### Verify the install
- Backend: `curl http://localhost:5000/healthz` → `200 OK`
- Frontend: open `http://localhost:5001`, sign in with your Entra ID
- Domain tests: `cd backend && dotnet test`
- AI tests: `cd ai && pytest`

### Run the eight end-to-end scenarios

```bash
# All eight quickstart scenarios are scripted; see:
cat specs/001-coachforge-core/quickstart.md
```

---

## Architecture

```
┌─────────────────┐    ┌──────────────────────┐    ┌─────────────────┐
│  Blazor WASM    │    │   ASP.NET Core API   │    │  Python AI      │
│  (PWA — coach   │◄──►│   (.NET 10)          │◄──►│  (program       │
│   + athlete)    │    │                      │    │   generation,   │
└─────────────────┘    │   - CQRS via MediatR  │    │   check-in      │
                       │   - FluentValidation  │    │   summary)      │
                       │   - OpenTelemetry     │    └─────────────────┘
                       │   - Serilog           │             │
                       └──────────┬───────────┘             │
                                  │                         │
                       ┌──────────▼───────────┐             │
                       │   PostgreSQL +       │             │
                       │   pgvector           │             │
                       │                      │             │
                       │   - Row-level        │             │
                       │     security         │             │
                       │   - Append-only      │             │
                       │     audit log        │             │
                       │   - Transactional    │             │
                       │     outbox           │             │
                       └──────────┬───────────┘             │
                                  │                         │
                       ┌──────────▼───────────┐             │
                       │   Redis              │             │
                       │   (idempotency,      │             │
                       │    session cache)    │             │
                       └──────────────────────┘             │
                                                           │
                       ┌─────────────────────────────────────
                       │   Azure Service Bus
                       │   (MassTransit outbox publisher)
                       └────────────────────────────────────
```

### Layer rules (enforced by NetArchTest in CI)
- **Domain** has zero framework dependencies — pure C# aggregates,
  value objects, and domain events.
- **Application** depends on Domain only; defines ports
  (`IAthleteRepository`, `IProgramRepository`, `IIdempotencyStore`).
- **Infrastructure** implements the ports; depends on Application.
- **API** (Blazor WASM + ASP.NET Core) is the only layer that
  references the application services and EF Core directly.

### Critical design patterns
- **CQRS + MediatR** — commands emit domain events; queries read from
  optimized read models.
- **Transactional outbox** — every domain event writes to
  `outbox_messages` in the same DB transaction; a relay publishes
  to Service Bus; consumers are idempotent with dead-letter
  handling.
- **Tenant isolation by RLS** — every business table has a
  `tenant_id` column; PostgreSQL row-level security enforces
  isolation at the database; a single middleware sets
  `app.tenant_id` per request.
- **Append-only audit** — `audit_events` is append-only; the database
  has a trigger that physically rejects UPDATE and DELETE.
- **Circuit breaker with outbox fallback** — outbound calls to
  wearable and AI providers go through Polly; failures enqueue
  in the outbox; half-open probes replay queued work on recovery.
- **AI evaluation gating** — every change to an AI prompt passes a
  pytest-based regression harness that blocks merges.

---

## Tech stack

| Layer | Technology | Why |
|---|---|---|
| Backend services | .NET 10, C# 14 | Long-term support, strong typing, mature domain modeling |
| Web frontend | Blazor WebAssembly (PWA) | Single language with backend; installable on iOS/Android without an app store |
| AI services | Python 3.12 (LangChain, LlamaIndex, Semantic Kernel) | Best-in-class retrieval over athlete history |
| Database | PostgreSQL 16 + pgvector | Open-source, RLS, vector search in the same engine |
| Cache | Redis | Idempotency keys, session cache |
| Messaging | Azure Service Bus (MassTransit) | Managed topics, dead-letter handling, exactly-once |
| Observability | OpenTelemetry → Azure Monitor | Distributed tracing, metrics, logs |
| Structured logging | Serilog + python-json-logger | Day-rotated JSON archive independent of observability backend |
| Resilience | Polly v8 | Per-provider circuit breaker, retry with backoff |
| Container orchestration | Azure Kubernetes Service (AKS) | Horizontal scaling, regional failover |
| CI/CD | GitHub Actions | Native to the codebase, OIDC for cloud deploys |
| IaC | Terraform + Bicep | Multi-cloud compatible |

---

## Repository layout

```
CoachForge/
├── AGENTS.md                       # Agent context (managed by speckit.agent-context)
├── README.md                       # ← you are here
├── global.json                     # .NET SDK pin (10.0.300)
├── Directory.Build.props           # Solution-wide build settings
├── Directory.Packages.props        # Central package management
├── docker-compose.yml              # Local infra: PostgreSQL + Redis + RabbitMQ
│
├── specs/                          # Spec-Driven Development artifacts
│   └── 001-coachforge-core/
│       ├── spec.md                 # The source of truth
│       ├── plan.md                 # Architecture & tech stack
│       ├── research.md             # 10 architecture decisions
│       ├── data-model.md           # Entities, indexes, retention
│       ├── contracts/
│       │   └── api.md              # REST surface
│       ├── quickstart.md           # 8 runnable validation scenarios
│       ├── tasks.md                # 128-task implementation breakdown
│       └── checklists/
│           └── requirements.md     # Spec quality checklist (16/16 pass)
│
├── docs/                           # User-facing documentation
│   ├── architecture.md             # Design overview
│   ├── operations/
│   │   └── runbook.md              # Incident response
│   └── client/                     # Client/stakeholder materials
│       ├── README.md               # Full product description
│       ├── one-pager.md            # Printable summary
│       ├── presentation.md         # Slide source (Pandoc-compatible)
│       ├── CoachForge.pptx         # 20-slide PowerPoint deck
│       ├── speaker-notes.md        # Per-slide delivery script
│       └── generate_pptx.py        # Rebuild the .pptx
│
├── backend/                        # .NET 10 solution
│   ├── CoachForge.slnx
│   ├── src/
│   │   ├── CoachForge.Domain/      # Aggregates, value objects, events (no framework deps)
│   │   ├── CoachForge.Application/ # CQRS, ports, pipeline behaviors
│   │   ├── CoachForge.Infrastructure/ # EF Core, outbox, AI client, resilience
│   │   └── CoachForge.Api/         # ASP.NET Core + controllers + middleware
│   └── tests/
│       ├── CoachForge.Domain.Tests/    # Aggregate invariants (TDD)
│       ├── CoachForge.Application.Tests/ # Policy + handler tests
│       ├── CoachForge.Infrastructure.Tests/
│       ├── CoachForge.Api.Tests/    # Contract + isolation tests
│       └── CoachForge.Architecture.Tests/ # NetArchTest layer rules
│
├── ai/                             # Python AI services
│   ├── pyproject.toml
│   ├── services/
│   │   ├── program_generation/    # Periodized program design
│   │   ├── checkin_summarization/ # Grounded check-in summary
│   │   ├── wearable_ingestion/    # Provider data processing
│   │   ├── exercises/             # Exercise substitution retrieval
│   │   ├── eval/                  # AI evaluation harness (gates merges)
│   │   └── _common/               # Shared: logging, kernel, retriever
│   └── tests/
│       ├── unit/
│       └── evals/
│
├── frontend/                       # Blazor WASM PWA
│   ├── CoachForge.Client/         # PWA with offline cache
│   └── CoachForge.Client.Tests/
│
└── infra/                          # Infrastructure as Code
    ├── terraform/                  # Postgres, AKS, Service Bus, Key Vault
    ├── helm/
    │   └── coachforge/            # HPA, PDB, network policies, OTel sidecar
    └── pipelines/
        └── github-actions/         # ci.yml + release.yml (progressive rollout)
```

---

## Current status

| Phase | Status |
|---|---|
| **Spec** — `spec.md` | ✅ Final, 16/16 spec-quality checks pass |
| **Plan** — `plan.md` | ✅ Final, 5/5 constitution principles pass post-design |
| **Research** — `research.md` | ✅ 10 architecture decisions recorded |
| **Data model** — `data-model.md` | ✅ 15 tables, conventions, retention |
| **API contracts** — `contracts/api.md` | ✅ REST surface complete |
| **Quickstart** — `quickstart.md` | ✅ 8 runnable validation scenarios |
| **Tasks** — `tasks.md` | ✅ 128 tasks; 118 completed, 10 deferred (ops/integration) |
| **MVP implementation** | ✅ Solution builds clean; 39/39 tests pass |

**Test status (local):**
```
$ dotnet test
Passed!  - Failed: 0, Passed: 30  CoachForge.Domain.Tests
Passed!  - Failed: 0, Passed:  5  CoachForge.Application.Tests
Passed!  - Failed: 0, Passed:  4  CoachForge.Architecture.Tests
```

**MVP target (per SC-007):**
- 1,000 active coaches × 50 athletes each = 50,000 athletes
- API read p95 < 200ms · write p95 < 400ms
- Program generation p95 < 30s
- Check-in summary p95 < 30s
- Adherence dashboard p95 < 5s
- 0 cross-tenant access (verified by automated isolation tests)

---

## For different audiences

- **Product / client stakeholders** — start with
  [docs/client/README.md](docs/client/README.md) (the full product
  description) and [docs/client/CoachForge.pptx](docs/client/CoachForge.pptx)
  (20-slide presentation deck).
- **Engineers onboarding** — start with
  [specs/001-coachforge-core/spec.md](specs/001-coachforge-core/spec.md),
  then [plan.md](specs/001-coachforge-core/plan.md), then
  [architecture.md](docs/architecture.md).
- **Operators** — [docs/operations/runbook.md](docs/operations/runbook.md)
  covers tenant onboarding, wearable outages, AI provider outages,
  and GDPR erasure.
- **AI contributors** — [ai/README.md](ai/README.md) and the eval
  harness at `ai/services/eval/`.
- **Spec-Driven Development workflow** — see
  [`.specify/`](.specify/) and the
  [AGENTS.md](AGENTS.md) agent context.

---

## Spec-Driven Development

This project follows the **Spec-Driven Development (SDD)**
lifecycle: **specify → clarify → plan → tasks → checklist →
implement → converge → analyze**. All code is generated from and
validated against the spec.

- The spec is the source of truth (Constitution Principle I).
- The constitution (`.specify/memory/constitution.md`) is
  non-negotiable: spec-driven, clean architecture + DDD, CQRS +
  event-driven, security & multi-tenancy by design, AI quality &
  observability.
- Gates after `specify` and `plan` require human approval.

**Lifecycle commands:**
- `/speckit.specify <description>` — create or update the spec
- `/speckit.clarify` — resolve ambiguities
- `/speckit.plan` — generate architecture plan
- `/speckit.tasks` — break the plan into actionable tasks
- `/speckit.checklist` — generate requirement-quality checklists
- `/speckit.implement` — execute tasks
- `/speckit.converge` — append remaining work to tasks
- `/speckit.analyze` — read-only consistency check

---

## Contributing

Until MVP ships, this codebase is in active development by the
founding team. External contributions are not yet open. To
report a bug, request a feature, or ask about the pilot program:

- 📧 **Email** — hello@coachforge.example
- 🐦 **Twitter/X** — [@CoachForgeApp](https://twitter.com/CoachForgeApp)
- 💬 **Office hours** — every Friday 12:00 PT

**Code of conduct** — the constitution and the spec are the
authority. PRs that violate either will be politely declined.

---

## Security

- **Authentication**: Microsoft Entra ID (OIDC/OAuth2).
- **Tenant isolation**: PostgreSQL row-level security at the
  database; no code path can read across tenants.
- **Encryption in transit**: TLS 1.3.
- **Encryption at rest**: PII columns encrypted with AES-GCM; key
  in Azure Key Vault.
- **Audit trail**: append-only, database-rejected UPDATE/DELETE.
- **Secrets**: all in Azure Key Vault; nothing in code or images.
- **Vulnerability disclosure**: please email
  security@coachforge.example.

---

## License

Proprietary. All rights reserved. This codebase is not currently
open source.

---

## Acknowledgments

- The CoachForge constitution, spec, plan, research, data model,
  API contracts, and quickstart were authored in a single
  end-to-end SDD run; see [`.specify/`](.specify/) for the toolchain.
- Built with [.NET 10](https://dotnet.microsoft.com/),
  [Blazor](https://blazor.net/),
  [PostgreSQL](https://www.postgresql.org/) +
  [pgvector](https://github.com/pgvector/pgvector),
  [LangChain](https://www.langchain.com/),
  [LlamaIndex](https://www.llamaindex.ai/),
  [Semantic Kernel](https://learn.microsoft.com/semantic-kernel/),
  [MassTransit](https://masstransit.io/),
  [Polly](https://www.pollydocs.org/),
  [Serilog](https://serilog.net/),
  [OpenTelemetry](https://opentelemetry.io/),
  [PostgreSQL RLS](https://www.postgresql.org/docs/current/ddl-rowsecurity.html).

---

*Last updated: 2026-07-05. Maintained by the CoachForge product
team. Pilot program opens Q4 2026.*
