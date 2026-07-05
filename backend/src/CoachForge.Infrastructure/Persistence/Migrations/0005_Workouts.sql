-- 0005 — Workouts (T069; spec.md US3 / FR-004)
-- Athlete-side log of completed sessions. Time-series index by
-- (tenant_id, athlete_id, performed_at desc) for SC-004 dashboard.

CREATE TABLE IF NOT EXISTS workouts (
    id            UUID PRIMARY KEY,
    tenant_id     UUID NOT NULL,
    athlete_id    UUID NOT NULL,
    program_id    UUID NULL,
    status        TEXT NOT NULL CHECK (status IN ('scheduled','completed','partial','missed')),
    performed_at  TIMESTAMPTZ NULL,
    rpe           NUMERIC(3,1) NULL,
    notes         TEXT NULL,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_workouts_tenant_athlete_performed
    ON workouts (tenant_id, athlete_id, performed_at DESC);
