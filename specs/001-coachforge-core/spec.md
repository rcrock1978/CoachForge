# Feature Specification: CoachForge Core Platform

**Feature Branch**: `001-coachforge-core`

**Created**: 2026-07-01

**Status**: Draft

**Input**: User description: "PRD MSP-17 — CoachForge: AI training-program builder with athlete memory for online coaches."

## Clarifications

### Session 2026-07-02

- Q: How should an athlete be uniquely identified within and across a coach's roster? → A: CoachAccount-scoped UUID + unique email within tenant.
- Q: What states should a Program move through from generation to completion? → A: Draft → InReview → Approved → Active → Completed → Archived.
- Q: What is the target scale for the initial release, used to size infrastructure, indexing, and caching? → A: ≤ 1,000 active coaches, ≤ 50 athletes per coach, ≤ 50k athletes total.
- Q: How should the system behave when an external integration (wearable provider or AI inference) is unavailable or fails? → A: Circuit-breaker with auto-queueing — async retry when provider recovers.
- Q: Which items are explicitly out of scope for the MVP? → A: Multi-coach practices, payments, in-app messaging, native mobile.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Athlete Profile & Goal Intake (Priority: P1)

An online coach registers an athlete by capturing their profile, health context,
goals, and baseline metrics. The system stores this information and makes it
available for program design.

**Why this priority**: Athlete profiles are the foundation of all downstream
features — no programs can be generated or adjusted without a profile.

**Independent Test**: A coach can create a complete athlete profile with goals
and health context, then view the saved profile immediately.

**Acceptance Scenarios**:

1. **Given** a coach with an active account, **When** they enter a new athlete's
   personal details, goals, and health context, **Then** the athlete profile is
   saved and immediately viewable in the coach's roster.
2. **Given** an existing athlete profile, **When** the coach updates the goals
   or health context, **Then** the changes are saved and reflected immediately.

---

### User Story 2 - Periodized Program Generation (Priority: P1)

A coach requests a training program for an athlete. The system generates a
periodized program aligned with the athlete's goals, experience level, and
available equipment.

**Why this priority**: Program generation is the core value proposition —
generating personalized, structured programs at scale is what differentiates
this product.

**Independent Test**: A coach selects an athlete with a completed profile,
requests program generation, and receives a structured multi-phase program
within seconds.

**Acceptance Scenarios**:

1. **Given** an athlete with a completed profile, **When** the coach requests
   program generation, **Then** a periodized program is produced with clear
   phases, progressive overload, and deload periods.
2. **Given** a generated program, **When** the coach reviews it, **Then** they
   can approve, modify, or reject it before it is visible to the athlete.

---

### User Story 3 - Progress Tracking & Auto-Adjustment (Priority: P2)

As an athlete completes workouts and logs progress, the system tracks adherence
and performance trends. When the athlete deviates from the plan or when the
coach identifies a need, the system suggests or applies program adjustments.

**Why this priority**: Continuous adaptation keeps programs relevant and
effective; without it, programs become static plans that lose personalization
over time.

**Independent Test**: An athlete logs a completed workout with actual
performance data, and the coach can see updated adherence and the system's
adjustment suggestions based on that data.

**Acceptance Scenarios**:

1. **Given** an active program with logged workouts, **When** an athlete
   consistently exceeds prescribed loads, **Then** the system suggests
   progression adjustments for coach approval.
2. **Given** a missed or partially completed week, **When** the coach views the
   program, **Then** adherence metrics are displayed and the system suggests
   compensatory adjustments.

---

### User Story 4 - Exercise Library with Substitutions (Priority: P2)

A coach manages a library of exercises with descriptions, categories, and
equipment requirements. When generating or adjusting a program, the system can
suggest appropriate substitutions based on available equipment, injury
restrictions, or athlete preferences.

**Why this priority**: Exercise variety and substitution capability ensure
programs remain practical and adaptable to individual constraints.

**Independent Test**: A coach can add a new exercise to the library, then see
it appear as a substitution option when generating a program for an athlete
with matching constraints.

**Acceptance Scenarios**:

1. **Given** an exercise library with categorized exercises, **When** a coach
   adds a new exercise with attributes, **Then** it appears in the library and
   is available for program inclusion.
2. **Given** an athlete with a reported injury or equipment limitation, **When**
   the system generates or adjusts a program, **Then** it automatically
   suggests substitutions that respect those constraints.

---

### User Story 5 - Check-In Summarization (Priority: P3)

An athlete completes a periodic check-in (e.g., weekly) covering how they are
feeling, adherence challenges, and subjective feedback. The system summarizes
this for the coach, highlighting actionable items and trends.

**Why this priority**: Check-in summarization reduces coach overhead in
reviewing athlete feedback, allowing them to focus attention where it is most
needed.

**Independent Test**: An athlete submits a check-in, and the coach receives a
concise summary highlighting key signals, concerns, and trends within 30
seconds.

**Acceptance Scenarios**:

1. **Given** an active program, **When** an athlete submits a check-in with
   subjective feedback and adherence data, **Then** the coach receives a
   structured summary with highlighted concerns and trends.
2. **Given** multiple consecutive check-ins from the same athlete, **When** the
   coach views the history, **Then** trends in adherence, mood, and feedback
   are surfaced.

---

### User Story 6 - Wearable Data Ingestion (Priority: P3)

The system ingests data from wearable devices (heart rate, sleep, activity
volume) to enrich athlete context and inform program adjustments.

**Why this priority**: Wearable data provides objective physiological signals
that complement subjective check-ins, enabling more precise training load
management.

**Independent Test**: An athlete connects a wearable data source, and the
coach can see the ingested metrics alongside the athlete's training data
within the platform.

**Acceptance Scenarios**:

1. **Given** an athlete with a linked wearable account, **When** new wearable
   data is available, **Then** the system ingests it and surfaces relevant
   metrics (activity volume, recovery signals) to the coach.
2. **Given** ingested wearable data, **When** the coach views an athlete's
   readiness, **Then** the data informs program adjustment recommendations.

---

### Edge Cases

- What happens when an athlete has no logged data for an extended period?
  The system flags inactivity and notifies the coach for follow-up.
- How does the system handle an athlete who switches goals mid-program?
  The system supports goal revision and re-generates the program plan from the
  current point.
- How are concurrent check-ins handled if an athlete submits twice in the same
  period? The most recent check-in replaces the prior one for the same period.
- What happens when wearable data is unavailable or disconnected?
  The system continues with subjective check-ins, queues the wearable sync
  via the circuit-breaker + outbox, and flags missing data with a staleness
  indicator visible to the coach until the provider recovers.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Coaches MUST be able to create and manage athlete profiles with
  personal details, health context, and training goals.
- **FR-002**: The system MUST generate periodized training programs based on
  athlete profile attributes, including phases, progression, and deload periods.
- **FR-003**: Coaches MUST be able to review, modify, approve, or reject
  generated programs before they are visible to athletes.
- **FR-004**: The system MUST track athlete adherence to prescribed programs,
  logging completed, modified, and missed sessions.
- **FR-005**: The system MUST detect when program adjustments are warranted
  (based on performance, adherence, or coach input) and suggest changes.
- **FR-006**: Coaches MUST be able to manage a categorized exercise library and
  define substitution rules based on equipment, injury, or preference.
- **FR-007**: Athletes MUST be able to submit periodic check-ins with
  subjective feedback and self-reported adherence.
- **FR-008**: The system MUST summarize check-ins for coach review, highlighting
  trends, concerns, and actionable items.
- **FR-009**: The system MUST ingest data from wearable device platforms and
  surface relevant physiological metrics.
- **FR-010**: Athlete data MUST be isolated per coach account — no coach can
  access another coach's athlete data.
- **FR-011**: The system MUST maintain a longitudinal history per athlete,
  accessible across program cycles and sessions.
- **FR-012**: Coaches MUST be able to manage their athlete roster and view
  adherence, progress, and check-in summaries at a glance. The roster and
  dashboard surfaces are CQRS read models (`CoachRosterEntry` and
  `AthleteProgress`) that are denormalized from the underlying aggregates
  to meet the SC-004 latency budget.
- **FR-013**: An athlete MUST be uniquely identified by a server-generated
  UUID scoped to the coach's CoachAccount, and the athlete's email MUST be
  unique within that CoachAccount (no cross-tenant uniqueness requirement).
- **FR-014**: A Program MUST progress through a defined lifecycle:
  `Draft → InReview → Approved → Active → Completed → Archived`. Transitions
  are: Draft→InReview (auto, on presentation to coach); InReview→Approved or
  InReview→Draft (coach decision); Approved→Active (auto, on first scheduled
  session); Active→Completed (auto, on final session logged or coach close);
  Completed→Archived (coach action, or auto after 90 days of inactivity).
  Each transition MUST emit a domain event and be recorded in the append-only
  audit log.
- **FR-015**: External integrations (wearable providers, AI inference) MUST
  be fronted by a circuit breaker. When a provider is unhealthy, in-flight
  requests MUST be enqueued via the transactional outbox and replayed on
  recovery, with idempotent consumers and dead-letter handling per
  Constitution Principle III. Affected features (check-in summarization,
  wearable-driven adjustments) MUST surface a staleness indicator to the
  coach while operating on the last-known-good data set.

### Key Entities

- **Athlete**: A person under coaching, with profile, goals, health context,
  and training history. Identified by a UUID generated by the system and
  scoped to a single CoachAccount; email is unique within that CoachAccount.
- **User**: An authenticated identity (coach or athlete) bound to an
  Entra ID OIDC subject claim. The `User` aggregate is distinct from
  the `CoachAccount` (which is the tenant). One coach corresponds to
  one `User` who owns one `CoachAccount`. Athletes likewise correspond
  to one `User` but are not tenant owners; they are scoped to the
  coach's `CoachAccount` for data isolation (FR-010).
- **CoachAccount**: A tenant-bound account representing a coaching practice,
  owning athlete data, programs, and library. One `User` (the coach) owns
  the `CoachAccount`; assistant-coach roles are explicitly out of scope.
- **Program**: A periodized training plan composed of phases, weeks, and
  individual sessions. Lifecycle: `Draft → InReview → Approved → Active →
  Completed → Archived`, with each transition emitting a domain event.
- **Workout**: A single training session within a program, with prescribed and
  logged exercises, sets, and reps.
- **CheckIn**: A periodic submission from an athlete covering adherence,
  subjective feedback, and concerns.
- **Exercise**: A catalogued movement with attributes (category, equipment,
  difficulty) available for inclusion in programs.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Coaches can create a complete athlete profile with goals in under
  3 minutes.
- **SC-002**: Periodized programs are generated and ready for coach review
  within 30 seconds of request.
- **SC-003**: Athlete check-in summaries are available within 30 seconds of
  submission.
- **SC-004**: Coach adherence dashboard reflects real-time data with under
  5-second latency from athlete action.
- **SC-005**: No coach can access data belonging to another coach's athletes,
  verified by automated isolation tests.
- **SC-006**: Athlete training history is retained and accessible across all
  program cycles without data loss.
- **SC-007**: The MVP target scale is up to 1,000 active CoachAccounts with up
  to 50 athletes each (≤ 50,000 athletes total), sustaining the latency
  budgets in SC-002, SC-003, and SC-004 at the 95th percentile.

## Out of Scope (MVP)

- Multi-coach practices and assistant-coach roles (a CoachAccount represents
  exactly one coach; no shared roster or delegated authority in MVP).
- Payments, billing, and subscription management.
- In-app messaging between coach and athlete.
- Native mobile applications (mobile web only for MVP).

## Assumptions

- Coaches have a computer or tablet with a modern web browser and stable
  internet connectivity.
- Athletes access the system through a lightweight client interface
  (mobile-friendly web) to view programs and log data.
- Wearable data integration targets common consumer platforms (Apple
  Health, Garmin, Fitbit) with public APIs.
- Coaches are responsible for final approval of all AI-generated program and
  adjustment recommendations — the system suggests, the coach decides.
- Check-ins occur on a weekly cadence by default, configurable per athlete.
- Exercise substitutions require coach approval before being applied to an
  active program.
- The system is multi-tenant with data isolation; coaches do not share athlete
  data with other coaches.
