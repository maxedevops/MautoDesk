--------------------------------------------------------------------------------
-- MautoDesk — V0019 a jurisdiction may levy more than one tax on one sale
--
-- This migration changes no data and no structure. It records, where a reader
-- will actually look, that two columns no longer mean quite what their names
-- say — because the alternative is a report that silently understates a tax.
--
-- ============================================================================
-- WHAT CHANGED ABOVE THE DATABASE
-- ============================================================================
--
-- Until now a rule set described ONE tax: one rate, one band set, one trade-in
-- policy, one rounding rule. Oklahoma levies two on the same sale, and they are
-- not variations of each other:
--
--   * motor vehicle EXCISE tax — graduated for a used vehicle (V0016 drafts the
--     bands from 68 O.S. § 2103(A)(1)(c) as archived by V0015), assessed on the
--     full price with NO trade-in reduction, rounded to the dollar;
--
--   * motor vehicle SALES tax — a flat rate, assessed on the price LESS the
--     trade-in allowance, rounded to the cent.
--
-- One trade-in policy cannot serve both. On any deal with a trade, whichever
-- policy were configured would be wrong for one of the two taxes — and wrong in
-- the direction of a figure on a signed retail contract. So `rules` gains a
-- schema_version 3 with an explicit `taxes` array, each entry carrying its own
-- rate or bands, its own trade-in policy, its own rounding and its own
-- citation. A single-tax jurisdiction is the one-element case.
--
-- schema_version 1 and 2 rows are NOT migrated. They described one tax with the
-- tax-shaped keys at the root of the object, the reader still understands that
-- shape as the one-element case, and an applied migration is never edited. Those
-- rows remain the law of their own effective windows.
--
-- ============================================================================
-- WHY NO COLUMN IS BEING ADDED
-- ============================================================================
--
-- The per-tax breakdown is already persisted. `sales.deal_calculation.output`
-- holds the entire serialized snapshot, the new `taxLines` array included, and
-- `content_hash` is taken over `input || output`, so the breakdown is inside the
-- hash that gets printed on the contract. Adding a projection column would
-- create a second place for the same fact to live and drift from.
--
-- The scalar money columns beside it are, as V0004 says, "a projection of the
-- snapshot, never an independent source of truth". Two of them need their
-- meaning written down now that a snapshot can hold several taxes.
--------------------------------------------------------------------------------

comment on column sales.deal_calculation.taxable_amount is
  'The base of the PRIMARY tax — the first entry in the rule set''s `taxes` '
  'array — and not a total or an average of several bases. Equal to the one '
  'taxable amount wherever the jurisdiction levies one tax, which is every '
  'jurisdiction except Oklahoma today. Where it levies several with different '
  'bases, `output -> ''taxLines''` is authoritative and this column is a '
  'convenience for indexing and reporting. It is deliberately NOT blended: an '
  'excise tax on the full price plus a sales tax on the price less the trade '
  'have no common base, and a mean of the two would reconcile to neither, so a '
  'report filtering on it would be comparing a number to itself incorrectly '
  'rather than visibly failing.';

comment on column sales.deal_calculation.sales_tax is
  'TOTAL tax on the deal: the sum of every entry in `output -> ''taxLines''`. '
  'The name predates multi-tax jurisdictions and has always been a total, so '
  'its meaning is unchanged — but in Oklahoma it is excise tax PLUS motor '
  'vehicle sales tax, not "the sales tax", and a reader reconciling it against '
  'a single statutory rate will not succeed. Break it down by tax through '
  '`output`, never by dividing this by a rate.';

--------------------------------------------------------------------------------
-- Assert the premise this migration rests on, rather than trusting the comment
-- above to stay true. If `output` ever stopped being the whole snapshot, the
-- claim that no projection column is needed would quietly become false.
--------------------------------------------------------------------------------
do $$
declare
  output_notnull boolean;
  hashed         boolean;
begin
  select a.attnotnull into output_notnull
    from pg_attribute a
   where a.attrelid = 'sales.deal_calculation'::regclass
     and a.attname = 'output'
     and not a.attisdropped;

  if output_notnull is distinct from true then
    raise exception
      'sales.deal_calculation.output is missing or nullable. The per-tax '
      'breakdown lives in that column; if a snapshot can be written without it, '
      'the tax detail can be lost and this migration''s reasoning no longer '
      'holds — a projection column would be needed instead.';
  end if;

  select a.attnotnull into hashed
    from pg_attribute a
   where a.attrelid = 'sales.deal_calculation'::regclass
     and a.attname = 'content_hash'
     and not a.attisdropped;

  if hashed is distinct from true then
    raise exception
      'sales.deal_calculation.content_hash is missing or nullable, so the tax '
      'breakdown inside `output` is no longer covered by the hash printed on '
      'the contract.';
  end if;

  raise notice
    'Two taxes on one sale: rule set schema_version 3 adds an explicit `taxes` '
    'array. No column added — the breakdown rides in `output` and is covered by '
    'content_hash. taxable_amount now documents itself as the PRIMARY tax''s '
    'base and sales_tax as the TOTAL of every tax.';
end
$$;

--------------------------------------------------------------------------------
-- The rule-set shape is versioned, so say what version 3 means. V0016 described
-- 1 and 2; this replaces that comment with one covering all three rather than
-- leaving a reader to find the newest of two overlapping descriptions.
--------------------------------------------------------------------------------
comment on column sales.rule_set.schema_version is
  'The shape of the rules jsonb. 1: a single stateRate/localRate scalar pair. '
  '2: adds an ordered bands array for jurisdictions whose tax is not a flat '
  'percentage (Oklahoma levies $20 on the first $1,500 of value plus 3.25% of '
  'the remainder, 68 O.S. 2103) and taxRounding, because the same section '
  'rounds the excise tax to the nearest dollar while every other line on the '
  'deal rounds to the cent. 3: adds an explicit `taxes` array, because a '
  'jurisdiction may levy MORE THAN ONE tax on one sale and they need not share '
  'a base — Oklahoma''s excise tax allows no trade-in credit while its motor '
  'vehicle sales tax allows a full one, so one tradeInCreditPolicy cannot '
  'serve both. Each entry carries its own code, label, rate or bands, '
  'trade-in policy, rounding and sourceCitation; a single-tax jurisdiction is '
  'the one-element case. The engine reads all three shapes, treating a '
  '1 or 2 row as one tax. In any shape a tax may carry bands or a flat rate '
  'but never both, and the engine refuses the row rather than choosing. A rate '
  'left absent or UNVERIFIED is UNKNOWN, never zero: the engine refuses the '
  'deal and names the tax.';
