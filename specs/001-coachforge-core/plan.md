# Implementation Plan: CoachForge Core Platform

**Branch**: `001-coachforge-core` | **Date**: 2026-07-01 | **Spec**: specs/001-coachforge-core/spec.md

**Input**: Feature specification from `specs/001-coachforge-core/spec.md`

## Summary

CoachForge is a multi-tenant SaaS platform for online fitness coaches. It
provides athlete profile management, AI-powered periodized program generation,
progress tracking with auto-adjustment, an exercise library with substitutions,
check-in summarization, and wearable data ingestion. The system maintains
durable per-athlete memory for continuous program adaptation.

## Technical Context

**Language/Version**: .NET 10 (C# 14) for backend services. Python 3.12 for AI
inference service. Blazor WebAssembly (PWA-ready) for front-end.

**Primary Dependencies**: ASP.NET Core, MediatR, FluentValidation, EF Core,
MassTransit, Semantic Kernel (.NET), LangChain/LlamaIndex (Python), Serilog,
Polly, OpenTelemetry.

**Storage**: Azure Database for PostgreSQL Flexible Server, GP tier,
4 vCore / 16 GiB starter SKU with autoscale to 8 vCore / 32 GiB at
the 1k-tenant mark, with the pgvector extension for vector
storage. Redis (caching), Azure Blob Storage (assets), Azure
Service Bus (messaging).

**Testing**: xUnit + FluentAssertions (.NET), pytest (Python), ArchUnitNET
(architecture tests), Ragas-style eval harness (AI), Playwright (E2E),
k6 (load test, pinned in T116).

**Target Platform**: Cloud (Azure AKS). Blazor WebAssembly PWA
supports current evergreen Chromium, Firefox, and Safari (last two
stable majors) — quantified to replace the previously vague
"modern web browser" wording.

**Project Type**: Web application — backend API services (.NET) + frontend
(Blazor WASM) + AI inference service (Python).

**Performance Goals**: API reads p95 < 200ms, writes p95 < 400ms. AI
responses streamed with first-token < 1.5s, grounded answer < 6s. Coach
adherence dashboard < 5s latency from athlete action.

**Constraints**: Multi-tenant with row-level security. GDPR/CCPA compliance.
PII tagging, field-level encryption, append-only audit logs. OWASP API Top 10
controls. All secrets in managed vault.

**Scale/Scope**: MVP target is ≤ 1,000 active CoachAccounts with ≤ 50 athletes
each (≤ 50,000 athletes total) per SC-007, sustaining the latency budgets in
SC-002/SC-003/SC-004 at the 95th percentile. Architecture is stateless and
horizontally scalable via Kubernetes HPA so growth past MVP scale does not
require replatforming.

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

**Pre-research (initial pass):**

| Principle | Compliance | Notes |
|-----------|-----------|-------|
| I. Spec-Driven Development | ✅ PASS | Spec written and approved. All artifacts derived from spec. |
| II. Clean Architecture & DDD | ✅ PASS | Bounded contexts defined in spec. Dependency rules enforced by ArchUnitNET. |
| III. CQRS + Event-Driven | ✅ PASS | CQRS pattern documented. Outbox pattern for integration events. |
| IV. Security & Multi-Tenancy (NON-NEGOTIABLE) | ✅ PASS | Tenant isolation in spec FR-010. RLS by design. |
| V. AI Quality & Observability | ✅ PASS | AI eval harness gating in CI. Structured logging + OpenTelemetry required. |

**Post-design (Phase 1 re-check):**

| Principle | Compliance | Evidence in design artifacts |
|-----------|-----------|----------------------------|
| I. Spec-Driven Development | ✅ PASS | `spec.md` is the source of truth; `plan.md`, `research.md`, `data-model.md`, `contracts/api.md`, and `quickstart.md` reference back to spec FRs/SCs/entities. The five clarifications in `spec.md` Session 2026-07-02 are reflected in the data model (FR-013 → `athletes` uniqueness), API contract (`POST /api/v1/programs/{id}/transitions`), and quickstart (Scenarios 2 and 7). |
| II. Clean Architecture & DDD | ✅ PASS | `plan.md` Project Structure places `CoachForge.Domain` with zero framework deps, application/infrastructure/api in strictly inward-pointing layers. Bounded contexts (athlete, program, workout, checkin, exercise, wearable) are 1:1 with the spec's Key Entities. Anti-corruption layer for wearable providers lives in `CoachForge.Infrastructure.Wearable` (per R-5 in research.md). ArchUnitNET suite is the CI gate. |
| III. CQRS + Event-Driven | ✅ PASS | MassTransit + `EntityFrameworkOutbox` chosen (research R-2); `outbox_messages` table in data model; idempotent consumers + DLQ are outbox + relay behavior; `audit_events` is the append-only event log. Every Program state transition (FR-014) emits a domain event recorded in both the outbox and `audit_events`. |
| IV. Security & Multi-Tenancy (NON-NEGOTIABLE) | ✅ PASS | PostgreSQL RLS via `app.tenant_id` session var (research R-1); every table in `data-model.md` carries `tenant_id`; SC-005 isolation tests are Scenario 5 in `quickstart.md`; PII column-level encryption with Key Vault keys is documented. Tenant header removed from the API contract; tenant is derived from the JWT. |
| V. AI Quality & Observability | ✅ PASS | Eval harness (`ai/services/eval`) chosen (research R-10) gates merges; OpenTelemetry + Serilog/Python `json-logger` (research R-9) covers the day-rotated `logs/{service}/{yyyy-MM-dd}.json` archive required by the constitution; AI calls emit `ai.call` events with token/cost/latency/outcome for the harness. The Program generation endpoint (contracts `POST /programs/generate`) targets the SC-002 budget. |

**Result**: ALL PRINCIPLES PASS post-design. No violations; Complexity
Tracking is not required.

## Project Structure

### Documentation (this feature)

```text
specs/001-coachforge-core/
├── plan.md              # This file
├── research.md          # Phase 0 output
├── data-model.md        # Phase 1 output
├── quickstart.md        # Phase 1 output
├── contracts/           # Phase 1 output
└── tasks.md             # Phase 2 output (/speckit.tasks command)
```

### Source Code (repository root)

```text
backend/
├── CoachForge.sln
├── src/
│   ├── CoachForge.Domain/              # Entities, value objects, aggregates
│   ├── CoachForge.Application/         # CQRS commands/queries, handlers, ports
│   ├── CoachForge.Infrastructure/      # EF Core, messaging, caching, AI adapters
│   └── CoachForge.Api/                # ASP.NET Core controllers, middleware
└── tests/
    ├── CoachForge.Domain.Tests/
    ├── CoachForge.Application.Tests/
    ├── CoachForge.Infrastructure.Tests/
    ├── CoachForge.Api.Tests/
    └── CoachForge.Architecture.Tests/

ai/
├── services/
│   ├── program_generation/            # LLM orchestration for program design
│   ├── checkin_summarization/         # Check-in summarization service
│   ├── wearable_ingestion/            # Wearable data processing
│   └── eval/                         # AI evaluation harness
└── tests/
    ├── unit/
    └── evals/

frontend/
├── CoachForge.Client/                 # Blazor WASM PWA
└── CoachForge.Client.Tests/

infra/
├── terraform/                         # Infrastructure as Code
├── helm/                             # Kubernetes manifests
└── pipelines/                        # CI/CD definitions
```

**Structure Decision**: Multi-project solution following Clean Architecture
layers in `backend/`, with separate `ai/` for Python services and `frontend/`
for Blazor WASM. Tests mirror source structure per project.

## Complexity Tracking

> **Fill ONLY if Constitution Check has violations that must be justified**

No violations — Complexity Tracking is not required.

