--------------------------------------------------------------------------------
-- MautoDesk — V0018 the audit chain links regardless of who is writing
--
-- Authorised by the product owner on 2026-12-05 (docs/21 §8, item 3.2), which
-- is the decision docs/17 §5 said someone had to make rather than a migration.
--
-- ============================================================================
-- THE DEFECT
-- ============================================================================
--
-- audit.chain_event() runs BEFORE INSERT as the CALLING role and reads the
-- previous row to compute prev_hash:
--
--     select e.hash into v_prev from audit.event e
--      where e.tenant_id is not distinct from new.tenant_id
--      order by e.id desc limit 1;
--
-- audit.event is FORCE row level security. A role that may INSERT but cannot
-- SELECT a partition does not get an error from that query — it gets ZERO ROWS.
-- So prev_hash is NULL, the row claims to begin the chain, and
-- audit.verify_chain() reports the ledger broken at every such row.
--
-- An append-only ledger whose links are quietly absent is worse than no ledger,
-- because it still looks like evidence.
--
-- V0014 patched this for mautodesk_rulekeeper by giving it a narrow SELECT
-- policy over platform-scope rows, and recorded that mautodesk_app had the same
-- problem. The patch worked, but it treats a property of the TRIGGER as if it
-- were a property of each role, which means every future role gets to rediscover
-- the trap — and discovers it silently.
--
-- ============================================================================
-- A CORRECTION TO WHAT WAS WRITTEN BEFORE
-- ============================================================================
--
-- docs/17 §5 says "any platform-scope audit event the API writes also gets
-- prev_hash = NULL". Reading the policy rather than the note: that is not what
-- happens. mautodesk_app's policy is
--
--     using (tenant_id = app.current_tenant_id())
--     with check (tenant_id = app.current_tenant_id())
--
-- and it is FOR ALL, so the WITH CHECK governs INSERT too. A platform-scope row
-- has tenant_id null, and `null = <anything>` is NULL rather than true — NULL is
-- not true, so the insert is REFUSED outright. mautodesk_app cannot write a
-- platform-scope audit event at all today.
--
-- The defect is therefore PREVENTIVE, not live. It is the trap waiting for
-- whoever first grants that write: add the WITH CHECK and forget the matching
-- read, and the chain forks in silence from that day forward. This migration
-- removes the trap rather than the symptom, and grants nobody any new write.
--
-- ============================================================================
-- THE FIX, AND WHY THIS ONE
-- ============================================================================
--
-- docs/17 §5 lists three options. This takes the second, with the narrowest
-- owner it can be given:
--
--   1. A SELECT policy for mautodesk_app over platform rows — REJECTED. V0006
--      states platform rows are "deliberately NOT visible to a tenant session".
--      Reversing that to fix a hashing bug would trade a latent defect for a
--      standing one, and it would have to be repeated for every future role.
--
--   2. A SECURITY DEFINER chain function — TAKEN. The predecessor lookup stops
--      depending on who is inserting. One change fixes every role that exists
--      and every role that will exist.
--
--   3. A dedicated identity per writer — REJECTED as the general answer. It is
--      what V0014 effectively did, and it does not scale past a handful of
--      writers.
--
-- The definer is NOT the superuser and NOT the table owner. It is a new NOLOGIN
-- role that owns exactly one function and holds exactly one privilege: SELECT on
-- audit.event. The read it needs is therefore written down as a policy anybody
-- can inspect, rather than inherited from a role that could do anything.
--
-- What this does NOT do: it grants no role any new ability to WRITE an audit
-- event, and it makes no platform-scope row visible to any tenant session. The
-- chain function reads one hash into a local variable and returns no rows to
-- its caller.
--------------------------------------------------------------------------------

--------------------------------------------------------------------------------
-- 1. The definer role. It cannot log in, so it is not a credential; it exists
--    only to own a function and to hold the one read that function needs.
--------------------------------------------------------------------------------
do $$
begin
  if not exists (select 1 from pg_roles where rolname = 'mautodesk_auditchain') then
    create role mautodesk_auditchain nologin;
  end if;
end
$$;

alter role mautodesk_auditchain nologin nosuperuser nocreatedb nocreaterole
                                noinherit nobypassrls;

comment on role mautodesk_auditchain is
  'Owns audit.chain_event() and nothing else. NOLOGIN: not a credential, and no '
  'connection string anywhere names it. Its single privilege is SELECT on '
  'audit.event, which exists so the chain can find its predecessor no matter '
  'which role is appending. It cannot bypass RLS — the read is a policy, not an '
  'exemption.';

grant usage on schema audit to mautodesk_auditchain;
grant select on audit.event to mautodesk_auditchain;

drop policy if exists event_chain_linkage on audit.event;
create policy event_chain_linkage on audit.event
  for select to mautodesk_auditchain
  using (true);

comment on policy event_chain_linkage on audit.event is
  'The whole ledger, readable by the one role that owns the chain function. '
  'Deliberately unscoped: a chain is only verifiable if its links can be found, '
  'and a predecessor the hasher cannot see produces a row that lies about '
  'beginning the chain. No session authenticates as this role.';

--------------------------------------------------------------------------------
-- 2. The chain function, unchanged in behaviour and changed in execution
--    context. The body is identical to V0001's apart from schema-qualifying
--    digest(), which matters once search_path is pinned.
--------------------------------------------------------------------------------
create or replace function audit.chain_event() returns trigger
  language plpgsql
  security definer
  set search_path = pg_catalog, public
  as $$
declare
  v_prev bytea;
  v_lock bigint;
begin
  v_lock := ('x' || substr(md5(coalesce(new.tenant_id::text, 'platform')), 1, 15))::bit(60)::bigint;
  perform pg_advisory_xact_lock(v_lock);

  select e.hash into v_prev
    from audit.event e
   where e.tenant_id is not distinct from new.tenant_id
   order by e.id desc
   limit 1;

  new.prev_hash := v_prev;
  new.hash := public.digest(
      coalesce(encode(v_prev, 'hex'), '')
      || '|' || new.event_id::text
      || '|' || coalesce(new.tenant_id::text, '')
      || '|' || extract(epoch from new.occurred_at)::text
      || '|' || new.actor_type
      || '|' || coalesce(new.actor_id::text, '')
      || '|' || new.action
      || '|' || coalesce(new.entity_type, '')
      || '|' || coalesce(new.entity_id::text, '')
      || '|' || coalesce(new.before_state::text, '')
      || '|' || coalesce(new.after_state::text, '')
      || '|' || coalesce(new.metadata::text, ''),
      'sha256');
  return new;
end
$$;

-- Ownership transfer needs CREATE on the schema; it is not needed afterwards,
-- so the role does not keep it. A NOLOGIN role that can create objects in the
-- audit schema is a larger thing than this needs to be.
grant create on schema audit to mautodesk_auditchain;
alter function audit.chain_event() owner to mautodesk_auditchain;
revoke create on schema audit from mautodesk_auditchain;

-- EXECUTE is deliberately LEFT as it is, which is the opposite of the reflex.
--
-- The reflex is to revoke a SECURITY DEFINER function from PUBLIC. Here that
-- would buy nothing and risk everything. Nothing, because a plpgsql TRIGGER
-- function cannot be invoked outside trigger context at all — PostgreSQL
-- rejects the call before a line of the body runs, so there is no surface to
-- close. Everything, because if trigger firing were ever to re-check EXECUTE
-- against the inserting role, revoking it would stop EVERY audit write in the
-- system, and this migration has never been applied anywhere but CI.
--
-- A hardening step whose failure mode is "the ledger stops accepting rows" has
-- to earn its place. This one cannot.

comment on function audit.chain_event() is
  'SECURITY DEFINER since V0018, owned by mautodesk_auditchain. The predecessor '
  'lookup must not depend on whether the INSERTING role can see the previous '
  'row: under FORCE RLS an invisible predecessor returns zero rows rather than '
  'an error, so prev_hash would be NULL and the row would claim to begin the '
  'chain. search_path is pinned and digest() is schema-qualified, because a '
  'definer function that resolves names through the caller''s search_path is a '
  'privilege escalation waiting to be found.';

--------------------------------------------------------------------------------
-- 3. The other half of the same defect: a verifier that cannot see a partition
--    reports it HEALTHY.
--
--    audit.verify_chain() returns the rows whose prev_hash does not match their
--    predecessor. Run by a role that cannot see the partition at all, it finds
--    no rows, so it returns none, so it says "verified". The one function whose
--    entire purpose is to detect tampering fails in the reassuring direction.
--
--    It stays SECURITY INVOKER on purpose. Making it a definer would let any
--    tenant session ask about another tenant's chain, trading a false negative
--    for a cross-tenant leak. Instead it now REFUSES to answer about a partition
--    in which it can see nothing: an empty answer is never silently a pass.
--
--    But "I can see nothing" and "there is nothing" are different facts, and
--    only one of them is a reason to refuse. A brand-new tenant has no audit
--    events, and its chain is vacuously intact; docs/03 says to run this on a
--    schedule and alert on any returned row, so a version that threw for every
--    quiet tenant would be a monitor that cries wolf until someone turns it off.
--
--    row_security_active() separates the two. When RLS is not being applied to
--    the caller for this table, zero rows means the partition is genuinely
--    empty, and empty verifies. When RLS IS being applied, zero rows is
--    ambiguous and it raises. A role with full sight of an empty partition gets
--    a spurious refusal, which is the direction worth erring in: a tamper
--    detector may be too loud, never too quiet.
--------------------------------------------------------------------------------
drop function if exists audit.verify_chain(uuid);

create function audit.verify_chain(p_tenant_id uuid)
returns table (broken_at_id bigint, occurred_at timestamptz)
language plpgsql stable as $$
declare
  v_visible bigint;
begin
  select count(*) into v_visible
    from audit.event e
   where e.tenant_id is not distinct from p_tenant_id;

  if v_visible = 0 and row_security_active('audit.event'::regclass) then
    raise exception
      'audit.verify_chain: no rows of this partition are visible to %, and row '
      'level security is being applied to this role, so it cannot be told '
      'whether the partition is empty or merely hidden. That is NOT a clean '
      'chain — it is the absence of a check. Run it as a role that can read the '
      'partition.',
      current_user
      using errcode = 'insufficient_privilege';
  end if;

  return query
    select e.id, e.occurred_at
      from audit.event e
      left join lateral (
        select p.hash from audit.event p
         where p.tenant_id is not distinct from e.tenant_id and p.id < e.id
         order by p.id desc limit 1
      ) prev on true
     where e.tenant_id is not distinct from p_tenant_id
       and e.prev_hash is distinct from prev.hash;
end
$$;

comment on function audit.verify_chain(uuid) is
  'Returns one row per break in the hash chain for a partition; zero rows means '
  'verified. SECURITY INVOKER on purpose: a definer version could be asked about '
  'another tenant. As of V0018 it RAISES rather than returning zero rows when it '
  'can see nothing AND row level security is being applied to the caller, '
  'because "I could not look" and "I looked and it was fine" must not be the '
  'same answer from a tamper detector. An empty partition read by a role that '
  'RLS does not constrain still verifies, so a tenant with no events yet does '
  'not page anyone.';

--------------------------------------------------------------------------------
-- 4. Assert what was just built, because a privilege nobody checks is a
--    privilege that drifts.
--------------------------------------------------------------------------------
do $$
declare
  is_definer boolean;
  fn_owner   text;
  fn_path    text[];
  can_login  boolean;
  can_bypass boolean;
  policies   int;
begin
  select p.prosecdef, pg_get_userbyid(p.proowner), p.proconfig
    into is_definer, fn_owner, fn_path
    from pg_proc p join pg_namespace n on n.oid = p.pronamespace
   where n.nspname = 'audit' and p.proname = 'chain_event';

  if not is_definer then
    raise exception 'audit.chain_event() is not SECURITY DEFINER; the chain will '
                    'still fork for any role that cannot read its predecessor';
  end if;

  if fn_owner <> 'mautodesk_auditchain' then
    raise exception 'audit.chain_event() is owned by %, not mautodesk_auditchain. '
                    'A definer function owned by a powerful role runs its body '
                    'with that role''s rights.', fn_owner;
  end if;

  if fn_path is null or not ('search_path=pg_catalog, public' = any(fn_path)) then
    raise exception 'audit.chain_event() has no pinned search_path (proconfig = %). '
                    'A SECURITY DEFINER function without one resolves names '
                    'through the caller''s search_path.', fn_path;
  end if;

  select rolcanlogin, rolsuper or rolbypassrls
    into can_login, can_bypass
    from pg_roles where rolname = 'mautodesk_auditchain';

  if can_login then
    raise exception 'mautodesk_auditchain can log in. It owns a function; it is '
                    'not an account.';
  end if;

  if can_bypass then
    raise exception 'mautodesk_auditchain can bypass row level security. Its read '
                    'must be a policy that can be inspected, not an exemption.';
  end if;

  -- It must hold exactly the one policy it was given, and no write grant.
  select count(*) into policies
    from pg_policies
   where schemaname = 'audit' and tablename = 'event'
     and 'mautodesk_auditchain' = any(roles);

  if policies <> 1 then
    raise exception 'Expected exactly 1 policy on audit.event for '
                    'mautodesk_auditchain, found %.', policies;
  end if;

  if has_table_privilege('mautodesk_auditchain', 'audit.event', 'INSERT')
     or has_table_privilege('mautodesk_auditchain', 'audit.event', 'UPDATE')
     or has_table_privilege('mautodesk_auditchain', 'audit.event', 'DELETE') then
    raise exception 'mautodesk_auditchain has a write grant on audit.event. It '
                    'reads one hash; it never writes.';
  end if;

  raise notice
    'Audit chain linkage fixed: chain_event() is SECURITY DEFINER owned by a '
    'NOLOGIN role with SELECT and nothing else, so prev_hash no longer depends '
    'on the inserting role''s visibility. verify_chain() now raises instead of '
    'reporting a partition it cannot see as healthy. No role gained a write.';
end
$$;
