# Operations Runbook

This runbook covers routine and incident-response procedures for the
CoachForge platform (T115). For architectural context, see
[`docs/architecture.md`](architecture.md).

## Tenant onboarding

1. Coach signs up via Entra ID OIDC.
2. The OIDC handler (`T012`) creates a `User` row on first login
   (the `users.entra_oid` unique index guarantees one identity per
   coach).
3. A `CoachAccount` is opened with `SubscriptionState = Trial`; the
   `CurrentTenantId` of the request is set to this row's id.
4. PostgreSQL RLS (T011) isolates the tenant's data from this
   point forward; no other code path can read or write across
   tenants.
5. Verifying isolation: `dotnet test tests/CoachForge.Architecture.Tests`
   (T023) plus the cross-tenant integration tests in each user
   story phase.

## Incident: wearable provider outage

Symptom: wearable metrics endpoint returns 200 with a
`degradation` block (`circuitState: open`) or 503 after
`Retry-After` expires. The provider's API is failing or timing out.

1. The Polly circuit breaker (T020) opens after 5 failures within 30s.
   The affected request is enqueued via the outbox (T015) and
   replayed when the half-open probe succeeds.
2. Coach UI shows a staleness indicator (FR-015). The `lastSuccessAt`
   and `stalenessSeconds` fields are computed from the most recent
   successful sync.
3. The wearable ingestion background service (T107) keeps polling
   the outbox; when the provider recovers, the half-open probe
   succeeds and the circuit closes. Subsequent requests succeed.
4. Verifying recovery: re-run `quickstart.md` Scenario 6; expect
   `degradation.circuitState: "closed"` and `stalenessSeconds`
   returning to small values.

## Incident: AI provider outage (program generation or check-in summary)

1. The Polly circuit breaker (T020) opens after repeated failures.
2. `ProgramGenerationClient` (T051) and the check-in summary
   orchestrator return a degraded response: the athlete's last-known
   program or summary is returned with a staleness marker.
3. The outbox (T015) persists the in-flight work; once the
   half-open probe succeeds the work replays automatically.
4. If the provider is permanently down, the coach can still drive
   the workflow manually: `POST /api/v1/programs/{id}/transitions`
   with `targetState: "Approved"` advances the lifecycle without
   the AI call (the system keeps an audit row per transition).

## GDPR/CCPA: per-tenant data export and erasure

- **Export**: `dotnet run --project backend/src/CoachForge.Api -- export --tenant <id>`
  emits a JSON archive of every row carrying that `tenant_id`.
- **Erasure**: T120 background job hard-deletes aggregate rows and
  the embeddings after a 30-day legal hold; audit rows remain
  for 7 years per the Constitution retention default.
