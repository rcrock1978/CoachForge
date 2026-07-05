# CoachForge

**AI training-program builder with athlete memory for online coaches.**

CoachForge is a multi-tenant SaaS platform that helps online fitness
coaches design periodized training programs, track every athlete's
adherence, generate AI-powered check-in summaries, and pull in
wearable data — all in one place, all per-coach private.

---

## What problem does CoachForge solve?

Online fitness coaches today juggle four or five disconnected tools to
run their practice:

- A spreadsheet or notebook for athlete profiles
- A standalone program-template builder
- A messaging app for check-ins
- A separate dashboard for wearable data
- Email or chat for approvals

That fragmentation hurts in three ways:

1. **Coaches lose context.** The program an athlete is running, the
   last check-in, and the most recent wearable data live in three
   different places. Adjustments are made on incomplete information.
2. **Athletes churn.** When a program doesn't adapt — when soreness
   data, missed sessions, or recovery signals aren't folded back in —
   athletes feel unheard and leave.
3. **Coaches can't scale.** Every new athlete adds linear work: new
   template, new check-in cadence, new spreadsheet. There is no
   compounding leverage.

CoachForge is the **single source of truth** for an online coaching
practice. Profile, program, check-in, wearable, and adjustment live
in the same record per athlete — and AI does the heavy lifting in
between.

---

## Who is it for?

**Primary user:** independent or small-practice online fitness
coaches. Strength coaches, hypertrophy coaches, endurance coaches,
generalist "online PT" coaches. Any coach managing 5 to 200 athletes
remotely.

**Secondary user:** the athletes themselves, via a lightweight
mobile-friendly web view that lets them see their current program,
log workouts, and submit weekly check-ins.

**Out of scope (MVP):** assistant-coach roles, in-app messaging,
payments, native mobile apps.

---

## What does CoachForge actually do?

### 1. Athlete Profile & Goal Intake (P1)

A coach can onboard a new athlete in under three minutes. The
profile captures:

- Personal details and contact info (PII, encrypted at rest)
- Training experience (beginner, intermediate, advanced)
- Available equipment
- Goals (with type, target, and priority)
- Health context (injuries, conditions, notes — encrypted)
- Time zone and check-in cadence

Each athlete gets a server-generated UUID, and email is unique
within the coach's account.

### 2. Periodized Program Generation (P1)

Hit "Generate Program" and the AI builds a multi-phase plan — for
example, a 12-week hypertrophy block with a deload week in the
middle — tailored to the athlete's goals, experience, and equipment.

The coach reviews the plan in our review screen and either approves,
rejects (returns to draft), or asks the AI for an adjustment. The
program only becomes visible to the athlete after the coach
approves it.

Every program moves through this lifecycle:

```
Draft  →  InReview  →  Approved  →  Active  →  Completed  →  Archived
```

Illegal transitions (e.g. trying to archive an active program) are
rejected by the server with a 422 response.

### 3. Progress Tracking & Auto-Adjustment (P2)

Athletes log their workouts through a mobile-friendly form. CoachForge
records the actual sets, reps, and loads performed and computes an
adherence rate — for example, "this athlete completed 18 of 20
scheduled sessions in the last 30 days, a 90% adherence rate."

When adherence or performance crosses thresholds, the system
suggests adjustments:

- **Adherence above 90%** → suggest progressive overload (increase
  load 2.5–5%)
- **Adherence 50–75%** → suggest extending the current phase by one
  week
- **Adherence below 50%** → suggest a deload week

The coach sees these suggestions on the dashboard and decides
whether to apply them.

### 4. Exercise Library & Substitutions (P2)

Every coach has their own exercise library, organized by category
(squat, hinge, push, pull, carry, core, conditioning) and tagged with
equipment, primary muscles, difficulty, and contraindications.

When generating or adjusting a program, the system can suggest
substitutions that respect an athlete's equipment availability or
injury restrictions. Substitutions are **suggestions only** — the
coach always decides.

### 5. Check-In Summarization (P3)

Athletes submit a weekly check-in: how they're feeling, any soreness,
self-reported adherence, and free-text feedback. The AI summarizes
each check-in within 30 seconds, highlighting:

- Trends across the last several weeks (mood, soreness, energy)
- Concerns the coach should know about
- Actionable items

If the athlete submits twice in the same period, the most recent
submission replaces the prior one — no duplicate check-ins.

### 6. Wearable Data Ingestion (P3)

Athletes can connect Apple Health, Garmin, or Fitbit. CoachForge
ingests the relevant metrics — heart rate variability, resting
heart rate, sleep minutes, activity calories, steps — and surfaces
them on the athlete's profile.

If the wearable provider is unreachable, the system **continues to
function** on last-known data and shows a staleness indicator
("Apple Health hasn't synced in 14 minutes; we're showing the most
recent successful sync"). When the provider recovers, the system
replays queued requests in the background.

---

## Why is CoachForge different from "another fitness app"?

| | CoachForge | Spreadsheet + Chat | All-in-one coaching platform |
|---|---|---|---|
| AI program generation | ✅ Per-athlete personalization | ❌ Templates only | ⚠️ Generic |
| Athlete memory across cycles | ✅ | ❌ | ⚠️ Partial |
| Adherence-driven adjustments | ✅ Auto-suggested | ❌ Manual | ⚠️ Manual |
| Wearable integration | ✅ Apple, Garmin, Fitbit | ❌ | ⚠️ Limited |
| Check-in summarization | ✅ Within 30s | ❌ Coach reads everything | ⚠️ Per-coach |
| Coach-private data | ✅ Strict per-tenant isolation | ✅ | ⚠️ Varies |
| Evaluation-gated AI | ✅ Every change passes automated tests | ❌ | ❌ |
| Offline-aware | ✅ Mobile PWA | ❌ | ⚠️ |

Three things are structurally different about CoachForge:

1. **The athlete has memory.** Every program, every check-in, every
   workout, every wearable metric is queryable as a single
   longitudinal history. Coaches don't have to reconstruct context
   from a chat scroll.
2. **The coach is the gatekeeper.** AI suggests; the coach
   decides. Program approval, exercise substitution, adjustment
   application — all require the coach's explicit action. The
   system never silently changes an athlete's program.
3. **The system degrades gracefully.** When a wearable provider or
   AI service is down, the system keeps working on last-known data
   with a visible staleness indicator. When the dependency recovers,
   the system replays queued work in the background — no manual
   reconciliation.

---

## High-level architecture

```
┌─────────────────┐    ┌──────────────────────┐    ┌─────────────────┐
│  Blazor WASM    │    │   ASP.NET Core API   │    │  Python AI      │
│  (coach +       │◄──►│   (.NET 10)          │◄──►│  (program       │
│   athlete web)  │    │                      │    │   generation,   │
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

**Tenant isolation**: every business table carries a `tenant_id`
column. PostgreSQL row-level security (RLS) ensures that a coach can
only ever see their own athletes — at the database level, not just
the application level. There is no code path that can leak data
across coaches.

**Audit trail**: every state transition (a program moving from
Approved to Active, a check-in being submitted, an athlete being
archived) is recorded in an append-only `audit_events` table. The
database has a trigger that rejects any UPDATE or DELETE on
`audit_events`. The audit log is the system of record.

**Outbox**: domain events are written to an `outbox_messages` table
in the same database transaction as the aggregate mutation. A
background relay reads the outbox and publishes to Azure Service Bus.
This guarantees that an event is never published without the
underlying state change committing first.

**Circuit breaker**: outbound calls to wearable providers and to
the AI service go through Polly pipelines. If a provider starts
failing, the circuit opens, requests are enqueued in the outbox,
and the half-open probe runs every 15 seconds. The coach sees a
staleness indicator in the UI; the system continues to work on
last-known data.

**Evaluation harness**: every change to an AI prompt runs through
a pytest-based evaluation harness that scores the prompt against a
golden-answer set. A regression blocks the merge. This is how we
keep AI quality stable as the prompts evolve.

---

## End-to-end workflow

Here's a typical day for a coach using CoachForge.

```
Morning (5 minutes):
┌──────────────────────────────────────────────────────────────────┐
│  1. Open dashboard.                                               │
│  2. See 4 athletes with new check-ins overnight.                  │
│  3. Read 4 AI-generated summaries (each < 30s after submission).  │
│  4. Note 1 athlete with a 50% adherence drop and elevated         │
│     soreness.                                                     │
└──────────────────────────────────────────────────────────────────┘
                              │
                              ▼
Morning (10 minutes):
┌──────────────────────────────────────────────────────────────────┐
│  5. Open that athlete's profile.                                  │
│  6. System suggests a deload week (adherence < 50% trigger).      │
│  7. Coach reviews and approves.                                   │
│  8. Program moves Approved → Active for the deload phase.         │
│  9. Athlete gets the new program in their view.                   │
│ 10. Audit log records every transition with timestamp + actor.    │
└──────────────────────────────────────────────────────────────────┘
                              │
                              ▼
Lunch (15 minutes):
┌──────────────────────────────────────────────────────────────────┐
│ 11. Onboard a new athlete: profile + goals + equipment.           │
│ 12. Generate a 12-week program (AI returns in 18s).                │
│ 13. Review the program; tweak the third phase; approve.            │
│ 14. Program is now visible to the athlete.                         │
└──────────────────────────────────────────────────────────────────┘
                              │
                              ▼
Afternoon (passive):
┌──────────────────────────────────────────────────────────────────┐
│ 15. Wearable syncs run in the background.                         │
│ 16. Apple Health connection went down for 20 min — system         │
│     showed staleness to the coach, kept last-known data visible.  │
│ 17. Connection recovered — outbox replayed 4 missed syncs.        │
│ 18. Coach didn't have to do anything.                              │
└──────────────────────────────────────────────────────────────────┘
```

The coach's role is review and approval. The system handles the
plumbing.

---

## Coach's day-to-day actions

| Action | Frequency | Where |
|---|---|---|
| Review check-in summaries | Daily | Dashboard |
| Approve / reject / adjust a program | 1–3× per week | Program review page |
| Add a new exercise to the library | As needed | Exercise library |
| Onboard a new athlete | As needed | Athlete form |
| Review adherence and adjustment suggestions | Daily | Dashboard |
| Connect / disconnect a wearable | As needed | Athlete profile |

The coach never has to:

- Read a raw check-in and summarize it manually
- Calculate adherence by hand
- Decide unilaterally whether an athlete is ready for a heavier
  load — the system suggests, the coach approves
- Worry about the wearable provider being down — the system
  handles it

---

## Athlete's day-to-day experience

| Action | Frequency | Where |
|---|---|---|
| See current program | Whenever | Mobile web |
| Log a workout | Each session | Mobile web form |
| Submit weekly check-in | Weekly | Mobile web form |
| Connect a wearable | Once | Mobile web settings |

Athletes never see a confusing "the system is updating" state.
Either the program is current, or it's current-as-of-X-minutes-ago
with a clear staleness indicator.

---

## Tech stack

| Layer | Technology | Why |
|---|---|---|
| Backend services | .NET 10, C# 14 | Long-term support, strong typing, mature ecosystem for domain modeling |
| Web frontend | Blazor WebAssembly (PWA) | Single-language stack with the backend; installable on iOS/Android without an app store |
| AI services | Python 3.12 (LangChain, LlamaIndex, Semantic Kernel) | Best-in-class retrieval over the athlete's longitudinal history |
| Database | PostgreSQL 16 + pgvector | Open-source, RLS, vector search in the same engine |
| Caching | Redis | Idempotency keys, session cache |
| Messaging | Azure Service Bus (MassTransit) | Managed topics, dead-letter handling, exactly-once delivery |
| Observability | OpenTelemetry → Azure Monitor | Distributed tracing, metrics, logs |
| Structured logging | Serilog + python-json-logger | Day-rotated JSON archive independent of the observability backend |
| Resilience | Polly v8 | Per-provider circuit breaker, retry with backoff |
| IaC | Terraform + Bicep | Multi-cloud compatible |
| Container orchestration | Azure Kubernetes Service (AKS) | Horizontal scaling, regional failover |
| CI/CD | GitHub Actions | Native to the codebase, OIDC for cloud deploys |

---

## How to use CoachForge (coach onboarding)

**Step 1: Sign up.** Visit the signup page and authenticate with
Microsoft Entra ID. Your CoachAccount is created automatically.

**Step 2: Onboard your first athlete.** Click "New athlete" and
fill in:
- Email and name
- Training experience (beginner, intermediate, advanced)
- Available equipment
- Goals (you can add several)
- Health context (injuries, conditions, notes)

**Step 3: Generate a program.** Click "Generate Program" for the
athlete. The AI builds a multi-phase plan in 10–30 seconds. Review
it, tweak as needed, and approve.

**Step 4: Share with the athlete.** Send the athlete the program
URL. They can view it on any device.

**Step 5: Set up weekly check-ins.** The system invites the athlete
to submit a check-in at the cadence you configure (default: weekly).
Each check-in is summarized for you within 30 seconds.

**Step 6: Connect a wearable (optional).** The athlete can connect
Apple Health, Garmin, or Fitbit from their settings page.

**Step 7: Review and adjust.** As check-ins and workouts come in,
the dashboard surfaces adherence trends and adjustment
suggestions. You approve the ones that make sense.

---

## How to use CoachForge (athlete onboarding)

**Step 1: Receive an invite.** Your coach will send you a link to
your athlete portal.

**Step 2: Set your preferences.** Confirm your time zone and check-in
cadence.

**Step 3: View your program.** Your current program is shown on the
home page. Each session shows the prescribed exercises with sets,
reps, and loads.

**Step 4: Log your workouts.** After each session, open the workout
form and log what you actually did. If you forgot a session, mark
it as missed — your coach sees this and may adjust your program.

**Step 5: Submit weekly check-ins.** A short form: how are you
feeling, any soreness, energy level, and any free-text feedback.
Takes 60 seconds. Your coach sees an AI-generated summary.

**Step 6: Connect a wearable (optional).** From settings, link
Apple Health, Garmin, or Fitbit. CoachForge will read your heart
rate variability, sleep, and activity to help your coach tune your
program.

---

## Security and privacy

- **Authentication**: Microsoft Entra ID (OIDC/OAuth2). The coach's
  organization manages user lifecycle.
- **Tenant isolation**: row-level security at the PostgreSQL level.
  No application code can read across tenants.
- **Encryption in transit**: TLS 1.3 for all client and service
  communication.
- **Encryption at rest**: PII columns (email, date of birth,
  health notes) are encrypted with AES-GCM using a key stored in
  Azure Key Vault. The database itself uses Azure's transparent
  data encryption.
- **Audit trail**: every state transition is recorded. Audit rows
  are append-only — the database rejects UPDATE and DELETE.
- **GDPR / CCPA**: per-tenant data export and deletion are
  supported. Athletes can request a full export of their data; the
  coach can request deletion of the entire tenant's data.
- **Secrets**: all credentials (database, AI provider keys,
  wearable OAuth secrets) live in Azure Key Vault. Nothing in code
  or images.
- **OWASP Top 10**: input validation at the API edge, output
  encoding, rate limiting, WAF in front of the API.

---

## Performance and scale

For the MVP target (1,000 active coaches, 50 athletes per coach,
50,000 athletes total):

| Metric | Target | Where enforced |
|---|---|---|
| API read latency (p95) | < 200ms | Constitution Technical Constraints |
| API write latency (p95) | < 400ms | Constitution Technical Constraints |
| Program generation (p95) | < 30s | SC-002 |
| Check-in summary (p95) | < 30s | SC-003 |
| Adherence dashboard (p95) | < 5s | SC-004 |
| No cross-tenant access | 100% | SC-005 (automated tests) |
| Athlete history retention | 7 years | Constitution §Compliance |
| Concurrent coaches | 1,000 | SC-007 |
| Concurrent athletes | 50,000 | SC-007 |

The architecture is stateless and horizontally scalable: any
service can run in 2 to 200 pods behind a load balancer, and the
database scales by adding read replicas as the coach count grows.

---

## Roadmap (post-MVP)

These features are explicitly **out of scope** for the MVP but on
the roadmap:

- **Assistant coach roles** — share a roster with a colleague
- **In-app messaging** — replace the email/chat workaround
- **Payments & subscriptions** — Stripe integration for athlete
  billing
- **Native mobile apps** — iOS and Android, built on the same PWA
  foundation
- **White-label for gyms** — multi-coach organizations
- **Video analysis** — exercise form feedback from uploaded video
- **Integration with nutrition trackers** — paired with training load

---

## Support and contact

- **Documentation**: [docs/architecture.md](architecture.md)
- **Operations runbook**: [docs/operations/runbook.md](operations/runbook.md)
- **Status page**: status.coachforge.example
- **Support email**: support@coachforge.example
- **Sales**: sales@coachforge.example

---

## Glossary

| Term | Meaning |
|---|---|
| **Athlete** | A person under coaching. Has a profile, programs, check-ins, and (optionally) wearable data. |
| **Coach** | The primary user. Owns a CoachAccount (tenant). Manages athletes, programs, and the exercise library. |
| **CoachAccount** | The tenant boundary. One coach per CoachAccount in the MVP. |
| **Program** | A periodized training plan. Lifecycle: Draft → InReview → Approved → Active → Completed → Archived. |
| **Workout** | A single training session within a program. The athlete logs the actual sets, reps, and loads performed. |
| **Check-in** | A periodic submission from the athlete covering how they're feeling, soreness, and subjective feedback. |
| **Adherence** | The percentage of prescribed sessions the athlete actually completed. |
| **Outbox** | A database table that holds domain events to be published to the message bus. Guarantees the event is published only after the underlying state change commits. |
| **RLS** | Row-level security. PostgreSQL feature that filters rows based on a session variable, providing defense-in-depth tenant isolation. |
| **Circuit breaker** | A pattern that stops sending requests to a failing dependency for a while, then probes it before resuming. |
| **Staleness indicator** | A UI signal that the data being shown is from a successful sync N minutes ago, and the upstream is currently unhealthy. |

---

*Last updated: 2026-07-02. This document is the canonical user-facing
description of CoachForge. For technical architecture, see
[docs/architecture.md](architecture.md). For the specification,
see [specs/001-coachforge-core/spec.md](../specs/001-coachforge-core/spec.md).*
