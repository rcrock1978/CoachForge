-- 0002 — Audit Events & Outbox Messages (T024)
-- Creates the append-only audit log and the transactional outbox
-- tables. Includes the `audit_no_update` trigger that rejects any
-- UPDATE or DELETE on audit_events (T024; Principle IV).

CREATE TABLE IF NOT EXISTS audit_events (
    id            BIGSERIAL PRIMARY KEY,
    tenant_id     UUID        NOT NULL,
    actor_user_id UUID        NULL,
    aggregate_type TEXT       NOT NULL,
    aggregate_id  UUID        NOT NULL,
    event_type    TEXT        NOT NULL,
    payload       JSONB       NOT NULL,
    occurred_at   TIMESTAMPTZ NOT NULL
);

CREATE INDEX IF NOT EXISTS ix_audit_events_tenant_aggregate
    ON audit_events (tenant_id, aggregate_type, aggregate_id, occurred_at DESC);

-- T024: reject UPDATE and DELETE on audit_events from the application role.
-- The table is append-only by constitution. Hard-delete during legal-hold
-- erasure is performed by a separate privileged role that bypasses this
-- trigger.
CREATE OR REPLACE FUNCTION audit_no_update() RETURNS trigger AS $$
BEGIN
    RAISE EXCEPTION 'audit_events is append-only (Constitution Principle IV)';
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS audit_no_update_trigger ON audit_events;
CREATE TRIGGER audit_no_update_trigger
    BEFORE UPDATE OR DELETE OR TRUNCATE ON audit_events
    FOR EACH STATEMENT EXECUTE FUNCTION audit_no_update();

-- Outbox (Constitution Principle III; data-model.md outbox_messages).
CREATE TABLE IF NOT EXISTS outbox_messages (
    id               UUID        PRIMARY KEY,
    tenant_id        UUID        NOT NULL,
    aggregate_id     UUID        NOT NULL,
    message_type     TEXT        NOT NULL,
    payload          JSONB       NOT NULL,
    created_at       TIMESTAMPTZ NOT NULL,
    dispatched_at    TIMESTAMPTZ NULL,
    attempt_count    INT         NOT NULL DEFAULT 0,
    dead_lettered_at TIMESTAMPTZ NULL
);

CREATE INDEX IF NOT EXISTS ix_outbox_unpublished
    ON outbox_messages (dispatched_at NULLS FIRST, created_at)
    WHERE dispatched_at IS NULL;
