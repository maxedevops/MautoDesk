# Owner-supplied summary: how Oklahoma motor vehicle tax is charged

**sha256 of this file's archived text, before this line was added:** `a2e7a74a75d03605d74ea9dcbff5c0650c1b1b6808ae338bc5d3884ce487a5ac`

**Provenance.** Pasted into a Claude Code session by the product owner on
2026-12-05, framed as "here is how the Oklahoma Excise Tax is implemented".
The text carries no attribution and its inline citation markers have been
stripped (the residual runs of whitespace are where they were). It reads as a
dealer-facing or consumer-facing explainer, possibly machine-generated.

**Standing.** Research only. Under `CLAUDE.md` and the DealerOS prompt, an
unattributed summary **must never become the authoritative source for a
production rule**, regardless of how plausible or how internally consistent it
is. Not one figure below has been written into `sales.rule_set` on the strength
of this document. It is archived because it is useful — it names three things
nobody had identified — and because research that drove a decision belongs in
the repository next to the decision.

What it is good for: telling us what to go and read. See
`docs/22-two-taxes-and-what-this-summary-settles.md` for the reconciliation
against what is actually archived, and `docs/21` §7 for the primary sources
still to be obtained.

---

## Archived text, verbatim

> Oklahoma charges two separate state taxes when you title and register a motor
> vehicle: Motor Vehicle Excise Tax (3.25%) and Motor Vehicle Sales Tax (1.25%).
> Together, they form a combined 4.5% state tax rate, with no local city or
> county taxes added. Because the Excise Tax and Sales Tax treat trade-ins and
> used vehicles differently, they must be calculated separately before adding
> them together.
>
> ### 1. How the Taxable Value is Determined
>
> Purchase Price vs. Market Value: Tax is based on the actual purchase price
> (after manufacturer rebates and dealer discounts). However, if the reported
> price is more than 20% below the vehicle's standard market value (NADA/J.D.
> Power average retail), Service Oklahoma will assess the tax using a value
> within that 20% range unless you have an official appraisal or proof of
> damage.
>
> The Trade-In Rule: A trade-in allowance reduces the taxable amount for the
> 1.25% Sales Tax, but it does not reduce the taxable amount for the 3.25%
> Excise Tax.
>
> ### 2. Tax Rates: New vs. Used Vehicles
>
> | Vehicle Type | Motor Vehicle Excise Tax | Motor Vehicle Sales Tax |
> | --- | --- | --- |
> | New Vehicle | 3.25% of the full purchase price | 1.25% of (Purchase Price minus Trade-In) |
> | Used Vehicle | $20.00 on the first $1,500 of value, plus 3.25% on the remainder | 1.25% of (Purchase Price minus Trade-In) |
>
> (Note: A vehicle is considered "used" for excise tax purposes if it has been
> previously registered in Oklahoma with excise tax paid, or previously
> registered in another state and is not the latest manufactured model year.)
>
> ### 3. Step-by-Step Examples
>
> **Example A: Buying a New Vehicle with a Trade-In.** Suppose you buy a new car
> with an agreed purchase price of $35,000 (after dealer discounts/rebates) and
> you trade in a vehicle worth $10,000.
>
> - Calculate Excise Tax (3.25% on full purchase price): $35,000 × 0.0325 = $1,137.50
> - Calculate Sales Tax (1.25% after subtracting trade-in): ($35,000 − $10,000) = $25,000 taxable base; $25,000 × 0.0125 = $312.50
> - Total Vehicle Tax Due: $1,137.50 + $312.50 = **$1,450.00**
>
> **Example B: Buying a Used Vehicle (Private Sale or Dealership, No Trade-In).**
> Suppose you buy a used car for $20,000 with no trade-in.
>
> - Calculate Excise Tax ($20 on first $1,500 + 3.25% on remainder): First $1,500 = $20.00; remaining value $20,000 − $1,500 = $18,500; tax on remainder $18,500 × 0.0325 = $601.25; total excise $20.00 + $601.25 = $621.25
> - Calculate Sales Tax (1.25% on full $20,000): $20,000 × 0.0125 = $250.00
> - Total Vehicle Tax Due: $621.25 + $250.00 = **$871.25**
>
> ### 4. Common Exemptions & Deadlines
>
> Registration Deadline: You have 2 months (60 days) from the purchase/notary
> date to title, tag, and pay taxes on standard passenger vehicles, motorcycles,
> RVs, and trailers before daily late penalties accrue (commercial and other
> non-exempt vehicles have 30 days).
>
> Major Excise Tax Exemptions:
>
> - Immediate Family Gifts: Transfers without payment between spouses, or between parent and child (requires a signed Family Affidavit, Form 794).
> - New Residents: Vehicles brought into Oklahoma by someone moving from another state, provided the vehicle was owned and registered in that prior state for at least 60 days.
> - 100% Disabled Veterans: Honorably discharged veterans with a 100% service-connected disability rating (enrolled in the Oklahoma Veterans Registry) are exempt from excise tax on one vehicle every 3 years.
> - Inheritance: Vehicles acquired directly through inheritance.
