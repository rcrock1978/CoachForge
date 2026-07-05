<!-- Sync Impact Report: v0.0.0 → v1.0.0
- Version change: 0.0.0 (empty template) → 1.0.0 (initial adoption)
- All sections: newly populated from PRD MSP-17 (CoachForge)
- Modified principles: N/A (all new)
- Added sections: Core Principles (5 principles), Technical Constraints,
  Development Workflow, Governance
- Removed sections: N/A
- Templates requiring updates: plan-template.md ✅ (Constitution Check gate
  now has content to reference), spec-template.md ✅ (no changes needed),
  tasks-template.md ✅ (no changes needed)
- Follow-up TODOs: none
-->

# CoachForge Constitution

## Core Principles

### I. Spec-Driven Development (NON-NEGOTIABLE)

All code MUST be generated from and validated against an executable
specification (spec.md). The spec is the source of truth — tests, code,
and documentation are derived from it. No ad-hoc prompting or implementation
without a written, approved spec. Every feature lives in `specs/NNN-name/`
with spec.md, plan.md, and tasks.md. Changes to spec MUST propagate to all
derived artifacts before considered complete.

### II. Clean Architecture & Domain-Driven Design

Dependency rules are strict and inward-pointing: Domain → Application →
Infrastructure → Presentation. The Domain layer MUST have zero framework
dependencies. Bounded contexts define service and module boundaries.
Ubiquitous language from the spec MUST be used consistently across code,
docs, and communication. Anti-Corruption Layers MUST protect the domain
from external models.

### III. CQRS + Event-Driven Design

Commands MUST mutate state and emit domain events. Queries MUST read from
optimized read models and MUST NOT have side effects. MediatR mediates all
application requests; cross-cutting concerns (validation, logging,
performance, caching, AI guardrails) MUST be pipeline behaviors. Integration
events MUST use the transactional outbox pattern for reliable exactly-once
delivery. Idempotent consumers and dead-letter queues are REQUIRED.

### IV. Security & Multi-Tenancy by Design (NON-NEGOTIABLE)

Row-level security with a tenant key on every table is REQUIRED. No
cross-tenant data access by construction — automated isolation tests MUST
validate this in CI. OWASP API Top 10 controls MUST be applied (input
validation, output encoding, rate limiting, WAF). Auth uses OIDC/OAuth2 with
RBAC/ABAC. All secrets MUST be in a managed vault — never in code or images.

### V. AI Quality & Observability

Every AI output MUST be grounded with citations and MUST pass evaluation
thresholds (relevance, faithfulness, task success) before surfacing to users.
All LLM/agent/tool calls MUST be traced with token count, cost, latency, and
outcome. Structured logging via OpenTelemetry is REQUIRED; day-rotated JSON
logs MUST be written to `logs/{service}/{yyyy-MM-dd}.json` as a durable
archive independent of the observability backend. An evaluation harness MUST
gate every AI-related change in CI.

## Technical Constraints

**Runtime**: .NET 10 (C# 14) for backend services. Python 3.12 for AI
inference. Blazor WebAssembly (PWA-ready) for the front-end.

**Data**: PostgreSQL + pgvector as primary operational store. Redis for
caching. Azure Service Bus or RabbitMQ for async messaging.

**Infrastructure**: Docker containerization, Kubernetes (AKS) orchestration.
Infrastructure as Code via Terraform or Bicep. CI/CD via GitHub Actions with
SBOM, signing, and progressive delivery.

**Performance budgets**: API reads p95 < 200ms, writes p95 < 400ms. AI
responses streamed with first-token < 1.5s and grounded answer < 6s.

**Compliance**: GDPR/CCPA readiness. PII tagging, field-level encryption,
append-only audit logs, per-tenant data export/delete capabilities.

## Development Workflow

SDD lifecycle order MUST be followed: specify → clarify → plan → tasks →
checklist → implement → converge → analyze. Gates after specify and plan
require human approval before proceeding.

Task format: `- [ ] T001 [P] [US1] Description with file path`. Phase order:
Setup → Foundational → User Stories (by priority P1→P3) → Polish. Tests MUST
be written first and MUST fail before implementation.

CI/CD pipeline order: restore → build → unit/integration tests → AI evals →
SAST/SCA/secret-scan → container build + sign → deploy to staging → smoke
tests → progressive prod rollout.

## Governance

This constitution is the supreme governing document for CoachForge
development. All practices, workflows, and templates MUST comply.

**Amendments**: A pull request proposing changes MUST document the rationale,
list affected sections, and include a migration plan for in-flight features.
Approval requires majority consent from active contributors.

**Versioning**: MAJOR for backward-incompatible principle removals or
redefinitions. MINOR for new principles or materially expanded guidance.
PATCH for clarifications, wording, and typo fixes.

**Compliance review**: Every `/speckit.plan` execution MUST pass the
Constitution Check gate. Violations MUST be documented in the Complexity
Tracking section of plan.md with justification.

**Version**: 1.0.0 | **Ratified**: 2026-07-01 | **Last Amended**: 2026-07-01
