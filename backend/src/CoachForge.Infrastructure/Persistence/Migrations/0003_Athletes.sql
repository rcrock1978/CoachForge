-- 0003 — Athletes (T038; spec.md US1 / FR-001 / FR-013)
-- Server-generated UUIDv7 `id`; unique within (tenant_id, email);
-- PII columns marked for column-level encryption via IColumnEncryptor.

CREATE TABLE IF NOT EXISTS athletes (
    id                  UUID PRIMARY KEY,
    tenant_id           UUID NOT NULL,
    email               CITEXT NOT NULL,
    display_name        TEXT NOT NULL,
    date_of_birth       DATE,
    sex                 TEXT,
    height_cm           NUMERIC(5,2),
    weight_kg           NUMERIC(5,2),
    training_experience TEXT NOT NULL CHECK (training_experience IN ('beginner','intermediate','advanced')),
    available_equipment JSONB NOT NULL DEFAULT '[]'::jsonb,
    goals               JSONB NOT NULL DEFAULT '[]'::jsonb,
    health_context      JSONB NOT NULL DEFAULT '{}'::jsonb,
    timezone            TEXT NOT NULL,
    check_in_cadence    TEXT NOT NULL DEFAULT 'weekly' CHECK (check_in_cadence IN ('weekly','biweekly','monthly')),
    deleted_at          TIMESTAMPTZ NULL,
    created_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at          TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT uq_athletes_tenant_email UNIQUE (tenant_id, email)
);

CREATE INDEX IF NOT EXISTS ix_athletes_tenant_active
    ON athletes (tenant_id, deleted_at)
    WHERE deleted_at IS NULL;

CREATE INDEX IF NOT EXISTS ix_athletes_goals_gin
    ON athletes USING GIN (goals);

CREATE INDEX IF NOT EXISTS ix_athletes_health_gin
    ON athletes USING GIN (health_context);

-- Coach accounts (T019) and Users — created here so the migration
-- order is coherent.
CREATE TABLE IF NOT EXISTS coach_accounts (
    id                UUID PRIMARY KEY,
    tenant_id         UUID NOT NULL, -- mirrors id; tenant is the row itself
    display_name      TEXT NOT NULL,
    owner_user_id     UUID NOT NULL,
    subscription_state TEXT NOT NULL CHECK (subscription_state IN ('trial','active','suspended')),
    created_at        TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at        TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS users (
    id            UUID PRIMARY KEY,
    tenant_id     UUID NOT NULL, -- the CoachAccount owning this user
    entra_oid     TEXT UNIQUE NOT NULL,
    email         CITEXT NOT NULL,
    display_name  TEXT NOT NULL,
    created_at    TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at    TIMESTAMPTZ NOT NULL DEFAULT now(),
    CONSTRAINT uq_users_tenant_email UNIQUE (tenant_id, email)
);
