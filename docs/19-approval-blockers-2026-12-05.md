# Blockers awaiting a human

> **Superseded in part, the same day.** A legal and tax review came back on
> 2026-12-05 and the owner recorded dispositions on all eight §3 items. Read
> [`docs/21`](21-review-disposition-2026-12-05.md) with this document: it closes
> one rule version, rejects one, sends eight back for redrafting, and opens work
> — a second tax, a split trade-in policy — that is not listed below. The §1 and
> §2 counts here are the state *before* that review.

**Compiled 2026-12-05 against `main` at `6c3902d`.** Every item below needs a
person to approve, verify or decide it. None of them is waiting on code.

This is a **point-in-time reading** of a live register. The authoritative list is
`compliance.pending_approval`, seeded by
[`V0017`](../db/migrations/V0017__approval_register.sql) and read with:

```bash
RULEKEEPER_CONNECTION='...' dotnet run \
  --project backend/src/Modules/Compliance/MautoDesk.Compliance.RuleKeeper \
  -- --register --for attorney
```

If this document and the register disagree, the register is right.

---

## Why this matters more than it looks

**The system computes no deal today, and that is deliberate.** Every seeded rule
set is unapproved, so the deal engine refuses to price anything and the
regulatory engine reports GREEN meaning *"nothing is approved"* rather than
*"this deal is lawful"*. Nothing in the list below is a nice-to-have: until the
first rule version carries an `approved_at`, the product cannot do the thing it
exists to do.

Approval is **append-only**. `sales.rule_set` and
`compliance.regulatory_rule_version` cannot be edited; an approval is a new
version row written by the `rulekeeper` or `taxkeeper` CLI, and nothing else in
the system can write one. A disposition recorded in the register is a record of
*who is waiting on what* — it never activates a rule by itself.

### The count

| Who | Items | Blocks |
| --- | --- | --- |
| An Oklahoma-licensed attorney | **20** | Phases 7, 9 and 10; every compliance verdict |
| A CPA or Oklahoma tax counsel | **10** | Every computed deal, because tax is in the total |
| The product owner | **8** | Go-live, a security review, and two latent defects |
| Nobody engaged yet | **1 body of work** | Lawful operation in any state, not just Oklahoma |

The first two groups are **30 register rows**. The third and fourth are not on
the register, because no outside professional can settle them.

---

## 1. An Oklahoma-licensed attorney — 20 items

The engagement brief is [`docs/15`](15-counsel-engagement-brief.md); the reading
pack is [`docs/13`](13-oklahoma-counsel-review.md). The first review came back
**conditional with nothing approved** — see
[`docs/14`](14-oklahoma-review-disposition-2026-11-13.md).

### 1a. Ten drafted rule versions — approve, approve with a stated change, or reject

Each needs a disposition, a written note long enough to be a review (the tool
refuses a note under forty characters), and the reviewer's name as it should
appear in `approved_by`. **A rule approved with a change comes back as a new
draft, not an edit** — that is the mechanism, not an inconvenience.

| Rule | Version | What it says | Source |
| --- | --- | --- | --- |
| `OK-PREREG-001` | 0.2.0-draft | Pre-registration must be submitted within two business days of sale | Dealer FAQ |
| `OK-TEMP-TAG-001` | 0.2.0-draft | A buyer not transferring an existing plate needs a ten-day temporary paper tag | Dealer FAQ |
| `OK-PLATE-TRANSFER-001` | 0.2.0-draft | A transferred plate must be affixed and its details submitted (drafted as a **warning**) | Dealer FAQ |
| `OK-TITLE-TYPE-001` | 0.2.0-draft | The title type must be established before contracting; refuses UNKNOWN | Electronic Titles |
| `OK-TITLE-ETBS-001` | 0.1.0-draft | Transferring an electronically titled vehicle needs a notarised Electronic Title Bill of Sale | Electronic Titles |
| `OK-TITLE-VIN-INSPECTION-001` | 0.1.0-draft | An out-of-state title requires a completed VIN inspection | Title transactions |
| `OK-TEMP-TAG-FLEET-001` | 0.1.0-draft | Ninety-day commercial fleet temporary plate | HB 3982, eff. 2026-11-01 |
| `OK-TEMP-TAG-DEALER-60-001` | 0.1.0-draft | Sixty-day dealer-issued temporary plate | HB 3982, subpara. eff. 2027-01-01 |
| `OK-REG-DEADLINE-001` | 0.1.0-draft | Full registration within two months of purchase (drafted as a **warning**) | HB 3982, eff. 2026-11-01 |
| `OK-TITLE-VIN-INSPECTION-001` | 0.3.0-draft | Who may discharge the VIN inspection — authorised inspectors and certification | HB 3148, eff. 2026-11-01 |

Two of the ten are versions of the same rule: HB 3148 did not change the VIN
inspection requirement, it changed **who may discharge it**.

### 1b. Seven flagged readings a developer must not settle

Each is a place where the drafter took a position the text does not state. The
drafted reading is recorded so a reviewer can disagree with something specific.

1. **`OK-PREREG-001` — does pre-registration apply to a wholesale deal?** The
   source says the process "applies to all vehicles (new or used) purchased in
   the state of Oklahoma" with no wholesale carve-out. *Drafted narrow* — the
   narrowing is a reading.
2. **`OK-PLATE-TRANSFER-001` — block or warn?** The text says the dealer
   "should" rather than stating a prohibition. *Drafted as a warning.* Also:
   should members of tribal nations other than the Chickasaw and Choctaw Nations
   be modelled? They are not modelled at all.
3. **`OK-TITLE-VIN-INSPECTION-001` — stop contracting, or only the title
   request?** *Drafted to block the title request alone.*
4. **`OK-TEMP-TAG-FLEET-001` — mandatory, or an election?** *Drafted as
   mandatory.* If it is an election the purchaser may make, the severity is
   wrong and possibly the shape of the rule is too.
5. **`OK-TEMP-TAG-DEALER-60-001` — is there a fallback?** Does a commercial
   fleet vehicle that does *not* meet the attestation and fleet-number
   conditions fall back to the sixty-day dealer plate? *Drafted to exclude fleet
   vehicles entirely.*
6. **`OK-REG-DEADLINE-001` — should a dealer-facing system raise it at all?**
   The duty is the new owner's. *Drafted as a warning that surfaces without
   blocking.* A reviewer may hold it should not be raised at all.
7. **`OK-TITLE-VIN-INSPECTION-001` — where do subsection L exclusions attach?**
   It opens "Except for all-terrain vehicles, utility vehicles and motorcycles
   used exclusively for off-road use" and then excepts interstate-commerce
   commercial trucks, truck-tractors, trailers and semitrailers. *The rule reads
   all of those as outside the requirement.* The sentence is long enough that
   the attachment should be confirmed.

### 1c. Two statutory questions — no reading was drafted at all

These are not flagged readings. **Nothing was drafted**, because the enrolled
text does not resolve them and a guess would govern real deals.

1. **What does a dealer sale between 1 November and 31 December 2026 require?**
   HB 3982's definition calls the ten-day plate the plate "for private sales",
   while the sixty-day dealer plate "begins issuing" on 1 January 2027. **The
   two months in between are covered by neither reading.** That window is open
   now.
2. **Does `OK-PLATE-TRANSFER-001` have a successor at all?** From 1 January 2027
   subdivision (a) says that on a dealer sale "no license plate shall be issued
   and instead the dealer seller shall issue a sixty-day temporary license
   plate", while subdivision (3) still speaks of issuing "a temporary decal to
   the existing license plate" where a plate was transferred. The two
   subdivisions appear to describe different worlds; reconciling them is a legal
   judgement.

### 1d. One source-currency confirmation — and it recurs

**Are the archived Oklahoma sources still current?** Each carries a URL and a
recorded `sha256`, and CI re-hashes the files on every build — but that proves
only that *our copy* has not changed, never that the published text has not.
The Service Oklahoma Electronic Titles page is a living page.

Custody differs and
[`db/sources/us-ok/README.md`](../db/sources/us-ok/README.md) distinguishes it:
three documents were **transcribed and supplied by the project owner**; two
enrolled bills and two statutes were retrieved by repository tooling. This is the
one register item flagged `blocks_go_live`, and it is a standing risk rather than
a one-off task.

---

## 2. A CPA or Oklahoma tax counsel — 10 items

A different profession entirely. An attorney's rule approval does not settle any
of these, and **no secondary source may back a production rule** — not a blog, a
dealer forum, an SEO site or an AI-generated article.

### 2a. The drafted Oklahoma excise tax rule set

Drafted in [`V0016`](../db/migrations/V0016__gray_state_and_tax_bands.sql) from
archived primary text only:

> \$20 on the first \$1,500 of value, plus 3.25% of the remainder, rounded to
> the nearest dollar, on a basis of actual sales price.

From 68 O.S. § 2103 (the banded rate and dollar rounding) and § 2104 (the
basis), **and nothing else. It is not a tax opinion.**

One finding is recorded on the item itself: **the drafted row covers USED
vehicles.** The same section levies a flat 3.25% on new ones, and one
`sales.rule_set` row per jurisdiction-and-date cannot hold both. How new vehicles
are expressed is an open design question (§3.3).

### 2b. Nine tax fields no primary source has answered

Registered **one per row**, so each can be closed as its source is found rather
than the whole rule set staying open until the last one lands. Research notes are
in [`docs/16`](16-oklahoma-tax-research.md).

| Field | The question |
| --- | --- |
| `tradeInCreditPolicy` | Does a trade-in reduce the taxable amount, and is there a cap? The off-road rate is expressly levied "before any discounts or credits are given for a trade-in", but an exclusion in one rate is not a rule about the others |
| `vehicleSalesTax` | Is there a vehicle sales tax alongside the excise tax, and at what rate? |
| `localRateSource` | Does municipal or county sales tax reach a vehicle sale at all, and if so is it sourced to the destination or the origin? |
| `rebateTaxable` | Does a manufacturer rebate reduce the "actual sales price"? |
| `docFeeCap` | Is there a statutory or commission limit on a dealer documentation fee, and is the fee taxable? |
| `titleFee` | What is the title fee, and under which Title 47 provision? |
| `registrationFees` | What are the registration and tag fees, which vary by vehicle age and type? |
| `maximumTax` | Does Oklahoma cap vehicle tax at all? Probably not — but "probably not" is not a citation |
| `accessoriesTaxable` | Do dealer-added accessories form part of the actual sales price? |

**Two of these are hard blockers on their own.** `taxkeeper` refuses to approve a
rule set whose engine-read fields are `UNVERIFIED`, and `tradeInCreditPolicy` and
`localRateSource` are both engine-read. The other seven can be closed
independently.

---

## 3. The product owner — 8 decisions

These are not on the register, because no outside professional can make them.

### 3.1 Retain the two reviewers

Nothing above can start until somebody is engaged.
[`docs/15` §6](15-counsel-engagement-brief.md) says where to look, §7 suggests a
fixed fee for the first pack rather than open-ended hourly, and §9 is a first
enquiry that can be sent as written.

### 3.2 The `mautodesk_app` platform-scope audit chain — a latent defect

`audit.chain_event()` runs BEFORE INSERT **as the calling role** and reads the
previous row to compute `prev_hash`. `audit.event` is FORCE row-level security,
so a role that may INSERT but cannot SELECT **gets zero rows rather than an
error** — the row then claims to begin the chain, and `audit.verify_chain()`
reports the chain broken at every such row. An append-only ledger whose links are
quietly absent is worse than no ledger, because it still looks like evidence.

`mautodesk_rulekeeper` was given a narrow platform-scope SELECT policy, so the
approval path is safe. **`mautodesk_app` was not**, and its policy
(`tenant_id = app.current_tenant_id()`) is never true for a platform-scope row.

It is latent — nothing writes platform-scope events through the API yet — and it
is a **policy decision, not a migration**: `V0006` states that platform rows are
"deliberately NOT visible to a tenant session", and letting `mautodesk_app` read
them reverses that on purpose. The three options are in
[`docs/17` §5](17-approval-path.md). Someone should decide it rather than have the
first feature that writes such an event decide it by accident.

### 3.3 How new vehicles are expressed in a tax rule set

A second rule set, a condition on a band, or a vehicle-type dimension on the rule
set. The market is independent used-car dealers, so used-first is the right first
draft — but nobody has answered this.

### 3.4 Four merged pull requests that no human has read

`#1`, `#2`, `#4` and `#5` were green on every check and squash-merged with **CI
as the only reviewer**. That includes the migration that made `sales.rule_set`
append-only and the engine change that redefined what GREEN means. Worth a
deliberate read, or a deliberate decision not to.

### 3.5 `RISK-SEC-001` — no hardware-backed KMS · **open**

The envelope-encryption master key lives in the platform secret store because
DigitalOcean has no managed KMS. Compensating controls are real — per-record data
keys, tenant and record id bound as AAD, a rotation runbook, restricted access —
and `IDataKeyProvider` makes it a provider swap. **It is a finding to close
before a customer security review**, which makes it a blocker on an enterprise
sale rather than on the engine.

### 3.6 `F-8` — rate limiter partitions are in-process · **accepted for now**

An explicit acceptance, recorded in [`docs/09`](09-security-review.md). Worth
re-confirming at the point of a multi-instance deployment, because that is when
the acceptance stops holding.

### 3.7 `F-11` — xUnit 2.9.3 is marked deprecated · **low**

Flagged Legacy in favour of xunit.v3. No vulnerability; a maintenance decision.

### 3.8 Scope the federal work, or decide to ship without it

See §4. This is the decision that governs whether the product is licensable
outside Oklahoma — or inside it.

---

## 4. Nobody engaged yet — federal compliance

**Entirely unmodelled.** Not drafted, not registered, not flagged — absent.

- TILA / Regulation Z — finance charge, APR, the required disclosures
- Regulation B / ECOA — adverse action notices
- FTC Used Car Rule — the Buyers Guide
- FTC Holder Rule
- GLBA Safeguards — the written information security programme
- OFAC screening
- IRS Form 8300 — cash over \$10,000

For a licensable product this is **larger than the Oklahoma work**, and unlike the
Oklahoma work it is not blocked on a person who has been identified. It needs its
own engagement brief, its own reading pack and its own register items. It is also
not state-specific, so it is the one body of work that does not get cheaper per
state.

---

## 5. What is *not* a blocker

Worth stating, so this list is not read as longer than it is. None of the
following needs anybody's approval — they need time:

- The unbuilt endpoints: customers, leads, documents, signatures, uploads, jobs,
  reports — all designed in `contracts/openapi.design.yaml`
- Lender matrix and titling — schema exists, no C#
- Deal Guardian, most of the frontend, deployment, observability
- Surfacing GRAY in a UI; making idempotency keys mandatory on an endpoint;
  giving the outbox dispatcher a real consumer
- Six GitHub Actions a major or more behind — none on a deprecation clock
  ([`docs/12` §10](12-dealeros-handoff.md))

---

## 6. The shortest path to a working product

1. **Engage the attorney and the CPA.** Everything in §1 and §2 is waiting on
   this one act, and the two engagements are independent — neither needs the
   other to finish.
2. **Answer `tradeInCreditPolicy` and `localRateSource` first.** They are the two
   tax fields that block approval of the rule set; the other seven do not.
3. **Approve one rule version end to end.** It exercises `rulekeeper`, the
   append-only trigger and the audit chain on a real approval rather than a test
   one, and it is the first moment the engine stops refusing.
4. **Decide §3.2 before building anything that writes a platform-scope audit
   event**, because afterwards the chain is already broken.
5. **Scope the federal work.** It is the difference between a system that is
   correct about Oklahoma and a product that can be licensed.
