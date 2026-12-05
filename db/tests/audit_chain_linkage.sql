--------------------------------------------------------------------------------
-- The audit hash chain links no matter which role is appending.
--
-- V0018 made audit.chain_event() SECURITY DEFINER so that the predecessor
-- lookup stops depending on whether the INSERTING role can see the previous
-- row. This asserts the property rather than the mechanism, by building the
-- exact trap the migration exists to remove:
--
--   a role that holds GRANT SELECT but is covered by no permissive SELECT
--   policy. Its reads return ZERO ROWS rather than an error — which is why the
--   old trigger wrote prev_hash = NULL and the row claimed to begin the chain.
--
-- Before V0018 the first assertion below fails. After it, it passes, and the
-- second assertion proves the premise was real: the writer genuinely cannot see
-- the row it just linked to.
--
-- Run: psql -U postgres -d mautodesk -v ON_ERROR_STOP=1 -f audit_chain_linkage.sql
--
-- NOTE: audit.event is append-only and its DELETE trigger refuses everyone,
-- superuser included. The two probe rows this writes are permanent, the same
-- way rulekeeper_grants.sql's are. That is correct for a ledger and fine for
-- CI, which starts from an empty database every run.
--------------------------------------------------------------------------------

\set ON_ERROR_STOP on

--------------------------------------------------------------------------------
-- A disposable writer: may append platform-scope events, may read nothing.
--------------------------------------------------------------------------------
do $$
begin
  if not exists (select 1 from pg_roles where rolname = 'probe_chain_writer') then
    create role probe_chain_writer nologin;
  end if;
end
$$;

grant usage on schema audit to probe_chain_writer;

-- GRANT SELECT is deliberate. Without it the reads would ERROR, which is the
-- loud failure. The dangerous case is a grant with no policy behind it: the
-- reads succeed and return nothing.
grant select, insert on audit.event to probe_chain_writer;

drop policy if exists probe_chain_writer_append on audit.event;
create policy probe_chain_writer_append on audit.event
  for insert to probe_chain_writer
  with check (tenant_id is null);

-- Deliberately no SELECT policy for this role.

do $$
declare
  failures   int := 0;
  probe_id   uuid := 'cccccccc-0000-4000-8000-000000000001';
  v_first    bytea;
  v_second   bytea;
  v_prev     bytea;
  v_seen     bigint;
  n          int;
begin
  ---------------------------------------------------------------------------
  raise notice '--- 1. A role that cannot SEE the chain still LINKS to it ---';

  set local role probe_chain_writer;

  insert into audit.event
    (tenant_id, actor_type, actor_display, access_reason, action,
     entity_schema, entity_type, entity_id, metadata)
  values
    (null, 'platform_admin', 'Chain probe', 'Proving the chain links without read access',
     'platform.chain.probe', 'audit', 'event', probe_id,
     '{"probe":"v0018","ordinal":1}'::jsonb);

  insert into audit.event
    (tenant_id, actor_type, actor_display, access_reason, action,
     entity_schema, entity_type, entity_id, metadata)
  values
    (null, 'platform_admin', 'Chain probe', 'Proving the chain links without read access',
     'platform.chain.probe', 'audit', 'event', probe_id,
     '{"probe":"v0018","ordinal":2}'::jsonb);

  -- The premise: this role sees nothing, silently. If this ever returns rows,
  -- the test has stopped testing what it claims to.
  select count(*) into v_seen from audit.event;

  reset role;

  if v_seen <> 0 then
    failures := failures + 1;
    raise warning
      'FAIL: probe_chain_writer could see % row(s). The trap this test builds no '
      'longer exists, so the assertion below proves nothing. Check whether a '
      'SELECT policy now covers this role.', v_seen;
  else
    raise notice 'PASS: the writer sees zero rows — the trap is real';
  end if;

  ---------------------------------------------------------------------------
  select e.hash into v_first
    from audit.event e
   where e.metadata @> '{"probe":"v0018","ordinal":1}'::jsonb;

  select e.hash, e.prev_hash into v_second, v_prev
    from audit.event e
   where e.metadata @> '{"probe":"v0018","ordinal":2}'::jsonb;

  if v_first is null or v_second is null then
    failures := failures + 1;
    raise warning 'FAIL: the probe rows were not written at all';
  elsif v_prev is null then
    failures := failures + 1;
    raise warning
      'FAIL: prev_hash is NULL — the second event claims to BEGIN the chain. '
      'This is the V0018 defect: the trigger read the predecessor as the '
      'calling role, RLS hid it, and zero rows was taken for "no predecessor".';
  elsif v_prev <> v_first then
    failures := failures + 1;
    raise warning 'FAIL: prev_hash does not match the preceding row''s hash';
  else
    raise notice 'PASS: the second event links to the first';
  end if;

  ---------------------------------------------------------------------------
  raise notice '--- 2. The platform chain verifies ---';

  select count(*) into n from audit.verify_chain(null);
  if n <> 0 then
    failures := failures + 1;
    raise warning 'FAIL: the platform audit chain is broken at % point(s)', n;
  else
    raise notice 'PASS: audit.verify_chain(null) reports no breaks';
  end if;

  ---------------------------------------------------------------------------
  raise notice '--- 3. A verifier that cannot look REFUSES, rather than passing ---';

  set local role probe_chain_writer;
  begin
    select count(*) into n from audit.verify_chain(null);
    reset role;
    failures := failures + 1;
    raise warning
      'FAIL: verify_chain returned % break(s) to a role that can see none of '
      'the partition. Zero rows from a tamper detector that cannot read is not '
      '"verified", it is the absence of a check.', n;
  exception when insufficient_privilege then
    reset role;
    raise notice 'PASS: verify_chain refused to answer about an invisible partition';
  end;

  ---------------------------------------------------------------------------
  raise notice '--- 4. An empty partition verifies, and does not page anyone ---';

  -- The other side of check 3. Refusing when the view may be obscured is right;
  -- refusing for a tenant that simply has no events yet would make the scheduled
  -- monitor in docs/03 alert on every new dealership. Run as a role RLS does not
  -- constrain, zero rows means zero rows.
  begin
    select count(*) into n
      from audit.verify_chain('dddddddd-0000-4000-8000-00000000000e'::uuid);
    if n <> 0 then
      failures := failures + 1;
      raise warning 'FAIL: an empty partition reported % break(s)', n;
    else
      raise notice 'PASS: an empty partition verifies without raising';
    end if;
  exception when insufficient_privilege then
    failures := failures + 1;
    raise warning
      'FAIL: verify_chain refused to answer about a partition that is genuinely '
      'empty and fully visible. A tenant with no audit events yet is not a '
      'broken chain, and a monitor that throws on one gets switched off.';
  end;

  ---------------------------------------------------------------------------
  raise notice '--- 5. The definer role holds a read and nothing more ---';

  if has_table_privilege('mautodesk_auditchain', 'audit.event', 'INSERT')
     or has_table_privilege('mautodesk_auditchain', 'audit.event', 'UPDATE')
     or has_table_privilege('mautodesk_auditchain', 'audit.event', 'DELETE') then
    failures := failures + 1;
    raise warning 'FAIL: mautodesk_auditchain holds a write grant on audit.event';
  else
    raise notice 'PASS: mautodesk_auditchain can read and nothing else';
  end if;

  if exists (select 1 from pg_roles
              where rolname = 'mautodesk_auditchain'
                and (rolcanlogin or rolsuper or rolbypassrls)) then
    failures := failures + 1;
    raise warning
      'FAIL: mautodesk_auditchain can log in or bypass RLS. It owns a function; '
      'it is not an account, and its read must stay a policy';
  else
    raise notice 'PASS: mautodesk_auditchain cannot log in and cannot bypass RLS';
  end if;

  ---------------------------------------------------------------------------
  if failures > 0 then
    raise exception 'AUDIT CHAIN LINKAGE FAILED: % check(s) did not pass', failures;
  end if;
  raise notice 'All audit chain linkage checks passed.';
end
$$;

--------------------------------------------------------------------------------
-- Tidy up the disposable role. The rows it wrote stay, because the ledger is
-- append-only and that is the point of it.
--------------------------------------------------------------------------------
drop policy if exists probe_chain_writer_append on audit.event;
revoke all on audit.event from probe_chain_writer;
revoke all on schema audit from probe_chain_writer;
drop role if exists probe_chain_writer;
