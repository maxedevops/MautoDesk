# The four merged pull requests, for review

**Compiled 2026-12-05 against `main` at `7ae63f9`.** Requested in the owner
disposition at §3.4: all four merged with **CI as the only reviewer**, and no
person has read any of the diffs.

This is a reading guide, not a substitute for reading. It says what each pull
request changed, **which few files actually carry the risk**, and what to check
if you only have an hour.

---

## Why this is worth an hour

Three of the four are ordinary. One is not.

Everything in these four is reversible by a later commit **except the database
migrations**, and `V0016` and `V0017` are not ordinary migrations: they add
append-only triggers and a role, and `V0017` makes `sales.rule_set` immutable.
Once applied to a production database, **an approval written under those rules
cannot be edited** — only superseded by a new row. That is the intended
behaviour, and it is the thing most worth agreeing with before it governs real
approvals.

| PR | Merged | Squash commit | Scale | Risk |
| --- | --- | --- | --- | --- |
| #1 | 2026-11-14 | `f7a69e3` | 106 files, +22,489 / −671 | **High** — the whole DealerOS foundation |
| #2 | 2026-11-15 | `28af9c4` | 21 files, +2,648 / −85 | **Medium** — a new database role and grants |
| #4 | 2026-11-15 | `b541a0b` | 35 files, +4,916 / −215 | **High** — changed what GREEN means |
| #5 | 2026-12-05 | `6c3902d` | 6 files, +172 / −303 | **Low** — version bumps |

**One caveat about #5's numbers.** GitHub records it as 38 files, because its
branch was cut from a point that still contained #4's commits. The squash commit
that actually landed on `main` touched **six files**. Read `6c3902d`, not the
PR's file list — a worked example of why a PR's reported diff and what reached
`main` are not always the same thing.

---

## PR #1 — the DealerOS foundation · `f7a69e3`

The largest by an order of magnitude, and the one where a review is worth most,
because everything after it builds on its shapes.

**What it did:** the compliance / lending / titling schema (`V0010`), the pure
deal engine, the regulatory rule engine, the Oklahoma rule pack drafts (`V0012`,
`V0013`), API idempotency, the outbox dispatcher, and the first CI workflow that
had ever actually executed in this repository.

### Read these four files

| File | Why |
| --- | --- |
| `.../Sales.Domain/DealEngine.cs` | Every number that can reach a contract comes out of here. It is pure — no I/O, no clock, no database — which is what makes it reviewable at all |
| `.../Compliance.Domain/RuleEvaluator.cs` | Decides whether a deal is lawful. Superseded in part by #4; read them together |
| `db/migrations/V0010__compliance_lending_titling.sql` | The schema everything else assumes |
| `db/migrations/V0012__oklahoma_rule_pack_draft.sql` | Six drafted rules, and the `INTERPRETATION TO CONFIRM` notes that became register items |

### What to check

- **Money is `decimal` in C#, `numeric(14,2)` in SQL, and a *string* in JSON.**
  A `float` or a bare JSON number anywhere in the deal path is a defect. An
  architecture test enforces it; satisfy yourself the test is real.
- **The engine refuses rather than guesses.** It returns an error when a rule set
  is unapproved. Check that no path makes a refusal into a default.
- **The CI workflow had never run before this PR.** A quoting corruption meant it
  did not parse, so an unbroken row of green-looking runs was the absence of any
  run at all. Any run older than November 2026 did not run. That is worth
  internalising before trusting any historical green.

---

## PR #2 — the approval path · `28af9c4`

Small, and more consequential than its size.

**What it did:** `V0014` added the `mautodesk_rulekeeper` role and the
`rulekeeper` CLI — the only thing in the system that can record a rule approval.
`V0015` archived the first two tax statutes without putting a number in any rule
set.

### Read these two files

| File | Why |
| --- | --- |
| `db/migrations/V0014__rulekeeper_role.sql` | Creates a role that can write regulatory content. Check the grants are as narrow as they claim |
| `db/sources/us-ok/README.md` | Records the **custody** of each archived source — which were retrieved by tooling and which were transcribed by hand |

### What to check

- **`mautodesk_app` must never be able to write regulatory content.** The whole
  separation rests on this. Verify it in the grants rather than in the prose.
- **The credential comes from `RULEKEEPER_CONNECTION`**, never a command-line
  argument, so it cannot land in shell history or a process list. No migration
  contains a credential.
- **Custody is not uniform.** Three Service Oklahoma documents were transcribed
  and supplied by the project owner rather than fetched by tooling. CI re-hashes
  them on every build, which proves our copy has not changed — **never** that the
  published text has not.

---

## PR #4 — GRAY, banded tax, and the register · `b541a0b`

**The one to read if you read only one.** It changed what a GREEN verdict means.

### The defect it fixed

Every condition operator except `exists` / `not_exists` returned **false** when a
fact was absent. A rule over a field nobody had captured did not fire, produced
no finding, and the deal came back GREEN. **A half-filled deal was
indistinguishable from a lawful one** — it failed silently, and it failed in the
direction of saying yes.

Conditions are now three-valued (`Yes` / `No` / `Unknown`), composed with Kleene
logic: a decided **No** wins in `all`, a decided **Yes** wins in `any`, and
Unknown negates to Unknown. An undecidable rule returns `Unknown`, names the
facts it was missing, and the run is `Gray`.

**`RuleEvaluator.Version` went 1.0.0 → 2.0.0.** Runs already stored under 1.0.0
keep their recorded status: a run records what the engine of the day concluded,
and rewriting history would destroy the only evidence of what the system actually
told somebody.

### Read these five

| File | Why |
| --- | --- |
| `.../Compliance.Domain/RuleDefinition.cs` | The three-valued logic itself. The two precedence rules are what stop GRAY meaning nothing |
| `.../Compliance.Domain/RuleEvaluator.cs` | Readiness ranks Red → Gray → Yellow → Green |
| `.../Sales.Domain/TaxRuleSet.cs` | `BandError` — the four ways a band set can be quietly wrong |
| `db/migrations/V0016__gray_state_and_tax_bands.sql` | Widens two check constraints and drafts the Oklahoma excise tax |
| `db/migrations/V0017__approval_register.sql` | ~565 lines. Makes `sales.rule_set` append-only and seeds 30 register items |

### What to check

- **The bounded-top-band refusal.** A band set whose last band has an upper bound
  taxes a \$70,000 truck on \$50,000 of its value and says nothing. It produces a
  confident figure that is simply too small. Satisfy yourself `BandError` catches
  it.
- **A flat band amount is charged in full on entry**, because the statute says
  "or less": a \$900 car owes the whole twenty dollars. Prorating it would charge
  \$12, and a tax that is too low is as wrong as one too high — the dealer makes
  up the difference to the state.
- **`V0017` makes `sales.rule_set` append-only.** This is the irreversible one.
  An approval becomes a new version row, forever.
- **The register ships fully open**, and CI asserts it. No migration, seed or test
  may resolve a `pending_approval` item — a migration that filled one in would be
  approving its own work.
- **One CI nuance worth not over-reading:** the probe that tries to edit a tax
  rule set is refused by the *grant*, not by the append-only trigger. So that
  test does not exercise owner-level protection. Stated here because it would be
  easy to read the green as more than it is.

---

## PR #5 — CodeQL v4 and 26 advisories · `6c3902d`

Six files. No product code.

**What it did:** moved `github/codeql-action` from v3 (deprecated this month) to
v4, and cleared 26 dependency advisories — 20 high, 6 moderate — that had been
published against dependencies that had not changed.

### What to check

- **`next` 15.5.28 → 15.5.29** is the only one of the three bumps in the runtime
  rather than the build, so it is the only one with real exposure. A patch.
- **Tailwind 4.1.14 → 4.3.5** removed all 20 high advisories by bumping the
  *parent*: `@tailwindcss/oxide` dropped its `tar` dependency entirely between
  4.1 and 4.3. The tempting alternative — overriding `tar` across a major inside
  someone else's dependency tree — was avoided.
- **The lesson is more durable than the fix.** A green `pnpm audit` is a
  point-in-time claim about the world, not a property of this repository. `main`
  went from green on 15 November to 26 advisories on 4 December with **not one
  commit in between**.

---

## If you have an hour

1. **`RuleDefinition.cs` and `RuleEvaluator.cs`** (PR #4) — 30 minutes. This is
   where a wrong answer becomes a compliance verdict.
2. **`V0017`'s trigger and grants** — 15 minutes. It is append-only and it is not
   easily undone.
3. **`DealEngine.cs`'s `Banded()` and `BandError`** (PRs #1 and #4) — 15 minutes.
   Every figure on a contract passes through it.

The rest is reviewable later without risk. These three are the ones where a later
correction costs more than a reading now.

---

## What a reading cannot fix

Three things are outside the scope of any code review of these four:

- **No rule or tax figure is approved**, so none of this engine has ever priced a
  real deal. A review confirms the machinery; it does not confirm the law.
- **The migrations have never run anywhere but CI.** Docker was unavailable on
  the development machine when `V0016` and `V0017` were written, so CI was their
  first execution. They have not run against a production-shaped database.
- **No human has read these diffs**, which is the condition this document exists
  to change, and it remains true until somebody does.
