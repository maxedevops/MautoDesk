# Two taxes: what the owner's summary settles, and what it cannot

**Date:** 2026-12-05
**Input:** `docs/research/2026-12-05-owner-excise-summary.md`
(sha256 `a2e7a74a75d03605d74ea9dcbff5c0650c1b1b6808ae338bc5d3884ce487a5ac`)
**Reads against:** `V0015` (archived statutes), `V0016` (the banded excise draft),
`docs/21` §§ 4–5, `TaxRuleSet`, `DealEngine`

The owner supplied a summary of how Oklahoma charges motor vehicle tax. It is
research, not a source — see the archive note for why. This is what it changes.

Short version: it **confirms the shape** of what `docs/21` found, **does not
settle** the one question worth real money, **fails to corroborate** the item it
looks most like corroborating, and **raises one capability gap nobody had
identified** along with two smaller ones.

---

## 1. What it confirms

Each of these already had a home in the repository, and the summary agrees with
it. Agreement from a secondary source is not evidence for a rule, but it is a
reason to be less worried that we had misread the structure.

| Claim | Where we already had it |
| --- | --- |
| Two separate state taxes, computed separately and added | `docs/21` §5.1 — identified as a schema and engine change |
| Used-vehicle excise is `$20` on the first `$1,500` plus 3.25% of the remainder | `V0016`, drafted from 68 O.S. § 2103(A)(1)(c) as archived and hashed by `V0015` |
| The flat band is charged in full on entry | `TaxBand.Flat` — "a nine-hundred-dollar car still pays the full twenty" |
| No city or county tax applies to motor vehicle sales | `docs/21` §5.3 — `localRateSource` answered as "none applies" |
| The excise tax rounds to the dollar | `TaxRounding.Dollars`, from § 2103 |

The worked examples are arithmetically consistent with `V0016`'s drafted bands.
Example B's `$621.25` is the figure `docs/21` §4 derives independently. That is
a useful cross-check on the band implementation, and `TaxBandTests` already
asserts it.

---

## 2. Where it looks like corroboration and is not

The summary states the trade-in asymmetry plainly: a trade-in reduces the base
for the 1.25% sales tax and **not** for the 3.25% excise tax. `docs/21` §5.2 had
already flagged that the excise half of this rests on a Service Oklahoma
bulletin rather than on statutory text, because the statute's phrase "before any
discounts or credits are given for a trade-in" appears in § 2103(A)(1) **inside
the off-road 4.5% sentence** — and an exclusion written into one rate is not a
rule about the others.

Now notice what this summary opens with: a **combined 4.5% state rate**
(3.25 + 1.25). There are therefore two different 4.5% figures in play — one a
sum of two taxes, one a distinct rate on off-road vehicles that happens to carry
the trade-in exclusion language. A summariser conflating those two would
generate exactly the assertion this document makes, from exactly the sentence
`docs/21` warned about.

So this is **not independent corroboration**. It may be the same reading, one
step further from the source. `docs/21` §5.2's caution stands undiminished, and
the Service Oklahoma bulletins in §7 remain the thing that settles it.

This is the clearest illustration of why the project rule exists. The summary is
plausible, internally consistent, arithmetically correct, and still cannot
establish the one fact it most confidently asserts.

---

## 3. The question worth money, still unsettled

`docs/21` §4 found that the tax reviewer's new/used classification ("a vehicle
sold by a dealer for the first time is treated as new, regardless of model
year", per OAC 710:60-7-2) appears to conflict with **68 O.S. § 2103(E)**, which
says a latest-model vehicle **sold by a licensed used motor vehicle dealer**
"shall be considered a used vehicle for purposes of determining excise tax".

The summary's own definition:

> A vehicle is considered "used" for excise tax purposes if it has been
> previously registered in Oklahoma with excise tax paid, or previously
> registered in another state and is not the latest manufactured model year.

Apply that to this product's bread-and-butter transaction — a late-model car
bought at out-of-state auction and retailed by a licensed used dealer:

| Source | Latest model year, previously registered out of state, sold by a licensed used dealer |
| --- | --- |
| This summary | Fails "not the latest manufactured model year" → **new** → 3.25% on the full price |
| 68 O.S. § 2103(E) | Sold by a licensed used dealer → **used** → `$20` + 3.25% on the remainder |

At `$20,000` that is `$650` against `$621`, a constant **`$28.75`** apart
before rounding. The summary and the reviewer now agree with each other, and
neither addresses § 2103(E).

**That makes the question more urgent, not less.** Two secondary sources stating
a general rule that omits a statutory exception is evidence about what is
commonly believed, not about what the statute requires — and the dealer carries
the assessment risk whichever way it falls. It stays an attorney question, and
it is the single highest-value one open. `docs/21` §4 and the register item are
unchanged.

---

## 4. New: the taxable base has a floor nobody modelled

This is the summary's real contribution.

> if the reported price is more than 20% below the vehicle's standard market
> value (NADA/J.D. Power average retail), Service Oklahoma will assess the tax
> using a value within that 20% range unless you have an official appraisal or
> proof of damage.

Nothing in this system can express that, and the reason is not a missing field.

**It needs a fact the deal does not contain.** Every input to `TaxableAmount` is
a figure from the deal itself — price, trade allowance, taxable fees. A floor at
80% of average retail needs a *third-party valuation*, which is licensed data
(J.D. Power / NADA), not something to be guessed, scraped, or inferred. Until
that fact is captured there is no honest number, which is precisely what
`RuleEvaluator` 2.0.0 exists for: the rule returns `UNKNOWN`, names the missing
fact, and the run goes `GRAY`.

**It is discretionary agency action, so it must not be computed as a number.**
"Service Oklahoma *will assess* … *unless* you have an official appraisal or
proof of damage" describes what an examiner does, with two documentary escapes.
A DMS that quietly raised the taxable base to book value would put a figure on a
retail contract that the state may never assess, and one the dealer never
agreed. A DMS that ignored it would let a deal go out that gets reassessed at
the counter with the customer standing there.

So the correct shape is a **warning, not a line item** — the same conclusion the
counsel review forced for `OK-TITLE-TYPE-001`:

> This price is more than 20% below average retail for this vehicle. Expect
> Service Oklahoma to assess tax on a higher value unless an official appraisal
> or documented damage is on file.

with the three facts it depends on named: average retail value, appraisal on
file, documented damage. That belongs in the **compliance engine**, not the tax
engine, and it is a `compliance.pending_approval` item plus a vendor decision —
not a coding task that can be finished today.

**Consequence for the roadmap.** Low-price deals are common in this market
(cash cars, wholesale-adjacent retail, damaged units). A product that is silent
here is silent on a real and routine assessment risk.

---

## 5. New, smaller: two more gaps

### 5.1 Exemptions, one of which needs cross-deal history

Four excise exemptions: immediate-family gift (Form 794), new resident (owned
and registered in the prior state ≥ 60 days), 100% disabled veteran, and
inheritance.

These are **operable today** — `LineItemKind.TaxOverride` is the designed escape
hatch, and it deliberately puts the override, its amount and its reason on the
contract and in the audit trail rather than letting someone type over a total.
So a dealer is not blocked. What is missing is that nothing *recognises* an
exemption, names the document it requires, or checks it.

One of them does not fit the engine's shape at all. "Exempt on one vehicle every
three years" is a fact about **a customer's history across deals**, not about
this deal. Every rule the evaluator takes today is a predicate over one deal's
facts. A three-year lookback is the first rule that needs to ask a question of
the database, and it should be designed deliberately rather than discovered
while implementing it.

### 5.2 The titling deadline, and the penalty schedule behind it

60 days for passenger vehicles, motorcycles, RVs and trailers; 30 days for
commercial and other non-exempt vehicles; daily penalties after that.

This is **not** the temporary-tag duration in `docs/21` §5.4 — different clock,
different consequence. No rule set holds either the deadline or the penalty
schedule. It is also a *post-sale* obligation, so it has no home in the deal
calculation at all; it is a Deal Guardian concern, and Deal Guardian is not
built.

### 5.3 One candidate answer for an open register item

The summary says the base is the purchase price "after manufacturer rebates and
dealer discounts", which would make Oklahoma `RebateTaxTreatment.NotTaxable`.
That is a structural answer to an open register question rather than a figure,
but it still needs a source before it is recorded. Noted so the question is not
re-derived.

---

## 6. What is being built on the strength of this

The **engine capability** for two taxes with independent bases, which `docs/21`
§5.1 had already identified and which does not depend on any number from this
summary. Oklahoma's two taxes differ in base, rate structure, trade-in
treatment and rounding, and `TaxRuleSet` models exactly one tax today: one
`StateRate`, one `Bands`, one `TradeInCredit`, one `Rounding`. `DealCalculation`
carries one `TaxableAmount`, one `TaxRate` and one `SalesTax` into an
append-only snapshot.

**No number from this summary enters a rule set, or a test.** Even the new unit
tests use obviously invented rates (4% and 2%), because a figure in a test
fixture is a figure in the repository, and the next person needing one would
copy it. The real rates become real when the Service Oklahoma bulletins and
68 O.S. §§ 1355(2) and 2106 are archived and hashed — still `docs/21` §7 item 1.

### What was built

- **`TaxComponent`** — one tax, with its own base rules, rate or bands,
  trade-in policy, rounding and citation. Every rate on it is nullable, and
  **null is not zero**: an unsourced rate makes the engine refuse and name the
  tax, rather than charging nothing.
- **`TaxRuleSet.Taxes`** — a list. A single-tax jurisdiction is the one-element
  case, not a different shape. `RuleError` aggregates every component's own
  error plus the two things only a set can get wrong: naming no tax, and naming
  one twice.
- **`DealEngine`** — one pass per tax, each against its own base. A trade
  allowance that is *not* credited against a tax now says so on the step, which
  is where a manager asking why two bases differ will look.
- **`DealCalculation.TaxLines`** — the authoritative breakdown. It needed no new
  column: `sales.deal_calculation.output` already holds the whole serialized
  snapshot and `content_hash` covers it, so the breakdown is inside the hash
  printed on the contract. `V0019` documents that rather than duplicating it.
- **A tightened approval gate.** An *approved* flat-rate tax must now state
  `localRateSource` explicitly — `"none"` is how Oklahoma's statutory exclusion
  gets recorded. Previously an absent local rate silently became zero. No
  approved rule set exists, so nothing was invalidated, but every future draft
  must now say which world it is in.
- 10 new tests, 288 passing.

### What was deliberately not built

- **The v3 Oklahoma draft row.** Writing it now would mean a row with
  `UNVERIFIED` where the rate goes, replaced the moment the bulletins land. It
  is worth writing once, with real figures, and it interacts with the rule-set
  overlap constraint in ways that want a live database to verify.
- ~~The HTTP surface.~~ **Done**, in a follow-up, once a machine with Docker was
  available to regenerate the contract. `DealCalculationDto` now carries
  `taxLines`, a `TaxLineDto` per tax — code, label, base, effective rate, amount,
  basis and citation, every amount a decimal string. The two scalars are kept
  and now documented as the *primary* tax's, because deployed readers refer to
  them and a blend of two bases reconciles to nothing.

  Three things that came out of doing it rather than planning it:

  1. **A single-tax jurisdiction gets a one-element `taxLines` too.** It would
     have been cheaper to emit the array only where there is more than one tax.
     That would mean a client has to know which states are multi-tax before it
     knows which field to read, which is the same defect as the engine's, one
     layer up.
  2. **The breakdown is asserted on the raw JSON, not only the deserialized
     DTO.** A nested `amount` is exactly where a JSON number slips in
     unnoticed, because the enclosing object still looks right.
  3. **The new integration fixture gives its two taxes different trade-in
     treatment, and the test deal has a trade.** On a cash deal the two bases
     coincide, so an API that collapsed them would pass. The test also records
     what the total is *not*: 1,100.00 on that deal is not 6% of 20,000 and not
     6% of 15,000, which is the arithmetic reason the breakdown has to exist.

  Its rates are 4% and 2% — invented, and cited as invented. Still no figure
  from any jurisdiction in any fixture.
- **Anything from §4 or §5.** The valuation floor, the exemptions and the
  titling deadline are vendor, counsel and Deal Guardian questions, not engine
  changes.

---

## 7. Register items this opens

Nothing here may be written into `compliance.pending_approval` by a migration,
a seed or a test. Recorded so a human can open them through the proper path:

| Question | Who | Why it cannot be settled here |
| --- | --- | --- |
| Does § 2103(E) override OAC 710:60-7-2 for a licensed used dealer selling a latest-model vehicle? | Attorney | A statute against an administrative rule, worth `$28.75` a deal on this product's core transaction |
| Is the excise trade-in exclusion a rule about the 3.25% rate, or only about the off-road 4.5% rate? | Attorney / CPA | §2 above: the one secondary source we have may be a misreading of the same sentence |
| Which valuation source, under what licence, and does a 20%-below-book warning go on the deal? | Owner (vendor), then attorney | §4: licensed data plus discretionary agency action |
| Should the four excise exemptions be modelled as rules, or remain documented `TaxOverride` practice? | Owner, then attorney | §5.1; the three-year veteran lookback needs cross-deal history either way |
| Where do the titling deadline and late-penalty schedule live? | Owner | §5.2; post-sale, so arguably Deal Guardian and not the deal engine |
