-- 0006 — Exercises (T081; spec.md US4 / FR-006)
-- Library. Per-tenant uniqueness on name.

CREATE TABLE IF NOT EXISTS exercises (
    id                  UUID PRIMARY KEY,
    tenant_id           UUID NOT NULL,
    name                TEXT NOT NULL,
    category            TEXT NOT NULL,
    primary_muscles     TEXT[] NOT NULL DEFAULT ARRAY[]::TEXT[],
    equipment_required  TEXT[] NOT NULL DEFAULT ARRAY[]::TEXT[],
    contraindications   TEXT[] NOT NULL DEFAULT ARRAY[]::TEXT[],
    difficulty          SMALLINT NOT NULL CHECK (difficulty BETWEEN 1 AND 5),
    media_url           TEXT NULL,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT uq_exercises_tenant_name UNIQUE (tenant_id, name)
);
