-- 0007 — Check-Ins (T093; spec.md US5 / FR-007, FR-008)
-- PII (free_text) is column-encrypted via IColumnEncryptor (T028).

CREATE TABLE IF NOT EXISTS check_ins (
    id                      UUID PRIMARY KEY,
    tenant_id               UUID NOT NULL,
    athlete_id              UUID NOT NULL,
    period_start            DATE NOT NULL,
    period_end              DATE NOT NULL,
    mood_score              SMALLINT NULL CHECK (mood_score BETWEEN 1 AND 5),
    soreness_score          SMALLINT NULL CHECK (soreness_score BETWEEN 1 AND 5),
    energy_score            SMALLINT NULL CHECK (energy_score BETWEEN 1 AND 5),
    free_text               TEXT NULL,
    self_reported_adherence NUMERIC(4,3) NOT NULL CHECK (self_reported_adherence BETWEEN 0 AND 1),
    summary                 TEXT NULL,
    summary_generated_at    TIMESTAMPTZ NULL,
    summary_citations       JSONB NULL,
    created_at              TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at              TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT uq_check_ins_tenant_athlete_period UNIQUE (tenant_id, athlete_id, period_start)
);

CREATE INDEX IF NOT EXISTS ix_check_ins_tenant_athlete_period_desc
    ON check_ins (tenant_id, athlete_id, period_start DESC);
