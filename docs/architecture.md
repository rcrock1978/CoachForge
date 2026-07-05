# Architecture

This document indexes the canonical design artifacts for CoachForge
(T114). Read in order; each artifact references the next.

1. [spec.md](../001-coachforge-core/spec.md) — the source of truth (Constitution I)
2. [plan.md](../001-coachforge-core/plan.md) — tech stack, structure, constitution check
3. [research.md](../001-coachforge-core/research.md) — architecture decisions R-1..R-10
4. [data-model.md](../001-coachforge-core/data-model.md) — entities, indexes, retention
5. [contracts/api.md](../001-coachforge-core/contracts/api.md) — REST surface
6. [quickstart.md](../001-coachforge-core/quickstart.md) — runnable validation scenarios
7. [tasks.md](../001-coachforge-core/tasks.md) — implementation breakdown

## Layer map

```
Presentation (Blazor WASM PWA)  -> Application -> Domain
                                       \-> Infrastructure -> Persistence (PostgreSQL+pgvector)
                                                        \-> Messaging (Azure Service Bus)
                                                        \-> AI (Python gRPC)
```

The Domain layer has zero framework dependencies. RLS in PostgreSQL
plus a per-request middleware that sets the `app.tenant_id` session
variable guarantees tenant isolation by construction. The
transactional outbox writes one row to `audit_events` and one to
`outbox_messages` per domain event, atomically.

## Local development

```bash
docker compose up -d postgres redis rabbitmq
cd backend && dotnet run --project src/CoachForge.Api
```

## Production topology

Azure AKS with the modules in `infra/terraform/modules/`. CI is in
`infra/pipelines/github-actions/ci.yml`; release pipeline in
`infra/pipelines/github-actions/release.yml`.
