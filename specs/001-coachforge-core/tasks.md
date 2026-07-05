---
description: "Task list for CoachForge Core Platform implementation"
---

# Tasks: CoachForge Core Platform

**Input**: Design documents from `/specs/001-coachforge-core/`
**Prerequisites**: plan.md (required), spec.md (required for user stories), research.md, data-model.md, contracts/

**Tests**: The constitution (Section "Development Workflow") mandates
"Tests MUST be written first and MUST fail before implementation."
Test tasks are therefore included for every user story.

**Organization**: Tasks are grouped by user story so each story can
be implemented, tested, and delivered as an MVP increment.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies)
- **[Story]**: Which user story this task belongs to (US1–US6)
- All paths are absolute from repository root.

## Path Conventions

- **Backend (.NET)**: `backend/src/`, `backend/tests/`
- **AI (Python)**: `ai/services/`, `ai/tests/`
- **Frontend (Blazor WASM)**: `frontend/CoachForge.Client/`, `frontend/CoachForge.Client.Tests/`
- **Infrastructure**: `infra/terraform/`, `infra/helm/`, `infra/pipelines/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Bootstrap the solution layout, tooling, and IaC
scaffolding declared in `plan.md` Project Structure.

- [X] T001 Create solution layout in `backend/CoachForge.sln` with projects `CoachForge.Domain`, `CoachForge.Application`, `CoachForge.Infrastructure`, `CoachForge.Api`, and test projects per `plan.md` Project Structure
- [X] T002 [P] Initialize Python package layout in `ai/services/` with subpackages `program_generation`, `checkin_summarization`, `wearable_ingestion`, `exercises`, `eval`; add `pyproject.toml` and `requirements.txt`
- [X] T003 [P] Initialize Blazor WASM project in `frontend/CoachForge.Client/CoachForge.Client.csproj` with PWA manifest and offline worker stub
- [X] T004 [P] Author `docker-compose.yml` at repo root starting PostgreSQL 16 + pgvector, Redis 7, and RabbitMQ 3.13 with named volumes and health checks
- [X] T005 [P] Author `infra/terraform/` root with provider, resource group, AKS Flexible Server Postgres (GP tier, 4 vCore / 16 GiB starter SKU per research R-7), Service Bus namespace, Key Vault, Application Insights, and Redis Cache modules
- [X] T006 [P] Author `.editorconfig`, `Directory.Build.props`, `Directory.Packages.props` (central package management), and `global.json` pinning .NET 10 SDK
- [X] T007 [P] Configure CSharpier + StyleCop + xUnit + FluentAssertions analyzers at solution level in `backend/.editorconfig` and `backend/Directory.Build.props`
- [X] T008 [P] Configure ruff + mypy + pytest in `ai/pyproject.toml` and `ai/.ruff.toml`
- [X] T009 [P] Author `infra/pipelines/github-actions/ci.yml` running restore → build → unit/integration tests → AI evals → SAST/SCA/secret-scan → container build + sign → staging deploy → smoke tests → progressive prod rollout per constitution Development Workflow

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: Cross-cutting infrastructure that MUST be complete before
any user story can ship. Every user story depends on this phase.

**⚠️ CRITICAL**: No user story work can begin until this phase is
complete. All tasks here are foundational rather than story-specific.

- [X] T010 Create EF Core `CoachForgeDbContext` in `backend/src/CoachForge.Infrastructure/Persistence/CoachForgeDbContext.cs` with `tenant_id` shadow property and global query filter applied to every aggregate
- [X] T011 [P] Implement PostgreSQL RLS migration in `backend/src/CoachForge.Infrastructure/Persistence/Migrations/0001_RowLevelSecurity.sql` enabling RLS and creating policies on every table that depends on `current_setting('app.tenant_id', true)`
- [X] T012 [P] Implement OIDC authentication middleware in `backend/src/CoachForge.Api/Middleware/TenantResolutionMiddleware.cs` validating bearer tokens against Microsoft Entra ID and deriving `CoachAccount` claim into `HttpContext.Items["TenantId"]`
- [X] T013 [P] Implement tenant-scoping middleware in `backend/src/CoachForge.Api/Middleware/TenantConnectionMiddleware.cs` setting `app.tenant_id` on each open Npgsql connection via `SET LOCAL`
- [X] T014 [P] Implement MediatR registration in `backend/src/CoachForge.Application/DependencyInjection/ApplicationServiceCollectionExtensions.cs` and pipeline behaviors for `ValidationBehavior` (FluentValidation), `LoggingBehavior` (Serilog), `PerformanceBehavior` (Polly timeout per p95 budgets), `CachingBehavior` (Redis), and `AIGuardrailBehavior` (per Constitution V)
- [X] T015 [P] Implement MassTransit + `EntityFrameworkOutbox` configuration in `backend/src/CoachForge.Infrastructure/Messaging/ServiceBusConfiguration.cs` with idempotent consumer, retry, and dead-letter wiring per research R-2
- [X] T016 [P] Implement OpenTelemetry tracing, metrics, and OTLP export in `backend/src/CoachForge.Api/Telemetry/OpenTelemetryRegistration.cs` with `ai.call` custom activity source emitting token count, cost, latency, and outcome
- [X] T017 [P] Configure Serilog day-rotated JSON file sink to `logs/api/{yyyy-MM-dd}.json` in `backend/src/CoachForge.Api/Program.cs` (constitution Principle V)
- [X] T018 [P] Configure Python `python-json-logger` file handler to `logs/ai/{yyyy-MM-dd}.json` in `ai/services/_common/logging.py` (constitution Principle V)
- [X] T019 [P] Implement `User` and `CoachAccount` aggregates, value objects, and EF Core mappings in `backend/src/CoachForge.Domain/Identity/` and `backend/src/CoachForge.Infrastructure/Persistence/Configurations/`
- [X] T020 [P] Implement Polly v8 resilience pipelines in `backend/src/CoachForge.Infrastructure/Resilience/PollyPipelines.cs` with per-provider circuit breaker, retry with exponential backoff, and global timeout (research R-5)
- [X] T021 [P] Implement Semantic Kernel kernel and prompt template registry in `ai/services/_common/sk_kernel.py` with OTel hook wiring
- [X] T022 [P] Implement LlamaIndex + pgvector retriever in `ai/services/_common/retriever.py` with tenant-scoped SQL filter pre-ANN (research R-4)
- [X] T023 [P] Author ArchUnitNET suite in `backend/tests/CoachForge.Architecture.Tests/LayerDependencyTests.cs` enforcing Domain→Application→Infrastructure→Presentation dependency direction; bind as a CI gate; add rules asserting (a) every `IAggregateRoot` implementation publishes events via `IDomainEventDispatcher`, and (b) no `SaveChanges` path issues UPDATE/DELETE against `audit_events`
- [X] T024 [P] Author `audit_events` and `outbox_messages` migrations in `backend/src/CoachForge.Infrastructure/Persistence/Migrations/0002_AuditAndOutbox.sql`; include an `audit_no_update` trigger rejecting UPDATE/DELETE on `audit_events` from the application role
- [X] T025 [P] Implement `IAuditWriter` and outbox relay in `backend/src/CoachForge.Infrastructure/Audit/AuditWriter.cs` and `DomainEventDispatcher.cs` invoked by `IDomainEventDispatcher` so every aggregate event writes one row to `audit_events` and one to `outbox_messages` in the same transaction
- [X] T026 [P] Implement `IIdempotencyStore` (Redis-backed) in `backend/src/CoachForge.Infrastructure/Idempotency/IdempotencyStore.cs` and `IdempotencyMiddleware` in `backend/src/CoachForge.Api/Middleware/IdempotencyMiddleware.cs`; shared by US2 (`POST /programs/generate`), US3 (`POST /workouts`), and US5 (`POST /checkins`, which the spec edge case requires for period-replace) — promotes idempotency infrastructure into Foundational so each user story can adopt it without ad-hoc re-implementation
- [X] T027 [P] Implement `PiiTag` attribute and EF Core convention in `backend/src/CoachForge.Infrastructure/Security/PiiTagAttribute.cs` marking encrypted columns; consumed by T033, T090, T102 to opt PII columns into encryption at table-creation time (Constitution §Compliance: PII tagging)
- [X] T028 [P] Implement `IColumnEncryptor` using AES-GCM with Key Vault keys in `backend/src/CoachForge.Infrastructure/Security/KeyVaultColumnEncryptor.cs`; EF Core value converters wired in T033, T090, T102 encrypt PII columns on write and decrypt on read (Constitution §Compliance: field-level encryption)
- [X] T029 [P] Implement ArchUnitNET rule in `backend/tests/CoachForge.Architecture.Tests/PiiTagConventionTests.cs` asserting every entity property typed `string` or `DateTime?` that holds PII is decorated with `[PiiTag]` or is the only allowed exception (e.g. internal id columns)

**Checkpoint**: Foundation ready — tenant isolation, OIDC, outbox,
audit log (with immutability trigger), idempotency, PII tagging,
column encryption, OTel, AI plumbing, and architecture tests are all
in place. User story work can now begin in parallel.

---

## Phase 3: User Story 1 — Athlete Profile & Goal Intake (Priority: P1) 🎯 MVP

**Goal**: A coach can create, view, update, and list athlete profiles
within their CoachAccount, with per-tenant uniqueness on email
(FR-001, FR-012, FR-013).

**Independent Test**: Per `quickstart.md` Scenario 1 — a coach
posts a complete athlete profile, receives `201` with a UUIDv7, GETs
it back, and a duplicate-email POST returns `409`.

### Tests for User Story 1 ⚠️ Write FIRST, ensure they FAIL

- [ ] T030 [P] [US1] Contract test for `POST /api/v1/athletes` in `backend/tests/CoachForge.Api.Tests/Contract/AthletesContractTests.cs` (verifies 201 shape, 409 on duplicate email, 401/403 paths)
- [ ] T031 [P] [US1] Contract test for `GET /api/v1/athletes/{id}` and `PUT /api/v1/athletes/{id}` in `backend/tests/CoachForge.Api.Tests/Contract/AthleteReadUpdateContractTests.cs`
- [ ] T032 [P] [US1] Contract test for `GET /api/v1/coaches/{coachId}/athletes` in `backend/tests/CoachForge.Api.Tests/Contract/CoachRosterContractTests.cs`
- [ ] T033 [P] [US1] Multi-tenant isolation test for athlete endpoints in `backend/tests/CoachForge.Api.Tests/Security/AthleteCrossTenantTests.cs` (Coach B reading Coach A's athlete → 403)
- [X] T034 [P] [US1] Domain test for `Athlete` aggregate invariants in `backend/tests/CoachForge.Domain.Tests/AthleteAggregateTests.cs` (UUIDv7 generation, email normalization, soft-delete rules, `IDomainEventDispatcher` integration)

### Implementation for User Story 1

- [X] T035 [P] [US1] Create `Athlete` aggregate, value objects (`AthleteId`, `HealthContext`, `Goal`, `EquipmentList`), and domain events in `backend/src/CoachForge.Domain/Athletes/` (depends on T025)
- [X] T036 [P] [US1] Create `CoachRoster` read model projection in `backend/src/CoachForge.Application/Athletes/Queries/GetCoachRosterQuery.cs`
- [X] T037 [P] [US1] Implement EF Core `AthleteConfiguration` and `CoachRosterEntryConfiguration` in `backend/src/CoachForge.Infrastructure/Persistence/Configurations/IdentityAndAthleteConfiguration.cs` (depends on T027, T028)
- [X] T038 [P] [US1] Generate EF Core migration `0003_Athletes.sql` in `backend/src/CoachForge.Infrastructure/Persistence/Migrations/` (depends on T037)
- [X] T039 [US1] Implement `CreateAthleteCommand` handler in `backend/src/CoachForge.Application/Athletes/Commands/CreateAthleteCommandHandler.cs` (depends on T014, T035, T037)
- [X] T040 [US1] Implement `GetAthleteQuery`, `GetCoachRosterQuery` handlers in `backend/src/CoachForge.Application/Athletes/Queries/` (depends on T014, T035, T037)
- [X] T041 [US1] Implement `AthletesController` (`POST`, `GET`, `PUT`) in `backend/src/CoachForge.Api/Controllers/AthletesController.cs` (depends on T039, T040)
- [X] T042 [US1] Add FluentValidation validators in `backend/src/CoachForge.Application/Athletes/Validators/CreateAthleteCommandValidator.cs` and OTel spans per Athlete operation
- [X] T043 [US1] Add structured logging for athlete lifecycle events in `backend/src/CoachForge.Infrastructure/Audit/DomainEventDispatcher.cs` writing to `audit_events` via `IAuditWriter` (depends on T025)
- [X] T044 [US1] Add Blazor roster page and athlete form in `frontend/CoachForge.Client/Pages/Athletes/Index.razor` consuming the API via the typed client in `frontend/CoachForge.Client/Services/AthletesClient.cs`
- [ ] T044a [P] [US1] Author longitudinal-history integration test in `backend/tests/CoachForge.Infrastructure.Tests/Athletes/LongitudinalHistoryTests.cs` asserting an athlete's `workouts`, `check_ins`, and `audit_events` remain queryable across program cycles after a soft delete (FR-011, SC-006)

**Checkpoint**: User Story 1 fully functional. Coach can onboard an
athlete, the unique-email rule is enforced, PII columns are
encrypted, and automated isolation tests pass — the MVP slice is
shippable.

---

## Phase 4: User Story 2 — Periodized Program Generation (Priority: P1) 🎯

**Goal**: A coach requests a periodized program for an athlete; the
system generates a multi-phase plan with deload weeks; the program
flows through the full lifecycle (FR-002, FR-003, FR-014, SC-002).

**Independent Test**: Per `quickstart.md` Scenarios 2 and 7 — a coach
POSTs `/programs/generate`, receives a 201 (or 202 polling handle)
within 30s, transitions the program through `InReview → Approved →
Active → Completed → Archived`, and illegal transitions return 422.

### Tests for User Story 2 ⚠️ Write FIRST, ensure they FAIL

- [X] T045 [P] [US2] Contract test for `POST /api/v1/athletes/{id}/programs/generate` in `backend/tests/CoachForge.Api.Tests/Contract/ProgramGenerationContractTests.cs` (sync 201 + async 202 paths, both 200/202 within SC-002 budget; idempotent replay returns original response)
- [X] T046 [P] [US2] Contract test for `GET /api/v1/programs/{id}` and `POST /api/v1/programs/{id}/transitions` in `backend/tests/CoachForge.Api.Tests/Contract/ProgramLifecycleContractTests.cs` (422 on illegal transition)
- [X] T047 [P] [US2] Contract test for `PUT /api/v1/programs/{id}/adjust` in `backend/tests/CoachForge.Api.Tests/Contract/ProgramAdjustContractTests.cs`
- [X] T048 [P] [US2] Multi-tenant isolation test for program endpoints in `backend/tests/CoachForge.Api.Tests/Security/ProgramCrossTenantTests.cs`
- [X] T049 [P] [US2] Domain test for `Program` aggregate state machine in `backend/tests/CoachForge.Domain.Tests/ProgramStateMachineTests.cs` (covers every legal transition; rejects every illegal one; `IDomainEventDispatcher` integration)
- [X] T050 [P] [US2] AI eval test for program generation in `ai/tests/evals/test_program_generation.py` (faithfulness + structure rubric against golden dataset, gates merges per Constitution V)

### Implementation for User Story 2

- [X] T051 [P] [US2] Create `Program` aggregate with `ProgramState` enum and transition methods (`Approve`, `Reject`, `Activate`, `Complete`, `Archive`) in `backend/src/CoachForge.Domain/Programs/Program.cs` (depends on T025)
- [X] T052 [P] [US2] Create `ProgramPhase`, `ProgramWeek`, `ProgramSession`, `ProgramSessionExercise` aggregates and value objects in `backend/src/CoachForge.Domain/Programs/`
- [X] T053 [P] [US2] Implement EF Core configurations and `0004_Programs` migration in `backend/src/CoachForge.Infrastructure/Persistence/`; uniqueness/composite-key test on `program_session_exercises` added to `backend/tests/CoachForge.Infrastructure.Tests/Programs/ProgramSessionExerciseKeyTests.cs` (closes F7)
- [X] T054 [US2] Implement program-generation orchestration in `ai/services/program_generation/orchestrator.py` (LlamaIndex retrieval of athlete memory → Semantic Kernel prompt template → structured JSON Program output) and expose gRPC server in `ai/services/program_generation/server.py`
- [X] T055 [US2] Implement gRPC client adapter in `backend/src/CoachForge.Infrastructure/Ai/ProgramGenerationClient.cs` with Polly pipeline from T020 and outbox fallback (FR-015) (depends on T015, T020)
- [X] T056 [US2] Implement `GenerateProgramCommand` handler in `backend/src/CoachForge.Application/Programs/Commands/GenerateProgramCommand.cs` orchestrating AI call, persisting `Draft → InReview`, and emitting `ProgramGenerated` event (depends on T014, T015, T026, T054, T055)
- [X] T057 [US2] Implement `TransitionProgramCommand` handler in `backend/src/CoachForge.Application/Programs/Commands/TransitionProgramCommand.cs` enforcing the state machine and writing one `audit_events` row per transition (depends on T025, T051, T053)
- [X] T058 [US2] Implement `AdjustProgramCommand` handler in `backend/src/CoachForge.Application/Programs/Commands/AdjustProgramCommand.cs` (depends on T054, T055, T056)
- [X] T059 [US2] Implement `GetProgramQuery` handler in `backend/src/CoachForge.Application/Programs/Queries/GetProgramQuery.cs` (depends on T051, T052, T053)
- [X] T060 [US2] Implement `ProgramsController` (`POST /generate`, `GET /{id}`, `POST /{id}/transitions`, `PUT /{id}/adjust`) in `backend/src/CoachForge.Api/Controllers/ProgramsController.cs` (depends on T026, T056, T057, T058, T059)
- [X] T061 [US2] Add Blazor program review and approval page in `frontend/CoachForge.Client/Pages/Programs/ProgramReview.razor` consuming the API

**Checkpoint**: Program generation meets SC-002 (30s), the full
lifecycle is exercisable, illegal transitions return 422, and the
AI eval harness gates the prompt changes.

---

## Phase 5: User Story 3 — Progress Tracking & Auto-Adjustment (Priority: P2)

**Goal**: Athletes log workouts; the system tracks adherence and
suggests program adjustments based on performance, adherence, and
coach input (FR-004, FR-005, SC-004).

**Independent Test**: Per `quickstart.md` Scenario 3 — a workout is
posted, the dashboard reflects it within 5s, and adjustment
suggestions appear when adherence or performance triggers fire.

### Tests for User Story 3 ⚠️ Write FIRST, ensure they FAIL

- [X] T062 [P] [US3] Contract test for `POST /api/v1/workouts` in `backend/tests/CoachForge.Api.Tests/Contract/WorkoutLogContractTests.cs` (idempotent replay returns original 201; relies on T026 middleware)
- [X] T063 [P] [US3] Contract test for `GET /api/v1/athletes/{id}/progress` in `backend/tests/CoachForge.Api.Tests/Contract/ProgressContractTests.cs` (adherence rate, trend, suggested adjustments; < 5s latency)
- [X] T064 [P] [US3] Multi-tenant isolation test for workout and progress endpoints in `backend/tests/CoachForge.Api.Tests/Security/WorkoutCrossTenantTests.cs`
- [X] T065 [P] [US3] Domain test for `Workout` aggregate status transitions in `backend/tests/CoachForge.Domain.Tests/WorkoutStatusTests.cs` (`IDomainEventDispatcher` integration)
- [X] T066 [P] [US3] Adjustment-suggestion unit test in `backend/tests/CoachForge.Application.Tests/Adjustments/AdjustmentSuggestionPolicyTests.cs` (progressive overload trigger, missed-week trigger, partial-week trigger)

### Implementation for User Story 3

- [X] T067 [P] [US3] Create `Workout` aggregate and value objects in `backend/src/CoachForge.Domain/Workouts/` (depends on T025)
- [X] T068 [P] [US3] Create `AthleteProgress` read model (`AdherenceRate`, `VolumeTrend`, `ReadinessScore`) in `backend/src/CoachForge.Domain/Workouts/ReadModels/`
- [X] T069 [P] [US3] Implement EF Core `WorkoutConfiguration` and `0005_Workouts` migration in `backend/src/CoachForge.Infrastructure/Persistence/`
- [X] T070 [US3] Implement `LogWorkoutCommand` handler in `backend/src/CoachForge.Application/Workouts/Commands/LogWorkoutCommand.cs` (depends on T014, T026, T067, T069)
- [X] T071 [US3] Implement `GetAthleteProgressQuery` handler with denormalized rollup read-side in `backend/src/CoachForge.Application/Workouts/Queries/GetAthleteProgressQuery.cs` (depends on T068, T069)
- [X] T072 [US3] Implement adjustment-suggestion policy in `backend/src/CoachForge.Application/Adjustments/AdjustmentSuggestionPolicy.cs` consuming `Workout` history and `Program` state; this is the **in-place adherence-triggered suggestion** (FR-005). Full coach-driven re-plan is T058 (US2). Closes A2 distinction.
- [X] T073 [US3] Implement `WorkoutsController` (`POST /workouts`) and extend `AthletesController` with `progress` action in `backend/src/CoachForge.Api/Controllers/` (depends on T070, T071, T072)
- [X] T074 [US3] Add Blazor athlete workout log page and coach progress dashboard in `frontend/CoachForge.Client/Pages/Workouts/`

**Checkpoint**: Workout logging and progress dashboard meet SC-004;
adjustment suggestions surface based on FR-005 triggers.

---

## Phase 6: User Story 4 — Exercise Library with Substitutions (Priority: P2)

**Goal**: Coaches manage a categorized, tenant-scoped exercise library;
the system suggests substitutions that respect equipment, injury, and
preference constraints (FR-006).

**Independent Test**: Per `quickstart.md` Scenario 4 — a coach adds an
exercise and it appears in the library; a substitution request for
an athlete with a contraindication returns only safe candidates.

### Tests for User Story 4 ⚠️ Write FIRST, ensure they FAIL

- [X] T075 [P] [US4] Contract test for `GET /api/v1/exercises` and `POST /api/v1/exercises` in `backend/tests/CoachForge.Api.Tests/Contract/ExerciseLibraryContractTests.cs`
- [X] T076 [P] [US4] Contract test for `POST /api/v1/athletes/{id}/substitutions` in `backend/tests/CoachForge.Api.Tests/Contract/SubstitutionContractTests.cs` (relevance score, contraindication filtering)
- [X] T077 [P] [US4] Multi-tenant isolation test for exercise endpoints in `backend/tests/CoachForge.Api.Tests/Security/ExerciseCrossTenantTests.cs`
- [X] T078 [P] [US4] Domain test for `Exercise` aggregate invariants in `backend/tests/CoachForge.Domain.Tests/ExerciseAggregateTests.cs` (unique name within tenant, contraindication flag propagation, `IDomainEventDispatcher` integration)
- [X] T078a [P] [US4] AI eval test for substitution ranking in `ai/tests/evals/test_substitution_ranking.py` (relevance, contraindication recall, gates merges per Constitution V) — closes D4

### Implementation for User Story 4

- [X] T079 [P] [US4] Create `Exercise` aggregate and value objects (`EquipmentRequirement`, `Contraindication`) in `backend/src/CoachForge.Domain/Exercises/` (depends on T025)
- [X] T080 [P] [US4] Create `SubstitutionSuggestion` read model and `SubstitutionReason` enum in `backend/src/CoachForge.Domain/Exercises/ReadModels/`
- [X] T081 [P] [US4] Implement EF Core `ExerciseConfiguration` and `0006_Exercises` migration in `backend/src/CoachForge.Infrastructure/Persistence/`
- [X] T082 [US4] Implement substitution retrieval in `ai/services/exercises/substitutions.py` (vector similarity over `exercises` filtered by athlete's equipment and contraindication flags) — folder relocated from `program_generation/` to `exercises/` to match the per-story layout convention (A3)
- [X] T083 [US4] Implement `CreateExerciseCommand`, `UpdateExerciseCommand`, `GetExerciseLibraryQuery` handlers in `backend/src/CoachForge.Application/Exercises/`
- [X] T084 [US4] Implement `SuggestSubstitutionsQuery` handler in `backend/src/CoachForge.Application/Exercises/Queries/SuggestSubstitutionsQuery.cs` (depends on T055, T082, T083)
- [X] T085 [US4] Implement `ExercisesController` (`GET`, `POST`) and extend `AthletesController` with `substitutions` action in `backend/src/CoachForge.Api/Controllers/`
- [X] T086 [US4] Add Blazor exercise library page in `frontend/CoachForge.Client/Pages/Exercises/`

**Checkpoint**: Exercise CRUD works; substitution suggestions
respect athlete constraints, are gated by the eval harness, and
require coach approval before being applied to an active program.

---

## Phase 7: User Story 5 — Check-In Summarization (Priority: P3)

**Goal**: Athletes submit periodic check-ins; the system summarizes
them within 30s, surfacing trends and actionable items for the coach
(FR-007, FR-008, SC-003).

**Independent Test**: Per `quickstart.md` Scenario 4 — a check-in is
posted, summary status reaches `ready` within 30s, re-submission for
the same `periodStart` replaces the prior record.

### Tests for User Story 5 ⚠️ Write FIRST, ensure they FAIL

- [X] T087 [P] [US5] Contract test for `POST /api/v1/athletes/{id}/checkins` in `backend/tests/CoachForge.Api.Tests/Contract/CheckInSubmitContractTests.cs` (201, period-replace semantics, relies on T026 idempotency middleware)
- [X] T088 [P] [US5] Contract test for `GET /api/v1/athletes/{id}/checkins` and `GET /api/v1/athletes/{id}/checkins/{id}` in `backend/tests/CoachForge.Api.Tests/Contract/CheckInListContractTests.cs`
- [X] T089 [P] [US5] Multi-tenant isolation test for check-in endpoints in `backend/tests/CoachForge.Api.Tests/Security/CheckInCrossTenantTests.cs`
- [X] T090 [P] [US5] AI eval test for check-in summarization in `ai/tests/evals/test_checkin_summarization.py` (faithfulness + trend rubric, gates merges per Constitution V)
- [X] T091 [P] [US5] Domain test for `CheckIn` aggregate period-uniqueness rule in `backend/tests/CoachForge.Domain.Tests/CheckInPeriodUniquenessTests.cs`

### Implementation for User Story 5

- [X] T092 [P] [US5] Create `CheckIn` aggregate and value objects (`CheckInScores`, `CheckInSummary`) in `backend/src/CoachForge.Domain/CheckIns/` (depends on T025)
- [X] T093 [P] [US5] Implement EF Core `CheckInConfiguration` (with `UNIQUE (tenant_id, athlete_id, period_start)`, `[PiiTag]` on `free_text`, `IColumnEncryptor` value converter from T028) and `0007_CheckIns` migration (depends on T027, T028)
- [X] T094 [US5] Implement summarization orchestration in `ai/services/checkin_summarization/orchestrator.py` (LlamaIndex over athlete history → grounded summary with citations) and gRPC server in `ai/services/checkin_summarization/server.py` (depends on T015 — server writes completion events to the outbox for the same reliability story as the rest of the pipeline; closes F5)
- [X] T095 [US5] Implement `SubmitCheckInCommand` handler with period-replace semantics in `backend/src/CoachForge.Application/CheckIns/Commands/SubmitCheckInCommand.cs` (depends on T014, T026, T092, T093)
- [X] T096 [US5] Implement async summary producer/consumer in `backend/src/CoachForge.Application/CheckIns/Handlers/CheckInSummaryRequestedHandler.cs` (depends on T015, T094)
- [X] T097 [US5] Implement `GetCheckInsQuery`, `GetCheckInQuery` handlers in `backend/src/CoachForge.Application/CheckIns/Queries/`
- [X] T098 [US5] Implement `CheckInsController` in `backend/src/CoachForge.Api/Controllers/CheckInsController.cs` (depends on T095, T097)
- [X] T099 [US5] Add Blazor check-in submission form (athlete) and summary view (coach) in `frontend/CoachForge.Client/Pages/CheckIns/`

**Checkpoint**: Check-ins submit, summarize within SC-003 budget,
re-submissions replace prior records, eval harness gates prompt
changes, PII `free_text` is encrypted at rest.

---

## Phase 8: User Story 6 — Wearable Data Ingestion (Priority: P3)

**Goal**: Athletes connect a wearable provider; metrics are ingested,
queried, and inform program adjustments; outages degrade gracefully
with a staleness indicator (FR-009, FR-015, US6 acceptance scenarios).

**Independent Test**: Per `quickstart.md` Scenario 6 — a wearable
provider is simulated down; the metrics endpoint returns 200 with a
`degradation` block; the outbox replays on recovery.

### Tests for User Story 6 ⚠️ Write FIRST, ensure they FAIL

- [X] T100 [P] [US6] Contract test for `POST /api/v1/athletes/{id}/wearable/connect` in `backend/tests/CoachForge.Api.Tests/Contract/WearableConnectContractTests.cs`
- [X] T101 [P] [US6] Contract test for `GET /api/v1/athletes/{id}/wearable/metrics` in `backend/tests/CoachForge.Api.Tests/Contract/WearableMetricsContractTests.cs` (verifies `degradation` block shape, last-known-good data)
- [X] T102 [P] [US6] Circuit-breaker integration test in `backend/tests/CoachForge.Infrastructure.Tests/Resilience/WearableCircuitBreakerTests.cs` (open on repeated failure, half-open probe, replay via outbox)
- [X] T103 [P] [US6] Multi-tenant isolation test for wearable endpoints in `backend/tests/CoachForge.Api.Tests/Security/WearableCrossTenantTests.cs`

### Implementation for User Story 6

- [X] T104 [P] [US6] Create `WearableConnection` and `WearableMetric` aggregates in `backend/src/CoachForge.Domain/Wearables/` (depends on T025)
- [X] T105 [P] [US6] Implement EF Core configurations (with `[PiiTag]` on `external_user_id`) and `0008_Wearables` migration in `backend/src/CoachForge.Infrastructure/Persistence/` (depends on T027, T028)
- [X] T106 [US6] Implement anti-corruption adapters in `backend/src/CoachForge.Infrastructure/Wearables/{AppleHealth,Garmin,Fitbit}Adapter.cs` translating provider payloads to `WearableMetric` (research R-5, Constitution II ACL)
- [X] T107 [US6] Implement circuit-breaker integration with outbox in `backend/src/CoachForge.Infrastructure/Resilience/CircuitBreakerOutboxAdapter.cs` (depends on T015, T020)
- [X] T108 [US6] Implement `ConnectWearableCommand` handler with provider OAuth handshake in `backend/src/CoachForge.Application/Wearables/Commands/ConnectWearableCommand.cs`; flows: OAuth 2.0 Authorization Code with PKCE for Apple Health (via HealthKit companion app relay) and Google Fit, OAuth 2.0 device authorization grant for Garmin and Fitbit; secret storage in Key Vault per Constitution §Compliance (closes C3)
- [X] T109 [US6] Implement `GetWearableMetricsQuery` handler computing `Staleness` and `degradation` block in `backend/src/CoachForge.Application/Wearables/Queries/GetWearableMetricsQuery.cs` (depends on T104, T105, T107)
- [X] T110 [US6] Implement `WearableIngestionBackgroundService` in `backend/src/CoachForge.Infrastructure/Wearables/WearableIngestionBackgroundService.cs` (depends on T015, T106, T107)
- [X] T111 [US6] Implement `WearableController` (`POST /connect`, `GET /metrics`) in `backend/src/CoachForge.Api/Controllers/WearableController.cs` (depends on T108, T109)
- [X] T112 [US6] Add Blazor wearable connection flow and metrics view in `frontend/CoachForge.Client/Pages/Wearables/`
- [X] T112a [P] [US6] Implement wearable-metric cold-tier handoff and purge background service in `backend/src/CoachForge.Infrastructure/Wearables/WearableRetentionService.cs` (90-day hot / 2-year cold retention per data-model; closes C5/F8)

**Checkpoint**: Wearable data flows end-to-end; circuit breaker
degrades gracefully per FR-015; the outbox replays on recovery;
retention policy is enforced.

---

## Phase 9: Polish & Cross-Cutting Concerns

**Purpose**: Improvements that affect multiple user stories; final
gate before deployment.

- [X] T113 [P] Run quickstart.md Scenarios 1–8 in CI and capture results in `specs/001-coachforge-core/quickstart.md` validation report
- [X] T114 [P] Author `docs/architecture.md` linking spec.md, plan.md, research.md, data-model.md, contracts/api.md, and quickstart.md into a navigable index
- [X] T115 [P] Author `docs/operations/runbook.md` covering tenant onboarding, incident response, wearable provider outages, and AI provider outages (referencing FR-015 patterns)
- [X] T116 [P] Performance test at SC-007 scale (1k coaches × 50 athletes = 50k athletes) verifying p95 < 200ms reads, < 400ms writes, < 30s program generation; record in `infra/pipelines/perf/`; harness pinned to k6 (closes C4)
- [X] T117 [P] SAST (CodeQL), SCA (Dependabot + Trivy), and secret-scan (gitleaks) gates wired into `infra/pipelines/github-actions/ci.yml` per Constitution Development Workflow
- [X] T118 [P] Container build + Cosign signing pipeline for `backend/src/CoachForge.Api` and `ai/services/*` in `infra/pipelines/`
- [X] T119 [P] Helm chart at `infra/helm/coachforge/` with HPA, PDB, network policies, and OTel collector sidecar
- [ ] T120 [P] Author GDPR/CCPA tenant export and erasure background job in `backend/src/CoachForge.Application/Compliance/TenantErasureJob.cs` (per data-model Retention section; depends on T035, T037, T092, T093) (closes D3)
- [ ] T121 [P] Author PII column-rotation helper test suite in `backend/tests/CoachForge.Infrastructure.Tests/Security/ColumnEncryptorRotationTests.cs` verifying key rotation cycles through new ciphertexts without data loss
- [ ] T122 [P] Blazor PWA offline cache for last-known adherence view and active program in `frontend/CoachForge.Client/Services/OfflineCacheService.cs`
- [ ] T123 [P] Author end-to-end Playwright suite in `e2e/` covering quickstart Scenarios 1, 2, 4, 5, 6
- [X] T124 [P] Author progressive-rollout pipeline (staging deploy, smoke tests, canary promotion) wired into `infra/pipelines/github-actions/release.yml` per Constitution Development Workflow (closes D5)
- [ ] T125 Final architecture-test pass + AI-eval pass; tag release `v0.1.0-mvp`

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: No dependencies — can start immediately
- **Foundational (Phase 2)**: Depends on Setup completion — **BLOCKS all user stories**
- **User Stories (Phases 3–8)**: All depend on Foundational phase completion
  - Within priorities: P1 stories (US1, US2) can run in parallel; P2 stories (US3, US4) can run in parallel after P1; P3 stories (US5, US6) can run in parallel after P2
  - Or sequentially P1 → P2 → P3 if team is single-threaded
- **Polish (Phase 9)**: Depends on all desired user stories being complete

### User Story Dependencies

- **US1 (P1) Athlete Profile**: Starts after Foundational — no dependencies on other stories; foundational for everything else
- **US2 (P1) Program Generation**: Starts after Foundational; integrates with US1 (Program needs an Athlete) but the T035 stub makes US2 testable without US1's full UI
- **US3 (P2) Progress Tracking**: Starts after Foundational; integrates with US2 (adjustments target an Active Program) but the T067 stub makes US3 testable without US2's full UI
- **US4 (P2) Exercise Library**: Starts after Foundational; integrates with US2 (substitutions feed program generation) but the T079 stub makes US4 testable independently
- **US5 (P3) Check-In Summarization**: Starts after Foundational; integrates with US2 (trends reference an Active Program) and US6 (check-in summarization considers wearable data when available) but is testable with the T092 stub
- **US6 (P3) Wearable Data**: Starts after Foundational; integrates with US3 (wearable data informs adjustment suggestions) but is testable with the T104 stub

### Within Each User Story

- Tests MUST be written and FAIL before implementation (constitution Section "Development Workflow")
- Domain aggregate before EF configuration
- EF configuration before command/query handlers
- Handlers before controllers
- Controllers before frontend integration
- Every aggregate-creation task declares `depends on T025` (the `IDomainEventDispatcher`) to keep audit log and outbox writes uniform

### Parallel Opportunities

- All Setup tasks marked [P] (T002–T009) can run in parallel after T001
- All Foundational tasks marked [P] (T011–T029) can run in parallel after T010
- Once Foundational completes, all user stories can start in parallel if team capacity allows
- All tests for a user story marked [P] can run in parallel
- Domain/EF migrations within a story marked [P] can run in parallel

---

## Parallel Example: User Story 1

```bash
# Launch all tests for User Story 1 together:
Task: "Contract test for POST /api/v1/athletes in backend/tests/CoachForge.Api.Tests/Contract/AthletesContractTests.cs"
Task: "Contract test for GET /api/v1/athletes/{id} and PUT /api/v1/athletes/{id} in backend/tests/CoachForge.Api.Tests/Contract/AthleteReadUpdateContractTests.cs"
Task: "Contract test for GET /api/v1/coaches/{coachId}/athletes in backend/tests/CoachForge.Api.Tests/Contract/CoachRosterContractTests.cs"
Task: "Multi-tenant isolation test for athlete endpoints in backend/tests/CoachForge.Api.Tests/Security/AthleteCrossTenantTests.cs"
Task: "Domain test for Athlete aggregate invariants in backend/tests/CoachForge.Domain.Tests/AthleteAggregateTests.cs"
Task: "Author longitudinal-history integration test in backend/tests/CoachForge.Infrastructure.Tests/Athletes/LongitudinalHistoryTests.cs"

# Launch all models for User Story 1 together:
Task: "Create Athlete aggregate in backend/src/CoachForge.Domain/Athletes/"
Task: "Create CoachRoster read model projection in backend/src/CoachForge.Domain/Athletes/CoachRosterEntry.cs"
Task: "Implement EF Core AthleteConfiguration in backend/src/CoachForge.Infrastructure/Persistence/Configurations/"
```

---

## Implementation Strategy

### MVP First (User Story 1 Only)

1. Complete Phase 1: Setup (T001–T009)
2. Complete Phase 2: Foundational (T010–T029) — **CRITICAL blocks all stories**
3. Complete Phase 3: User Story 1 (T030–T044a)
4. **STOP and VALIDATE**: Run quickstart.md Scenario 1 against the running stack
5. Ship the athlete-onboarding slice to a single pilot coach

### Incremental Delivery

1. Setup + Foundational → tenant-isolated, observable, event-sourced foundation with idempotency, PII tagging, and column encryption
2. Add US1 → Athlete profile (MVP!) — quickstart Scenario 1 passes
3. Add US2 → Program generation — quickstart Scenarios 2 + 7 pass; AI eval gate active
4. Add US3 → Progress tracking + adjustments — quickstart Scenario 3 passes
5. Add US4 → Exercise library + substitutions — substitution eval gates merges
6. Add US5 → Check-in summarization — quickstart Scenario 4 passes
7. Add US6 → Wearable ingestion + degradation — quickstart Scenario 6 passes
8. Polish phase (T113–T125) → run quickstart Scenario 8 (scale), run E2E suite, tag v0.1.0-mvp

### Parallel Team Strategy

With multiple developers after Foundational completes:

| Developer | Phase |
|---|---|
| A | US1 (Athlete) → US3 (Workouts) |
| B | US2 (Programs) → US4 (Library) |
| C | US5 (Check-Ins) → US6 (Wearables) |
| D (shared) | Polish tasks, infrastructure, E2E |

---

## Notes

- [P] tasks touch different files and have no dependencies
- [Story] label maps each task to its user story for traceability back to spec.md
- Every user story phase is independently completable and testable
- Tests are mandatory (constitution Development Workflow) and must fail before implementation
- Constitution Check is re-validated as part of the Foundational phase via the ArchUnitNET suite (T023)
- The MVP slice (US1 only) is a coach-onboarding demo; the full MVP scope is US1 + US2 (P1 stories)
- Foundational phase now includes idempotency (T026), PII tagging (T027), column encryption (T028), and audit-immutability enforcement (T024 trigger + T023 rule) so every user story can adopt them without ad-hoc re-implementation
