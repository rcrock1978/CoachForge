---
title: "CoachForge"
subtitle: "AI training-program builder with athlete memory for online coaches"
author: "CoachForge Product Team"
date: "2026-07-02"
theme: "dark"
aspectRatio: "16:9"
---

<!-- Slide 1: Cover -->
# CoachForge

**AI training-program builder with athlete memory for online coaches**

A multi-tenant SaaS for online fitness coaches.

CoachForge Product Team · 2026-07-02

---

<!-- Slide 2: The problem -->
# The problem

**Online coaches run their practice on three disconnected tools.**

- Spreadsheet for athlete profiles
- Standalone program template
- Chat for check-ins
- Separate dashboard for wearable data
- Email for approvals

**The cost:**

- ❌ Coaches lose context — no single record per athlete
- ❌ Programs don't adapt — soreness data sits in chat, never feeds back
- ❌ Linear scaling — every new athlete adds hours of manual work

---

<!-- Slide 3: What coaches do today vs with CoachForge -->
# Before / after

| Today | CoachForge |
|---|---|
| 30 athletes, 30 weekly program decisions | 30 athletes, 5 review sessions |
| Read every check-in, summarize by hand | Read 30-second AI summary |
| Decide progressive overload from memory | System suggests, coach approves |
| Watch wearable provider go down | Staleness indicator, last-known data |
| Lose context when a chat scrolls | Longitudinal record per athlete |

---

<!-- Slide 4: Who it's for -->
# Who it's for

**Primary user: the online coach**

- Independent or small-practice fitness coaches
- Strength, hypertrophy, endurance, generalist
- Managing 5 to 200 athletes remotely
- Looking to scale without linearly scaling hours

**Secondary user: the athlete**

- Mobile-friendly web view
- See current program, log workouts, submit weekly check-ins

**Out of scope (MVP):** assistant coaches, messaging, payments, native apps

---

<!-- Slide 5: The athlete has memory -->
# The athlete has memory

**Every program. Every check-in. Every workout. Every wearable metric.**

All in one record per athlete.

The system uses that history to do four things the coach used to do manually:

```
┌──────────────────────────────────────────────────────────┐
│  Athlete memory:                                            │
│   ├── Programs  (every one, every phase, every deload)     │
│   ├── Check-ins (every week, with AI summaries)            │
│   ├── Workouts  (every set, rep, load actually performed)   │
│   └── Wearable  (HRV, sleep, activity, recovery signals)    │
│                                                            │
│  Drives:                                                    │
│   1. Personalized program generation                         │
│   2. Check-in summarization                                 │
│   3. Adherence-driven adjustment suggestions                │
│   4. Wearable-aware readiness                               │
└──────────────────────────────────────────────────────────┘
```

---

<!-- Slide 6: Six core features -->
# What CoachForge does

**1. Athlete profile & goal intake (P1)** — onboard in under 3 minutes
**2. Periodized program generation (P1)** — AI-built, coach-approved
**3. Progress tracking & auto-adjustment (P2)** — adherence triggers suggestions
**4. Exercise library with substitutions (P2)** — equipment + injury-aware
**5. Check-in summarization (P3)** — coach-ready in 30 seconds
**6. Wearable data ingestion (P3)** — Apple Health, Garmin, Fitbit

All six ship in the MVP.

---

<!-- Slide 7: Program lifecycle -->
# Program lifecycle

```
   Draft  →  InReview  →  Approved  →  Active  →  Completed  →  Archived
                  │
                  └──── (coach rejects with revisions)
```

- **Draft** — created by the AI
- **InReview** — presented to coach for approval
- **Approved** — coach has approved; will activate on first session
- **Active** — athlete is following it
- **Completed** — last session logged
- **Archived** — moved out of active view, retained per policy

Illegal transitions (e.g. archive an active program) return **422** to the API.

---

<!-- Slide 8: Adjustment triggers -->
# Adjustment triggers

The system suggests; the coach decides.

| Condition | Suggestion |
|---|---|
| Adherence > 90% | Progressive overload (load +2.5–5%) |
| Adherence 50–75% | Extend current phase by one week |
| Adherence < 50% | Deload week |
| Athlete exceeds prescribed load | Progression adjustments |
| Missed week | Compensatory adjustments |

Every suggestion is logged in the audit trail. The coach approves or dismisses.

---

<!-- Slide 9: Degradation behavior -->
# Degradation behavior

**The system keeps working when a provider is down.**

```
Normal flow:                  Outage:
                             
Coach ──► API ──► Apple       Coach ──► API ──► Apple ✗
                Health                            │
                │ returns                         │ circuit OPEN
                ▼                                  ▼
Coach sees: live data          Coach sees: staleness indicator
                                        ("last sync 14 min ago")
```

- Outbound calls go through Polly circuit breaker
- Failed requests enqueued in transactional outbox
- Replayed automatically on half-open probe success
- Coach sees staleness, not an error page

---

<!-- Slide 10: Coach's day -->
# A coach's day

```
Morning (5 min):  Read 4 AI check-in summaries
                  ↓
Morning (10 min): Review 1 athlete with 50% adherence
                  Approve the system's deload-week suggestion
                  ↓
Lunch (15 min):   Onboard a new athlete
                  Generate 12-week program (AI: 18s)
                  Review, tweak, approve
                  ↓
Afternoon:       Wearable sync goes down for 20 min
                  System shows staleness, keeps last-known data
                  Connection recovers
                  Outbox replays 4 missed syncs
                  Coach does nothing.
```

---

<!-- Slide 11: Architecture -->
# Architecture

```
┌──────────────┐    ┌──────────────────┐    ┌──────────────┐
│  Blazor WASM │    │  ASP.NET Core API │    │  Python AI    │
│  (PWA)       │◄──►│  (.NET 10)        │◄──►│  (LangChain,  │
└──────────────┘    │  - MediatR CQRS    │    │   LlamaIndex) │
                    │  - FluentValidation│    └──────────────┘
                    │  - OpenTelemetry   │             │
                    │  - Serilog          │             │
                    └─────────┬──────────┘             │
                              │                        │
                    ┌─────────▼──────────┐             │
                    │  PostgreSQL +      │             │
                    │  pgvector          │             │
                    │  - RLS isolation   │             │
                    │  - Append-only     │             │
                    │    audit log       │             │
                    │  - Outbox table    │             │
                    └─────────┬──────────┘             │
                              │                        │
                    ┌─────────▼──────────┐             │
                    │  Redis             │             │
                    │  (idempotency,     │             │
                    │   session cache)   │             │
                    └────────────────────┘             │
                                                       │
                    ┌─────────────────────────────────┘
                    │   Azure Service Bus
                    │   (MassTransit outbox publisher)
                    └──────────────────────────────────
```

---

<!-- Slide 12: Tenant isolation -->
# Tenant isolation — by construction

**PostgreSQL row-level security (RLS) at the database, not just the application.**

```
   Application layer         Database layer
   ────────────────          ────────────────
   Coach A: query athletes   Policy:
                             WHERE tenant_id =
                                   current_setting(
                                     'app.tenant_id', true)
                             (set by middleware per request)

   ↳ Even a buggy WHERE clause
     can't leak data
```

- One `tenant_id` column on every business table
- Middleware sets `app.tenant_id` per request
- RLS policy is `FORCE`d on every table

**No code path can read across coaches.** Automated isolation tests verify this in CI.

---

<!-- Slide 13: Audit & outbox -->
# Audit + outbox

**Every state transition is recorded. Every event is delivered.**

```
   ┌─────────────────┐
   │ Aggregate root  │
   │   mutates       │
   └────────┬────────┘
            │  same DB transaction
            ▼
   ┌─────────────────────────────────────────────┐
   │  audit_events  (append-only)  ←── policy rejects UPDATE/DELETE
   │  outbox_messages               ←── enqueues event
   └────────────────┬────────────────────────────┘
                    │
                    ▼
            outbox relay (background)
                    │
                    ▼
            Azure Service Bus
                    │
                    ▼
            MassTransit consumer
            (idempotent, DLQ on failure)
```

**Guarantee:** an event is never published without the underlying state change committing first.

---

<!-- Slide 14: Tech stack -->
# Tech stack

| Layer | Technology | Why |
|---|---|---|
| Backend | .NET 10, C# 14 | Long-term support, strong typing, mature domain modeling |
| Frontend | Blazor WASM (PWA) | Single language with backend, installable on iOS/Android |
| AI services | Python 3.12 (LangChain, LlamaIndex, Semantic Kernel) | Best-in-class retrieval over athlete history |
| Database | PostgreSQL 16 + pgvector | RLS, vector search in the same engine |
| Cache | Redis | Idempotency keys, session cache |
| Messaging | Azure Service Bus (MassTransit) | Managed topics, dead-letter handling, exactly-once |
| Observability | OpenTelemetry → Azure Monitor | Distributed tracing, metrics, logs |
| Resilience | Polly v8 | Per-provider circuit breaker, retry with backoff |
| Container orchestration | Azure Kubernetes Service | Horizontal scaling, regional failover |
| CI/CD | GitHub Actions | Native to the codebase, OIDC for cloud deploys |

---

<!-- Slide 15: Performance & scale -->
# Performance & scale

MVP target: **1,000 coaches × 50 athletes = 50,000 athletes**

| Metric | Target |
|---|---|
| API read latency (p95) | < 200ms |
| API write latency (p95) | < 400ms |
| Program generation (p95) | < 30s |
| Check-in summary (p95) | < 30s |
| Adherence dashboard (p95) | < 5s |
| Cross-tenant access | 0 (verified by automated tests) |
| Athlete history retention | 7 years |

Stateless services + Kubernetes HPA. Growth past MVP scale needs no replatforming.

---

<!-- Slide 16: Security & privacy -->
# Security & privacy

- **Authentication**: Microsoft Entra ID (OIDC/OAuth2)
- **Tenant isolation**: PostgreSQL RLS, not just application
- **Encryption in transit**: TLS 1.3
- **Encryption at rest**: PII columns encrypted with AES-GCM, key in Azure Key Vault
- **Audit trail**: append-only, database-rejected UPDATE/DELETE
- **GDPR / CCPA**: per-tenant export and deletion
- **Secrets**: all in Azure Key Vault, never in code or images
- **OWASP Top 10**: input validation, output encoding, rate limiting, WAF
- **AI evaluation gating**: every prompt change passes a regression test

---

<!-- Slide 17: Why CoachForge is different -->
# Why CoachForge is different

| | CoachForge | All-in-one coaching platform | Spreadsheet + chat |
|---|---|---|---|
| AI program generation, per-athlete | ✅ | ⚠️ Generic | ❌ |
| Athlete memory across cycles | ✅ | ⚠️ | ❌ |
| Adherence-driven auto-adjustment | ✅ | ❌ | ❌ |
| Wearable integration with degradation | ✅ | ⚠️ | ❌ |
| AI evaluation-gated prompts | ✅ | ❌ | ❌ |
| Strict per-tenant data isolation | ✅ | ⚠️ | ✅ |
| Coach approves, AI suggests | ✅ | ⚠️ | n/a |

**Three structural differences:**

1. The athlete has memory.
2. The coach is the gatekeeper — AI suggests, the coach decides.
3. The system degrades gracefully — never blocks on a third party.

---

<!-- Slide 18: Roadmap -->
# Roadmap

**In MVP (this release):**

- ✅ Six core features (athlete profile, program, progress, library, check-in, wearable)
- ✅ Multi-tenant isolation
- ✅ Audit trail
- ✅ AI evaluation gating
- ✅ Graceful degradation

**Post-MVP (next 6–12 months):**

- Assistant-coach roles (shared rosters)
- In-app messaging
- Payments & subscriptions (Stripe)
- Native mobile apps (iOS, Android — built on the PWA)
- White-label for gym chains
- Video form analysis
- Nutrition tracker integrations

---

<!-- Slide 19: Pricing & packaging -->
# Pricing & packaging

**Three tiers planned for general availability:**

| Tier | Coaches | Athletes | Monthly | Notes |
|---|---|---|---|---|
| Solo | 1 | ≤ 50 | $39 | Full feature set |
| Practice | 1 | ≤ 200 | $89 | Priority support, advanced analytics |
| Studio | 1–5 | ≤ 1,000 | $249 | Multi-coach practices (post-MVP), SSO |

*Beta pricing — final GA pricing set after pilot.*

Beta program opens Q4 2026.

---

<!-- Slide 20: Next steps -->
# Next steps

**This quarter**

1. **Pilot program** — 10 coaches, 30 days, weekly feedback
2. **Closed beta** — 50 coaches, 60 days, paid beta tier
3. **GA** — Q1 2027

**How to get involved**

- 🧪 **Pilot cohort** — apply at coachforge.example/pilot
- 💬 **Office hours** — every Friday 12:00 PT
- 📧 **Email** — hello@coachforge.example
- 🐦 **Follow** — @CoachForgeApp

**Thank you. Questions?**

---

<!-- Appendix: Glossary -->
# Glossary

| Term | Meaning |
|---|---|
| **Athlete** | A person under coaching. Has a profile, programs, check-ins, and (optionally) wearable data. |
| **Coach** | The primary user. Owns a CoachAccount (tenant). |
| **CoachAccount** | The tenant boundary. One coach per CoachAccount in the MVP. |
| **Program** | A periodized training plan. Lifecycle: Draft → InReview → Approved → Active → Completed → Archived. |
| **Workout** | A single training session within a program. |
| **Check-in** | A periodic submission from the athlete. |
| **Adherence** | Percentage of prescribed sessions completed. |
| **Outbox** | Database table holding domain events to be published. |
| **RLS** | Row-level security (PostgreSQL). |
| **Circuit breaker** | Pattern that stops calls to a failing dependency, then probes it. |
| **Staleness indicator** | UI signal that data is from a successful sync N minutes ago. |
