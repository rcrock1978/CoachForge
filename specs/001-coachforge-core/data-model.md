# Data Model: CoachForge Core Platform

**Feature**: 001-coachforge-core
**Date**: 2026-07-02

This data model is the canonical shape that the Domain layer and the
EF Core mappings implement. Every table carries a `tenant_id` (the
`CoachAccount.Id`) and is protected by the PostgreSQL row-level
security policy described in `research.md` R-1.

## Conventions

- **Primary keys** are UUIDv7 generated server-side. UUIDv7 gives
  time-ordered keys (better B-tree locality than UUIDv4) while still
  being globally unique.
- **`tenant_id`** is a `uuid NOT NULL` foreign key to
  `coach_accounts.id`. A composite unique index is declared on any
  column the spec requires to be unique within a tenant
  (e.g. `athletes(tenant_id, email)`).
- **`created_at` / `updated_at`** are `timestamptz` and set by the
  infrastructure layer.
- **Soft delete** uses `deleted_at timestamptz NULL` rather than row
  removal, to preserve longitudinal history per FR-011.
- **PII** fields (email, date of birth, health notes) are encrypted at
  the column level with `pgcrypto` keys held in Azure Key Vault, per
  Constitution Principle IV.
- **Audit** uses an append-only `audit_events` table populated by a
  domain-event handler; the same handler publishes to Service Bus
  via the outbox.

## Entities

### coach_accounts

The tenant root. One row per coaching practice (one human coach per
spec, but the model permits future assistant-coach expansion that is
explicitly out of scope for MVP).

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| display_name | text NOT NULL | |
| owner_user_id | uuid NOT NULL FK → users | The coach's identity |
| subscription_state | text NOT NULL | `trial` / `active` / `suspended` |
| created_at, updated_at | timestamptz | |

### users

Identity rows mirror Entra ID subject claims. One user may own one
`coach_account`.

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| entra_oid | text UNIQUE NOT NULL | OIDC subject claim |
| email | citext NOT NULL | PII |
| display_name | text NOT NULL | |
| created_at, updated_at | timestamptz | |

### athletes

| Field | Type | Notes |
|---|---|---|
| id | uuid PK (UUIDv7) | Server-generated; unique within tenant per FR-013 |
| tenant_id | uuid NOT NULL FK → coach_accounts | RLS key |
| email | citext NOT NULL | PII; unique per `(tenant_id, email)` |
| display_name | text NOT NULL | |
| date_of_birth | date | PII, encrypted |
| sex | text | Optional |
| height_cm, weight_kg | numeric | Optional baseline |
| training_experience | text | `beginner` / `intermediate` / `advanced` |
| available_equipment | jsonb | Equipment list (e.g. `["barbell","dumbbell"]`) |
| goals | jsonb | Goal objects: type, target, priority |
| health_context | jsonb | Injuries, conditions, medications (PII, encrypted) |
| timezone | text NOT NULL | IANA tz; drives check-in cadence |
| check_in_cadence | text NOT NULL DEFAULT `'weekly'` | Per Athlete; spec assumption |
| deleted_at | timestamptz NULL | |
| created_at, updated_at | timestamptz | |

**Uniqueness**: `UNIQUE (tenant_id, email)`. No global uniqueness.
**Index**: `(tenant_id, deleted_at)`, plus a GIN index on
`goals` and `health_context` for filtered lookups.

### programs

A periodized training plan. Lifecycle per FR-014.

| Field | Type | Notes |
|---|---|---|
| id | uuid PK (UUIDv7) | |
| tenant_id | uuid NOT NULL | |
| athlete_id | uuid NOT NULL FK → athletes | |
| state | text NOT NULL | `Draft` / `InReview` / `Approved` / `Active` / `Completed` / `Archived` |
| title | text NOT NULL | |
| goal_snapshot | jsonb | Frozen copy of athlete goals at generation time |
| equipment_snapshot | jsonb | Frozen equipment list |
| start_date, end_date | date | Planned window |
| approved_at, completed_at, archived_at | timestamptz NULL | Lifecycle timestamps |
| approved_by_user_id | uuid NULL | |
| created_at, updated_at | timestamptz | |

**State transitions** (enforced in the Domain layer, not in the DB):
```
Draft → InReview → Approved → Active → Completed → Archived
                ↓
              Draft  (rejection returns to draft, optional)
```

**Indexes**: `(tenant_id, athlete_id, state)` for the active-program
lookup that drives the dashboard; `(tenant_id, state, updated_at)` for
the InReview queue.

### program_phases, program_weeks, program_sessions

Hierarchical decomposition of a program.

| Table | Key fields |
|---|---|
| `program_phases` | id, program_id FK, name (e.g. `Hypertrophy Block 1`), order_index, deload_flag |
| `program_weeks` | id, phase_id FK, week_index, theme |
| `program_sessions` | id, week_id FK, day_index, planned_date, prescribed_session_json |

Each row carries `tenant_id` for RLS and a denormalized
`program_id` for fast filtering.

### workouts

The athlete-side log of an actual session.

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| program_id | uuid FK → programs | Nullable for ad-hoc workouts |
| program_session_id | uuid FK → program_sessions NULL | The prescribed session, if any |
| athlete_id | uuid NOT NULL FK → athletes | |
| status | text NOT NULL | `scheduled` / `completed` / `partial` / `missed` |
| performed_at | timestamptz | When the athlete logged it |
| actual_session_json | jsonb | Sets, reps, loads actually performed |
| rpe | numeric NULL | Rate of perceived exertion (1–10) |
| notes | text | Optional athlete notes |
| created_at, updated_at | timestamptz | |

**Indexes**: `(tenant_id, athlete_id, performed_at desc)` for the
adherence dashboard (SC-004).

### check_ins

A periodic submission per Athlete per Cadence window. The most
recent submission for a `(athlete_id, period_start)` wins (spec edge
case).

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| athlete_id | uuid NOT NULL FK → athletes | |
| period_start | date NOT NULL | First day of the cadence window |
| period_end | date NOT NULL | |
| mood_score | smallint NULL | 1–5 |
| soreness_score | smallint NULL | 1–5 |
| energy_score | smallint NULL | 1–5 |
| free_text | text | Subjective feedback (PII, encrypted) |
| self_reported_adherence | numeric | % of planned sessions completed |
| summary | text NULL | AI-generated summary, populated async |
| summary_generated_at | timestamptz NULL | |
| summary_citations | jsonb NULL | Source check-in ids the summary is grounded against |
| created_at, updated_at | timestamptz | |

**Uniqueness**: `UNIQUE (tenant_id, athlete_id, period_start)`.
**Index**: `(tenant_id, athlete_id, period_start desc)` for trend view.

### exercises

The library. Each `coach_account` has its own library
(spec calls it "their" library; no cross-tenant sharing in MVP).

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| name | text NOT NULL | |
| category | text NOT NULL | `squat` / `hinge` / `push` / `pull` / `carry` / `core` / `conditioning` |
| primary_muscles | text[] | |
| equipment_required | text[] | |
| difficulty | smallint | 1–5 |
| contraindications | text[] | Injury flags that exclude the exercise |
| media_url | text NULL | Azure Blob URL for demo video |
| substitution_targets | uuid[] | FK to other `exercises.id` for hard-coded rules |
| created_at, updated_at | timestamptz | |

**Uniqueness**: `UNIQUE (tenant_id, name)`.

### program_session_exercises

Junction between `program_sessions` and `exercises`, carrying the
prescription (sets, reps, load, tempo, rest).

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| session_id | uuid FK → program_sessions | |
| exercise_id | uuid FK → exercises | |
| order_index | int | |
| sets, reps | int | |
| load_kg | numeric NULL | |
| tempo | text NULL | e.g. `3-1-1-0` |
| rest_seconds | int NULL | |
| coach_note | text NULL | |

### wearable_connections

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| athlete_id | uuid NOT NULL FK → athletes | |
| provider | text NOT NULL | `apple_health` / `garmin` / `fitbit` |
| external_user_id | text NOT NULL | Provider-side identifier |
| status | text NOT NULL | `connected` / `disconnected` / `error` |
| last_sync_at | timestamptz NULL | |
| circuit_state | text NOT NULL | `closed` / `open` / `half_open` (Polly) |
| created_at, updated_at | timestamptz | |

**Uniqueness**: `UNIQUE (tenant_id, athlete_id, provider)`.

### wearable_metrics

Time-series rows ingested from the provider.

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| athlete_id | uuid NOT NULL FK → athletes | |
| provider | text NOT NULL | |
| metric_type | text NOT NULL | `hrv` / `resting_hr` / `sleep_minutes` / `activity_kcal` / `steps` |
| metric_value | numeric NOT NULL | |
| recorded_at | timestamptz NOT NULL | |
| ingested_at | timestamptz NOT NULL DEFAULT now() | |

**Index**: `(tenant_id, athlete_id, metric_type, recorded_at desc)`.

### audit_events

Append-only log of state transitions and security-relevant actions,
per FR-014 and Principle IV.

| Field | Type | Notes |
|---|---|---|
| id | bigserial PK | Monotonic for write perf |
| tenant_id | uuid NOT NULL | |
| actor_user_id | uuid NULL | The coach or athlete who acted |
| aggregate_type | text NOT NULL | `program` / `workout` / `check_in` / `athlete` |
| aggregate_id | uuid NOT NULL | |
| event_type | text NOT NULL | e.g. `program.approved` |
| payload | jsonb NOT NULL | Event body |
| occurred_at | timestamptz NOT NULL | |

No `updated_at`, no `deleted_at`. Inserts only.

### outbox_messages

Transactional outbox per Constitution Principle III.

| Field | Type | Notes |
|---|---|---|
| id | uuid PK | |
| tenant_id | uuid NOT NULL | |
| aggregate_id | uuid NOT NULL | |
| message_type | text NOT NULL | Fully qualified .NET type |
| payload | jsonb NOT NULL | |
| created_at | timestamptz NOT NULL | |
| dispatched_at | timestamptz NULL | Set by the relay on publish |
| attempt_count | int NOT NULL DEFAULT 0 | |
| dead_lettered_at | timestamptz NULL | |

**Index**: `(dispatched_at NULLS FIRST, created_at)` for the
publisher's poll query.

## Entity Relationships

```
coach_accounts 1───* athletes
coach_accounts 1───* exercises
coach_accounts 1───* users (owner)
athletes       1───* programs
programs       1───* program_phases 1───* program_weeks 1───* program_sessions
                                                          │
                                                          └──* program_session_exercises *───1 exercises
programs       1───* workouts
athletes       1───* check_ins
athletes       1───* wearable_connections 1───* wearable_metrics
(All tables)   ───* audit_events
(All aggregates) ───* outbox_messages
```

## Validation Rules

- Athlete email validated at the API edge with
  `EmailAddressAttribute` and rejected if already present in
  `(tenant_id, email)`.
- Program state transitions validated in the Domain layer
  (`Program.Approve`, `Program.Reject`, etc.) — the DB has no
  `CHECK` constraint on `state` so we can evolve the lifecycle
  without migrations.
- Workout `status` transitions: `scheduled → completed | partial |
  missed` only.
- Check-in `period_start` is the Monday of the cadence window
  (weekly cadence is the spec default).
- Wearable metrics older than 90 days MAY be archived to cold
  storage; this is a background job, not a write-time check.

## Concurrency

- All aggregate roots (Athlete, Program, Workout, CheckIn, Exercise)
  carry a `xmin` (PostgreSQL system column) mapped via EF Core's
  `UseXminAsConcurrencyToken`. Optimistic concurrency is enforced at
  the application layer; the outbox guarantees the corresponding
  events publish in the same transaction.

## Retention

- Athletes, programs, workouts, check-ins: retained for the life of
  the CoachAccount plus 30 days, per Constitution Principle IV
  (GDPR/CCPA: per-tenant export/delete capability is a v1 feature
  delivered via a background erasure job that hard-deletes the
  row, the embeddings, and the audit_events referencing it after
  the legal hold window).
- Wearable metrics: 90 days hot, 2 years cold, then purged.
- Audit events: 7 years (regulatory default for health-adjacent
  data).
