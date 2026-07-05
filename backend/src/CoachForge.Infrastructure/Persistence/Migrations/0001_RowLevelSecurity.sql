-- 0001 — Row-Level Security (T011; research R-1)
-- Applies to every business table in the public schema. The session
-- variable `app.tenant_id` is set by the ASP.NET Core middleware (T013)
-- on every open Npgsql connection. Application role must NOT be a
-- superuser; otherwise RLS BYPASSRLS would defeat isolation.

CREATE EXTENSION IF NOT EXISTS pgcrypto;
CREATE EXTENSION IF NOT EXISTS vector;

DO $$
DECLARE
    t text;
BEGIN
    FOR t IN
        SELECT c.relname
        FROM pg_class c
        JOIN pg_namespace n ON n.oid = c.relnamespace
        WHERE n.nspname = 'public'
          AND c.relkind = 'r'
          AND c.relname IN (
              'users', 'coach_accounts', 'athletes', 'programs',
              'program_phases', 'program_weeks', 'program_sessions',
              'program_session_exercises', 'workouts', 'check_ins',
              'exercises', 'wearable_connections', 'wearable_metrics',
              'audit_events', 'outbox_messages'
          )
    LOOP
        EXECUTE format('ALTER TABLE public.%I ENABLE ROW LEVEL SECURITY;', t);
        EXECUTE format('ALTER TABLE public.%I FORCE ROW LEVEL SECURITY;', t);
        EXECUTE format(
            'DROP POLICY IF EXISTS tenant_isolation ON public.%I;', t);
        EXECUTE format(
            'CREATE POLICY tenant_isolation ON public.%I
                USING (tenant_id = current_setting(''app.tenant_id'', true)::uuid)
                WITH CHECK (tenant_id = current_setting(''app.tenant_id'', true)::uuid);',
            t);
    END LOOP;
END
$$;
