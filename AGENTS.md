# CoachForge

This project follows **Spec-Driven Development (SDD)** via **Spec Kit (speckit) v0.11.6**. There is no application code yet — only the SDD toolchain.

## SDD lifecycle

Commands use dot notation: `/speckit.specify`, `/speckit.plan`, `/speckit.tasks`, `/speckit.implement`, `/speckit.converge`, `/speckit.analyze`.

Full workflow: `specify → clarify → plan → tasks → checklist → implement → converge → analyze` (gates after specify and plan).

## Layout

| Path | Purpose |
|------|---------|
| `specs/NNN-name/` | Feature dirs (sequential numbering), each contains `spec.md`, `plan.md`, `tasks.md`, `checklists/` |
| `.specify/` | Speckit config, templates, extension registry, workflows |
| `.specify/memory/constitution.md` | Project constitution — read before planning |
| `.opencode/commands/` | Speckit OpenCode command definitions |
| `AGENTS.md` | Has a managed `<!-- SPECKIT START -->
For additional context about technologies to be used, project structure,
shell commands, and other important information, read the current plan
at specs/001-coachforge-core/plan.md
<!-- SPECKIT END -->
` block (auto-updated by agent-context extension) |

## Commands

- `/speckit.constitution` — create/update `.specify/memory/constitution.md`
- `/speckit.specify <description>` — create spec in `specs/NNN-name/spec.md`
- `/speckit.clarify` — ask up to 5 targeted questions about the spec
- `/speckit.plan` — generate `plan.md`, `research.md`, `data-model.md`
- `/speckit.tasks` — break plan into actionable tasks (`tasks.md`)
- `/speckit.checklist` — generate requirement-quality checklists
- `/speckit.implement` — execute tasks.md in phase order
- `/speckit.converge` — append remaining work to tasks.md
- `/speckit.analyze` — read-only consistency check across artifacts

## Conventions

- Feature numbering is **sequential** (`001`, `002`, …)
- Tasks format: `- [ ] T001 [P] [US1] Description with file path`
- Template resolution priority: overrides > presets > extensions > core
- `SPECIFY_INIT_DIR` env var overrides project root (for monorepo support)
- The `.opencode/` directory has its own `package.json`/`node_modules` (for `@opencode-ai/plugin`) — do not touch these
- No package manager, test framework, or lint config exists yet — they will be added per the SDD process

## Agent context note

Do **not** edit between `<!-- SPECKIT START -->` and `<!-- SPECKIT END -->` — that block is managed by the `speckit.agent-context.update` command.

<!-- SPECKIT START -->
Active feature: **001 — CoachForge Core Platform**

Read the plan for current architecture, tech stack, data model, and contracts:
`specs/001-coachforge-core/plan.md`
`specs/001-coachforge-core/research.md`
`specs/001-coachforge-core/data-model.md`
`specs/001-coachforge-core/contracts/api.md`
<!-- SPECKIT END -->
