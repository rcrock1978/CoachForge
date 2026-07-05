# Research: CoachForge Core Platform

**Feature**: 001-coachforge-core
**Date**: 2026-07-02
**Status**: Phase 0 complete — all NEEDS CLARIFICATION resolved

## Purpose

This document records the technical decisions, rationale, and evaluated
alternatives for the CoachForge core platform. It closes the open
architecture questions that surface once the spec is read against the
constitution. No new questions remain unresolved; the design may proceed.

## R-1. Multi-Tenant Isolation Strategy

**Decision**: PostgreSQL row-level security (RLS) with `tenant_id` column on
every business table, enforced via a session variable set by a single
ASP.NET Core middleware that reads the `CoachAccount` from the validated
JWT. EF Core global query filters and per-request connection setup
guarantee the policy is applied even if a developer forgets the
`Where(tenantId == ...)` clause.

**Rationale**: The constitution (Principle IV) requires row-level
security with a tenant key on every table and automated isolation tests
in CI. PostgreSQL RLS is the only mechanism that protects against bugs
in application code by construction; application-layer checks alone have
historically failed. RLS also keeps the schema single-tenant-shaped,
which is operationally simpler than schema-per-tenant or
database-per-tenant at MVP scale.

**Alternatives considered**:
- **Schema-per-tenant** — strongest isolation, but breaks EF Core
  migrations, complicates cross-tenant analytics, and is overkill at
  ≤ 1,000 tenants.
- **Database-per-tenant** — strongest isolation, but cost-prohibitive
  and operationally heavy for MVP.
- **Application-layer only** — fastest to ship, but provides no defense
  in depth. Violates the spirit of Principle IV.

## R-2. Messaging Broker

**Decision**: MassTransit on top of Azure Service Bus for production
deployments, with the in-memory transport available for local
development. The transactional outbox pattern is implemented via
MassTransit's `EntityFrameworkOutbox` against the same PostgreSQL
database.

**Rationale**: Azure Service Bus gives us managed topics/subscriptions,
dead-letter queues, and a session-aware receiver model that maps cleanly
to the Program lifecycle events. MassTransit provides first-class
MediatR-style handlers, idempotent consumers, retry/circuit-breaker
middleware, and an outbox that publishes to the bus after the database
transaction commits — exactly the pattern Constitution Principle III
requires.

**Alternatives considered**:
- **RabbitMQ directly via MassTransit** — fine technically, but adds
  broker operations overhead. Service Bus is fully managed.
- **NServiceBus** — mature but commercial license; MassTransit is OSS.
- **Custom outbox + raw SDK** — more code, fewer guarantees, slower to
  ship.

## R-3. AI Orchestration

**Decision**: Semantic Kernel (C#/.NET) for the .NET-side orchestration
plumbing (function calling, planners, prompt templates, telemetry
hooks) and a Python 3.12 service using LangChain + LlamaIndex for
retrieval-augmented generation over the pgvector store. The .NET
backend calls the Python service over gRPC for retrieval-heavy tasks
(athlete memory recall, exercise substitution) and embeds Semantic
Kernel directly for inline completions (check-in summarization prompt
assembly).

**Rationale**: Athlete memory is a retrieval problem (longitudinal
history of programs, check-ins, performance), and LlamaIndex over
pgvector is the most mature path for that in Python. Semantic Kernel in
.NET gives us the same first-class observability hook into
OpenTelemetry, the same PII redaction pipeline, and the same prompt
template versioning that Python has, so the evaluation harness in
`ai/services/eval` can evaluate both sides uniformly.

**Alternatives considered**:
- **All Python** — would force the .NET backend over a network hop for
  every AI call, and would split observability between two stacks.
- **All .NET with Semantic Kernel + a managed vector DB** — loses the
  retrieval flexibility and increases per-query cost.
- **Direct OpenAI/Anthropic SDK calls in handlers** — no orchestration,
  no eval gating, no observability; violates Constitution Principle V.

## R-4. Vector Store Indexing Strategy

**Decision**: pgvector with one index per CoachAccount scoped by
`tenant_id` in the index key. Embeddings are 1536-dim `text-embedding-3-small`
(or compatible) generated at write time and stored alongside the source
row. The retrieval path uses tenant filtering at the SQL layer before
the ANN search so the index never sees cross-tenant data.

**Rationale**: Co-locating vectors with the operational store eliminates
a second system to operate, backs up, and version. At MVP scale (≤ 50k
athletes, ≤ 1k tenants) the per-tenant index size is well within
pgvector's HNSW sweet spot. Tenant scoping before ANN keeps the
isolation guarantees from R-1 intact without duplicate work.

**Alternatives considered**:
- **Dedicated vector DB (Pinecone, Qdrant, Weaviate)** — better at very
  large scale, but adds cost and an extra data plane. Premature.
- **Single shared index with post-filter** — leaks candidate vectors
  across tenants at the index layer; rejected for Principle IV.
- **pgvector IVFFlat** — superseded by HNSW for our query pattern
  (high-recall, low-latency retrieval).

## R-5. Circuit-Breaker Topology

**Decision**: Polly v8 resilience pipelines composed at three levels:
(1) per-provider circuit breaker on outbound calls to wearable APIs
and the Python AI service, (2) a global timeout policy enforcing the
performance budgets in SC-002/SC-003/SC-004, and (3) retry with
exponential backoff for transient errors. When the circuit opens,
in-flight work is persisted via the outbox (R-2) and replayed when the
half-open probe succeeds. A `Staleness` indicator is computed from
`outbox.last_success_at` and surfaced to the coach UI per FR-015.

**Rationale**: Constitution Principle III mandates idempotent consumers
and dead-letter handling. Per-provider breakers prevent one bad
wearable vendor from consuming the .NET request thread pool. The
staleness indicator is the user-visible counterpart that lets the coach
decide whether to trust a recent-enough summary or wait.

**Alternatives considered**:
- **Single global breaker** — too coarse: a flaky Fitbit sync would
  block AI summarization.
- **No breaker, just retries** — guarantees head-of-line blocking when
  a provider is down.
- **Service mesh–level breakers (Istio/Linkerd)** — redundant with
  Polly for this app, but a future option if we move to mTLS-only
  traffic.

## R-6. Authentication & Authorization

**Decision**: OIDC against Microsoft Entra ID for coach and athlete
sessions, with the `CoachAccount` claim driving tenant scoping and
per-route policies enforced via ASP.NET Core authorization handlers.
Athletes authenticate against the same tenant but receive a narrower
role that only exposes their own data; the same RLS policies
(R-1) provide defense in depth.

**Rationale**: Constitution Principle IV requires OIDC/OAuth2 with
RBAC/ABAC and managed-vault secrets. Entra ID is the natural choice
given the rest of the Azure stack and supports the social-login flows
athletes will need for low-friction onboarding.

**Alternatives considered**:
- **Auth0 / Clerk** — competent, but duplicates identity infrastructure
  Entra ID already provides.
- **Custom JWT + local users** — rejected; violates managed-vault
  requirement and forces us to own password reset, MFA, etc.

## R-7. Data Volume & Storage Tiering

**Decision**: Operational data in Azure Database for PostgreSQL
Flexible Server (GP tier, 4 vCore / 16 GiB starter SKU with autoscale
to 8 vCore / 32 GiB at the 1k-tenant mark). Vectors stored in the same
pgvector instance. Blob storage for any media uploads (exercise
videos) in the same region. Redis (Azure Cache for Redis, Basic tier
at MVP, Standard at scale) for read-side caching of program
templates and adherence rollups.

**Rationale**: The MVP scale target (SC-007) of 50k athletes × ~50
embeddings per athlete × 1536 dims × 4 bytes ≈ 15 GB of vector data,
which fits comfortably in a single PostgreSQL instance with room to
grow. A managed PaaS Postgres removes the largest operational tax for
a small team.

**Alternatives considered**:
- **Self-managed Postgres on AKS** — saves cost at very high scale,
  premature for MVP.
- **Cosmos DB + native vector search** — more expensive per GB and
  lacks the relational join patterns the program/athlete graph needs.

## R-8. Frontend Architecture

**Decision**: Blazor WebAssembly (PWA) with offline caching of the
last-known adherence view and the active program. The PWA manifest
delivers "install to home screen" on iOS and Android so the system
satisfies the mobile-web constraint in the spec's Out-of-Scope section
(native mobile apps explicitly excluded).

**Rationale**: Constitution pins the frontend to Blazor WASM, and the
PWA path gives the lightest possible athlete experience without
shipping a native app. The offline cache is a small, testable piece
that buys real value for athletes who train in basements with poor
signal.

**Alternatives considered**:
- **Blazor Server** — gives up the offline story and the WASM model
  the constitution calls for.
- **A separate React/Vue frontend** — would require us to defend a
  constitution exception.

## R-9. Observability Stack

**Decision**: OpenTelemetry SDK in .NET and Python exporting OTLP to
Azure Monitor (Application Insights) for distributed tracing, metrics,
and structured logs. The constitution-mandated day-rotated JSON
archive at `logs/{service}/{yyyy-MM-dd}.json` is implemented via a
Serilog file sink for the .NET services and a `python-json-logger`
file handler for the Python services. AI calls additionally emit a
custom `ai.call` event with token count, cost, latency, and outcome
for the evaluation harness in `ai/services/eval`.

**Rationale**: Constitution Principle V is non-negotiable. Azure
Monitor gives us the live query surface, and the on-disk JSON log is
the durable archive that survives a tenant offboarding or a
backend-outage postmortem.

**Alternatives considered**:
- **Self-hosted Grafana + Loki + Tempo** — more work, less benefit
  for a team already in the Azure ecosystem.
- **Datadog / New Relic** — commercial, redundant with Azure Monitor.

## R-10. Evaluation Harness

**Decision**: `ai/services/eval` is a pytest-based harness that runs
regression tests on every AI-touching change in CI. It evaluates (a)
faithfulness against a golden answer set, (b) relevance to the
athlete's stored context, and (c) task success against a rubric
written for each Program-generation and check-in-summarization
prompt. The harness gates merges per Constitution Principle V.

**Rationale**: Constitutional requirement. The harness must be
executable in CI without paid API calls, so we use cached golden
responses for regression and a small live eval on a schedule.

**Alternatives considered**:
- **Ragas only** — good starting point, but we need prompt-specific
  rubrics, not just generic RAG metrics.
- **Manual review only** — does not scale, does not gate CI.

## Summary

All architecture decisions above are derivations from the
constitution plus the spec, including the five clarifications from
`spec.md` Session 2026-07-02. No `NEEDS CLARIFICATION` remains in the
plan. Phase 1 design may proceed.
