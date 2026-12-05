# The second Oklahoma review, and what it actually settles

**Returned 2026-12-05.** Archived verbatim at
[`docs/reviews/2026-12-05-attorney-cpa-owner-review.md`](reviews/2026-12-05-attorney-cpa-owner-review.md),
`sha256 4be16f7997b08eebd5af9dfd651ab8c1e99550de794a928cb1a3a6b4f82275fa`.

Three parts: a legal review of the ten drafted rule versions and nine
interpretive questions, a tax review of the excise rule set and its nine open
fields, and the product owner's dispositions on the eight items nobody outside
could settle.

This document records what the review **settles**, what it **changes**, what it
**opens that we did not know was open**, and two places where it understates what
this repository already holds.

---

## 1. Provenance, stated plainly

Both reviewers disclaim the status the register asks for:

> I cannot represent that I am an attorney admitted to the Oklahoma Bar or create
> an attorney-client relationship.

> This is a statutory and agency-guidance comparison, not a tax opinion or legal
> representation.

The project owner has decided to proceed on this basis, and that decision stands.
**It is recorded rather than argued**, and it must be recorded on each register
item too, because `reviewer_discipline` on those rows says `attorney` and
`cpa_or_tax_counsel`. A disposition written against those rows without the note
would read, later, as something it was not.

This does not reduce the review's usefulness. It is detailed, source-cited, and
it distinguishes statute from agency guidance more carefully than the drafts did.
It is **not** the signature the register was built to hold, and nothing in this
document pretends otherwise.

---

## 2. The headline: this closes one rule, not ten

The dispositions are:

| Disposition | Count | What it means here |
| --- | --- | --- |
| Approve | **1** | `OK-TITLE-ETBS-001` |
| Approve with change | **8** | |
| Reject | **1** | `OK-TITLE-TYPE-001` |

**Under this repository's own approval rule, "approve with change" is not an
approval.** From [`docs/15` §8](15-counsel-engagement-brief.md):

> A rule approved with a change comes back as a **new draft** for review, not as
> an edit to the existing one.

`compliance.regulatory_rule_version` is append-only; the drafted versions cannot
be amended in place. So the eight changed rules each need a **new drafted
version** encoding the reviewer's change, and then a second pass to approve it.

That is the single most important thing in this review, because it is the
opposite of how it reads at a glance. **Nine of the ten drafted versions cannot
be approved as they stand.** One can.

### The one that can be approved now

`OK-TITLE-ETBS-001` v0.1.0 — a notarised Electronic Title Bill of Sale replaces
the physical title where a vehicle is electronically titled. Approved outright,
with an implementation note that it must be **scoped to vehicles that already
carry an electronic title** and not applied to MCO transactions or paper titles.
Worth checking the drafted condition already does that before recording it.

### The one that was rejected

`OK-TITLE-TYPE-001` v0.2.0 — the rule refuses an `UNKNOWN` title type before
contracting. The reviewer could not substantiate that as a Service Oklahoma
requirement and recommends a data-quality warning instead of a hard refusal.

**This rejection is a good outcome, not a setback.** It is precisely the class of
error the review existed to catch: a drafter turning an operational prudence into
a statutory block. The replacement is a warning plus a "obtain a VIR where title
status is uncertain" prompt.

---

## 3. Two places the review understates what we already hold

Both are checkable against this repository's own archived primary text, and both
would otherwise leave an item parked that does not need to be.

### 3.1 The rounding rule is cited, and it is in our archive

The tax reviewer put nearest-dollar rounding on **HOLD**:

> I would not independently approve the phrase "rounded to the nearest dollar" as
> a statutory requirement without identifying the specific statutory rounding
> provision applicable to this calculation.

It is **68 O.S. § 2103(A)(3)**, and our archived copy of the section carries it
verbatim at `db/sources/us-ok/ok-68-os-2103-excise-tax.txt`:

> In computing the motor vehicle excise tax, the amount collected shall be
> rounded to the nearest dollar.

It sits in the same paragraph as the due-date and delinquency provisions, which
is probably why it was not found while reading the rate paragraph. `V0016`'s
`taxRounding: dollars` came from that sentence, not from a convention.

**The HOLD can be cleared by pointing at the provision.** The reviewer's second
point — *at what stage* rounding applies — remains a fair question and is not
answered by the sentence.

### 3.2 HB 1183 is already the basis of the drafted row

The tax review opens by saying HB 1183 "must be incorporated into this review"
because it changed § 2104 effective 2026-07-01. Our archived § 2104 **is the
amended text.** Its own historical note ends:

> Amended by Laws 2025, HB 1183, c. 252, § 1, eff. July 1, 2026.

and the body reads "shall be the actual sales price of such a vehicle" with no
20%-of-average-retail restriction. `V0016`'s `taxBasis: actual_sales_price` came
from that text.

So the drafted row is **not** behind the law. What is true — and worth fixing —
is that we cited the section without naming the act that produced it, and without
recording the 2026-07-01 boundary. The reviewer is right that the boundary
matters: a deal dated before 1 July 2026 is valued under the old method, and
nothing in the rule set says so.

---

## 4. One place the review appears to be wrong, and it matters for this product

The tax review states a classification rule:

> A vehicle sold by a dealer for the first time is treated as **new** for
> excise-tax rate purposes, regardless of model year. A subsequent resale is
> generally treated as used. See Oklahoma Administrative Code 710:60-7-2.

**68 O.S. § 2103(E)**, in our archive, says something different for exactly the
dealers this product serves:

> Despite any other definitions of the terms "new vehicle" and "used vehicle" …
> the term "new vehicle" as used in this section shall also include any vehicle
> of the latest manufactured model which is owned or acquired by a **licensed
> used motor vehicle dealer** which has not previously been registered in this
> state … **However, upon the sale or transfer by a licensed used motor vehicle
> dealer** located in this state of any such vehicle which is the latest
> manufactured model, **the vehicle shall be considered a used vehicle for
> purposes of determining excise tax.**

The statute expressly flips it back on sale. A latest-model, never-registered
vehicle **sold by a licensed used dealer** is a *used* vehicle for excise.

### Why it is not academic

| Basis | Formula at \$20,000 | Tax |
| --- | --- | --- |
| New | 3.25% × 20,000 | **\$650** |
| Used | 20 + 3.25% × 18,500 | **\$621.25 → \$621** |

Applying the "first dealer sale is new" rule to a licensed used dealer
**over-collects \$28.75 on every such deal** — a constant, not a percentage,
because the two formulas differ by exactly `48.75 − 20`.

An administrative rule cannot override the statute it implements, and § 2103(E)
addresses this case by name. **This should go back to the reviewer** rather than
be settled here, but the drafted row's used-vehicle basis looks right for this
product's market, and the owner's §3.3 disposition — "this app is mostly for used
cars which will be subject to used car tax rules" — has statutory support beyond
the market argument.

---

## 5. What the review opens that we did not know was open

These are **new** — not register items that were waiting, but work nobody had
identified. This is the review's largest contribution.

### 5.1 A second tax exists, and the engine has no concept of it

> Oklahoma imposes a separate **1.25% state motor vehicle sales tax** in addition
> to the motor vehicle excise tax. … MV Sales Tax is to be assessed in addition
> to the existing Excise Tax assessment.

Cited to 68 O.S. § 1355(2), § 2106, and OAC 710:65-19-215.

`sales.rule_set` holds one rate structure. `TaxRuleSet` has `StateRate`,
`LocalRate` and now `Bands` — **there is no second tax type.** A deal priced
today, even with everything approved, would under-collect by 1.25% of the sale
price. On a \$20,000 vehicle that is **\$250**, which is a fifth as large again
as the entire excise tax.

This is a schema and engine change, not a configuration change.

### 5.2 Trade-in is not one policy — it is two, with opposite answers

| Tax | Trade-in |
| --- | --- |
| Excise (3.25% / banded) | **No** reduction |
| MV sales tax (1.25%) | **Credit allowed** for qualifying dealer transactions, from 2023-11-01 (SB 984) |

Our register carries `tradeInCreditPolicy` as a **single field**. It cannot be
one field. This also means the two taxes need independent taxable bases, which is
the reviewer's own first insistence.

Note one thing about the evidence: the excise answer rests on a Service Oklahoma
bulletin, not on statutory text. The statute's "before any discounts or credits
are given for a trade-in" appears in § 2103(A)(1) in the **off-road 4.5%**
sentence — which is exactly the caution our register item raised ("an exclusion in
one rate is not a rule about the others"). The register item was right to ask;
the answer comes from agency guidance, and should be recorded as such.

### 5.3 Local tax is excluded by statute, not merely absent

68 O.S. § 2106 and § 1355(2) expressly provide that motor vehicle sales are **not
subject** to city or county sales and use taxes. `localRateSource` therefore has
an answer — "none applies" — and destination-versus-origin sourcing is moot.

That is a stronger answer than "we found no rate", and it should be recorded with
the citation so nobody re-opens it.

### 5.4 Temporary-tag duration is date-sensitive, and our rules are not

The reviewer's transition table:

| Sale date | Qualifying fleet | Non-qualifying fleet | Other dealer sales |
| --- | --- | --- | --- |
| 2026-11-01 → 2026-12-31 | 90 days | 10 days | **10 days** |
| 2027-01-01 onward | 90 days | 60-day general dealer process | 60 days |

Two consequences for the drafts:

- **`OK-TEMP-TAG-001` is not a universal ten-day rule.** It needs date, sale
  type, fleet eligibility and out-of-state-registration dimensions.
- **`OK-TEMP-TAG-DEALER-60-001` must not exclude commercial fleet vehicles
  outright.** There *is* a fallback, which answers the register's interpretation
  question 5 — the drafted exclusion is wrong.

### 5.5 Tribal plates must be modelled, not omitted

| Plate | Treatment |
| --- | --- |
| Oklahoma metal plate | Transfer permitted |
| Chickasaw Nation | Transfer permitted |
| Choctaw Nation | Transfer permitted |
| **Any other tribal nation** | **Cannot be transferred; a new Oklahoma plate is required** |

`OK-PLATE-TRANSFER-001`'s own draft note already admitted this was unmodelled.
The review confirms it must not be: a generic "all tribal plates transfer" rule is
wrong for every nation except two.

### 5.6 Fees now have figures, and they are not in any rule set

\$11 standard title (47 O.S. § 1105(H) — and the reviewer flags that § 2106's
older \$1 reference is **not** the current amount), \$17 transfer, \$1.50
insurance, \$4 VIN inspection, plus full registration schedules by vehicle class
and registration year (\$96 down to \$26 for passenger; \$99 down to \$29 for
motorcycles).

None of these is in `sales.rule_set`. All of them appear on a deal.

---

## 6. What is still open after this review

The review does not close everything, and says so.

| Item | Status | Why |
| --- | --- | --- |
| **Plate transfer from 2027-01-01** | **Open** | 47 O.S. § 1112.2 subdivisions (2)(a) and (3) "appear to describe different worlds". Service Oklahoma's announcement adopts one operational reading, but *"the agency's operational announcement should not be treated as an amendment to the statute"* |
| **Wholesale applicability** | **Open** | No express exemption in the guidance, but dealer-to-dealer inventory transfers are not addressed. Recommends a separate applicability status pending confirmation |
| Dealer sales 2026-11-01 → 12-31 | **Resolved operationally** | The ten-day process continues. Resolved by agency bulletin, not statute |
| Rounding stage | **Open** | The provision exists (§3.1); *when* it applies in the calculation does not follow from it |
| Documentation fee, sales-tax treatment | **Open** | The excise exclusion does not establish a sales-tax exclusion |
| Special vehicle classifications | **Open** | Off-road 4.5% with a \$5 minimum, heavy commercial, special mobilized machinery. § 2103 is longer than two formulas |
| VIN inspection exclusions | **Open** | Reviewer gives the better grammatical reading of § 1105(L) but explicitly wants confirmation before a rule auto-bypasses inspections |

The first of these is the one the reviewer calls *"the most significant
unresolved issue"*, and it is unchanged from before the review.

---

## 7. Sources that must be archived before any of this becomes a rule

The review cites materials this repository does not hold. **A rule may not be
drafted from a citation in a review document** — the source itself gets archived,
hashed and cited, the same as the existing eight.

- Service Oklahoma bulletin, 2026-10-30 — the HB 3982 transition and the January
  2027 procedure
- Service Oklahoma bulletin, 2026-06-30 — actual sales price, rebates, trade-ins,
  installed accessories, documentary fees
- Service Oklahoma Motor License Agent Manual 2025 — excise and MV sales tax
- 68 O.S. § 2106 and § 1355 — the 1.25% tax and the local-tax exclusion
- 47 O.S. § 1105 — title fee and the VIN-inspection exclusions
- OAC 710:60-7-2 and 710:65-19-215
- HB 1183 (2025 c. 252) and SB 984 enrolled text
- Service Oklahoma *Ready, Set, Tag* — the tribal plate distinction

Several citations in the review point to Justia, Westlaw or a legislative PDF
rather than to OSCN; **custody and canonical text both matter**, and
`db/sources/us-ok/README.md` already distinguishes them.

---

## 8. The owner's dispositions, recorded

| § | Decision | Status |
| --- | --- | --- |
| 3.1 | Attorney and CPA act as advisors, as needed | Recorded |
| 3.2 | **Express permission to fix** the `mautodesk_app` platform-scope audit chain, best practices | **Done** — `V0018`, with a correction: see below |
| 3.3 | Used-vehicle rules are the product's basis | Recorded — and see §4, which gives it statutory support |
| 3.4 | Produce a PR review pack | **Done** — [`docs/20`](20-merged-pr-review-pack.md) |
| 3.5 | `RISK-SEC-001` shelved, **documented as a blocker**, not to go unfixed | Recorded — blocker before enterprise scale and sale |
| 3.6 | `F-8` accepted; stricter limits on write-heavy and paid-API endpoints; a startup guard | Recorded — **mandatory blocker before horizontal scaling** |
| 3.7 | `F-11` archived | Closed |
| 3.8 / §4 | Federal compliance shelved, **marked a future blocker** | Recorded |
| §5 | Everything in "not a blocker" is to be built | Recorded as the build backlog |

**On 3.2, one correction to what we told you.** `docs/17` §5 said a
platform-scope event written by `mautodesk_app` "also gets `prev_hash = NULL`".
Reading the policy rather than the note: it does not. The policy is `FOR ALL`,
so its `WITH CHECK` governs INSERT, and `null = app.current_tenant_id()` is NULL
rather than true — **the insert is refused outright.** `mautodesk_app` cannot
write a platform-scope audit event at all. The defect was preventive, not live:
the trap waiting for whoever first granted that write and forgot the matching
read. `V0018` removes the trap rather than patching a role, and it also fixes
the same defect's other half — `verify_chain()` used to return zero rows, and so
report **healthy**, when run by a role that could see none of the partition. It
now raises instead, but only when it sees nothing *and* RLS is being applied to
the caller: an empty partition and a hidden one are different facts, and only
one of them is a reason to refuse. A version that threw for every tenant with no
events yet would be a scheduled monitor that cries wolf until someone turns it
off, which is a slower route to the same unverified ledger.

§3.6 is the one with real content rather than a deferral: in-memory rate limits
multiply by the replica count and reset on restart, which in this product exposes
inventory and VIN scraping, metered third-party lookups, and lead-form spam. The
owner's proposed startup guard — refuse to boot where `production` and
`INSTANCE_COUNT > 1` and an in-memory store coincide — is the right shape,
because it converts a silent degradation into a loud failure.

---

## 9. What was deliberately not done

- **No rule version was approved and no disposition was written to the register.**
  A disposition can only be recorded by `rulekeeper` against a live database, and
  nothing in a migration, seed or test may resolve a `pending_approval` item. The
  dispositions above are a record of what a human decided, not a database state.
- **No tax figure from this review was put into a rule set.** Not the 1.25%, not
  the \$11 title fee, not the registration schedules. They are cited in a review
  document, and a rule takes its number from an archived primary source.
- **No drafted rule version was edited.** Eight need new versions; writing them is
  a drafting job that should follow the sources landing in §7.

## 10. Where this leaves the gate

Before: ten drafted rule versions, none approved.
After: **one approvable, one correctly rejected, eight needing redrafting**, a
second tax nobody had modelled, and two statutory questions still open.

That is progress, and it is not the unblocking it might look like. The honest
summary is that the review **moved the work from "waiting on a person" to
"waiting on drafting"** — which is the better of the two places for it to be,
because drafting is something this project can do.
