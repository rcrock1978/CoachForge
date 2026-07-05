# Quickstart Validation Guide: CoachForge Core Platform

> Phase 1 output. Runnable validation scenarios that prove the feature works
> end-to-end against the spec, the data model, and the API contracts. This
> guide is a runbook, not an implementation tutorial — code lives in
> `tasks.md` and the implementation phase.

## Prerequisites

- Docker and Docker Compose
- .NET 10 SDK
- Python 3.12
- Node.js 18+ (for Blazor WASM tooling)
- Azure CLI (only for cloud deployments; local dev uses Docker Compose)
- A valid OIDC token from Microsoft Entra ID for the coach account used
  in every scenario below

## Local Development Setup

```bash
# 1. Start local infrastructure
docker compose up -d postgres redis rabbitmq

# 2. Run database migrations
cd backend
dotnet ef database update \
  --project src/CoachForge.Infrastructure \
  --startup-project src/CoachForge.Api

# 3. Start backend API (terminal 1)
dotnet run --project src/CoachForge.Api

# 4. Start AI service (terminal 2)
cd ai
pip install -r requirements.txt
python -m services.program_generation.app

# 5. Start front-end (terminal 3)
cd frontend
dotnet run --project CoachForge.Client
```

Tenant scoping is automatic: the API middleware reads the validated
token, derives the `CoachAccount` claim, and sets the
`app.tenant_id` session variable that PostgreSQL RLS uses to filter
every row. Clients do **not** send a tenant header (see
`contracts/api.md`).

## Validation Scenarios

### Scenario 1: Athlete Profile Creation (US1 / FR-001, FR-013)

**Prerequisites**: Backend API running, auth token for a coach account.

**Steps**:
1. `POST /api/v1/athletes` with a complete payload (see `contracts/api.md`).
2. Verify `201 Created` with a server-assigned UUIDv7 `id`.
3. `GET /api/v1/athletes/{id}` and confirm all fields match.
4. Re-POST the same payload with the same email — expect `409 Conflict`
   (FR-013: email unique within tenant).

**Expected**: Athlete profile is created and immediately readable; the
unique-email rule is enforced.

### Scenario 2: Periodized Program Generation (US2 / FR-002, FR-014)

**Prerequisites**: Athlete profile exists, AI service running.

**Steps**:
1. `POST /api/v1/athletes/{athleteId}/programs/generate` with goal type
   and duration.
2. Within the SC-002 budget (30 seconds), expect a `201 Created`
   response with a fully-formed program in state `InReview`.
3. If the request is still generating past 30 seconds, expect
   `202 Accepted` and poll `GET /api/v1/programs/{id}` until the
   program reaches `Draft` then `InReview`.
4. `POST /api/v1/programs/{id}/transitions` with `targetState: "Approved"`
   to advance the program (per FR-014). Expect `200 OK` with the
   updated program.
5. `POST /api/v1/programs/{id}/transitions` with `targetState: "Active"`
   from `Approved` — expect `200 OK` once the first scheduled session
   is reached.
6. Attempt an illegal transition (e.g. `Active → Approved`) and expect
   `422 Unprocessable Entity`.

**Expected**: Program generation completes within 30 seconds; legal
transitions are accepted; illegal transitions are rejected with
`422`.

### Scenario 3: Workout Logging and Adherence (US3 / FR-004)

**Prerequisites**: Active program exists with scheduled sessions.

**Steps**:
1. `POST /api/v1/workouts` with completed workout data.
2. `GET /api/v1/athletes/{athleteId}/progress` and verify the
   adherence rate reflects the new workout within the SC-004 budget
   (5 seconds).
3. Log the same workout twice with the same `X-Idempotency-Key` —
   expect the second request to return the original `201` response.

**Expected**: Workout is logged once, adherence updates within 5s,
idempotent replay returns the original response.

### Scenario 4: Check-In Submission and Summarization (US5 / FR-007, FR-008)

**Prerequisites**: Athlete with active program.

**Steps**:
1. `POST /api/v1/athletes/{athleteId}/checkins` with mood, soreness,
   energy, and free-text feedback.
2. Expect `201 Created` with `summaryStatus: "pending"`.
3. Poll `GET /api/v1/athletes/{athleteId}/checkins/{id}` and confirm
   `summaryStatus` becomes `ready` within the SC-003 budget (30s).
4. Re-submit a check-in for the same `periodStart` — expect the prior
   record to be replaced (per the spec edge case).
5. `GET /api/v1/athletes/{athleteId}/checkins` and verify the trend
   view includes the new check-in.

**Expected**: Check-in is submitted, summarized within 30s, and the
idempotent re-submit replaces the prior record.

### Scenario 5: Multi-Tenant Isolation (FR-010, SC-005)

**Prerequisites**: Two coach accounts, each with their own auth token.

**Steps**:
1. As Coach A, create an athlete and note the athlete id.
2. As Coach B, call `GET /api/v1/athletes/{CoachA-athlete-id}` with
   Coach B's token.
3. Expect `403 Forbidden` (RLS returns zero rows; the API layer
   surfaces a `403`).
4. Repeat the probe against `GET /api/v1/athletes/{CoachA-athlete-id}/programs`,
   `/checkins`, `/wearable/metrics`, and `/progress` — all must return
   `403`.
5. Run the automated isolation suite: `dotnet test
   tests/CoachForge.Api.Tests --filter Category=MultiTenant`.

**Expected**: No cross-tenant data access at any layer. The
automated suite is the CI gate per SC-005.

### Scenario 6: External Integration Degradation (FR-015)

**Prerequisites**: A wearable provider configured but unreachable
(simulate with the `WEARABLE_FORCE_DOWN=1` env var on the AI service).

**Steps**:
1. `GET /api/v1/athletes/{athleteId}/wearable/metrics`.
2. Expect `200 OK` with the `degradation` block populated:
   `circuitState: "open"`, `stalenessSeconds` growing, and the
   `metrics` reflecting the last-known-good snapshot.
3. Flip the env var to `WEARABLE_FORCE_DOWN=0` and wait for the
   outbox to drain. Expect `degradation.circuitState: "closed"` and
   `stalenessSeconds` returning to small values.
4. Trigger a duplicate check-in summarization request with a failing
   AI provider — expect the request to be persisted to the outbox
   and replayed once the provider recovers; the coach UI shows a
   `pending` summary that resolves without manual intervention.

**Expected**: The system continues to function on last-known-good
data; the staleness indicator is visible; the outbox replays on
recovery; no requests are dropped silently.

### Scenario 7: Program Lifecycle E2E (US2 + US3 + US5)

**Prerequisites**: All services running, valid coach auth.

**Steps**:
1. Create athlete profile (Scenario 1).
2. Generate program and advance it through `InReview → Approved →
   Active` (Scenario 2).
3. Log a completed workout (Scenario 3).
4. Submit a weekly check-in (Scenario 4).
5. Advance the program to `Completed` once the final session is
   logged; advance to `Archived` (coach action).

**Expected**: Each lifecycle transition is reflected in
`audit_events` (one row per transition) and in the program's
`lifecycle` block (`approvedAt`, `completedAt`, `archivedAt`).

### Scenario 8: Scale Assertion (SC-007)

**Prerequisites**: A load-test harness (k6, NBomber, or equivalent).

**Steps**:
1. Seed 1,000 CoachAccounts with 50 athletes each (50,000 athletes
   total) and at least one active program per athlete.
2. Drive the read-heavy dashboard endpoint `GET /api/v1/athletes/{id}`
   at 50 RPS for 5 minutes.
3. Verify p95 latency remains under the 200ms budget defined in
   the constitution's Technical Constraints section.
4. Drive `POST /api/v1/athletes/{athleteId}/programs/generate` at
   1 RPS and verify p95 stays under the SC-002 budget of 30s
   end-to-end.

**Expected**: The MVP-scale workload sustains the latency budgets.

## Running Tests

```bash
# Backend unit + integration tests
cd backend
dotnet test tests/CoachForge.Domain.Tests
dotnet test tests/CoachForge.Application.Tests
dotnet test tests/CoachForge.Infrastructure.Tests
dotnet test tests/CoachForge.Api.Tests

# Architecture tests (enforce Clean Architecture rules)
dotnet test tests/CoachForge.Architecture.Tests

# AI service tests
cd ai
pytest tests/unit
pytest tests/evals  # AI evaluation harness — gates merges

# E2E tests (requires all services running)
cd e2e
dotnet test
```

## CI Smoke Gate

```bash
# Full CI pipeline equivalent
cd backend && dotnet build && dotnet test
cd ai && pytest tests/
cd frontend && dotnet build
```

Expected: All tests pass, no build errors, the architecture test
suite reports zero layer violations, and the AI eval harness is at
or above the configured faithfulness/relevance thresholds.
