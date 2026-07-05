-- 0004 — Programs (T053; spec.md US2)
-- Server-generated UUIDv7 `id`; the ProgramState enum is stored as text
-- (data-model.md allows evolution without migrations).

CREATE TABLE IF NOT EXISTS programs (
    id                   UUID PRIMARY KEY,
    tenant_id            UUID NOT NULL,
    athlete_id           UUID NOT NULL,
    state                TEXT NOT NULL CHECK (state IN ('Draft','InReview','Approved','Active','Completed','Archived')),
    title                TEXT NOT NULL,
    goal_type            TEXT NOT NULL,
    duration_weeks       INT NOT NULL,
    start_date           DATE NOT NULL,
    end_date             DATE NOT NULL,
    approved_at          TIMESTAMPTZ NULL,
    approved_by_user_id  UUID NULL,
    completed_at         TIMESTAMPTZ NULL,
    archived_at          TIMESTAMPTZ NULL,
    created_at           TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at           TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_programs_tenant_athlete_state
    ON programs (tenant_id, athlete_id, state);

CREATE INDEX IF NOT EXISTS ix_programs_tenant_state_updated
    ON programs (tenant_id, state, updated_at DESC);
