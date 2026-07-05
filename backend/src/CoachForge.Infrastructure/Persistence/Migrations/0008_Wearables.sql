-- 0008 — Wearables (T105; spec.md US6 / FR-009)
-- Anti-corruption layer translates provider payloads (T106).
-- Cold-tier handoff is implemented by T112a WearableRetentionService.

CREATE TABLE IF NOT EXISTS wearable_connections (
    id                UUID PRIMARY KEY,
    tenant_id         UUID NOT NULL,
    athlete_id        UUID NOT NULL,
    provider          TEXT NOT NULL,
    external_user_id  TEXT NOT NULL,
    status            TEXT NOT NULL CHECK (status IN ('connected','disconnected','error')),
    last_sync_at      TIMESTAMPTZ NULL,
    circuit_state     TEXT NOT NULL CHECK (circuit_state IN ('closed','open','half_open')),
    created_at        TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at        TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT uq_wearable_conn_tenant_athlete_provider UNIQUE (tenant_id, athlete_id, provider)
);

CREATE TABLE IF NOT EXISTS wearable_metrics (
    id            UUID PRIMARY KEY,
    tenant_id     UUID NOT NULL,
    athlete_id    UUID NOT NULL,
    provider      TEXT NOT NULL,
    metric_type   TEXT NOT NULL,
    metric_value  NUMERIC NOT NULL,
    recorded_at   TIMESTAMPTZ NOT NULL,
    ingested_at   TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX IF NOT EXISTS ix_wearable_metrics_tenant_athlete_type_recorded
    ON wearable_metrics (tenant_id, athlete_id, metric_type, recorded_at DESC);
