# Oklahoma motor-dealer rules: legal and regulatory review

Review date: December 5, 2026

I have treated this as a review of the proposed rule specifications against Service Oklahoma's published guidance and the enacted 2026 legislation, rather than simply checking whether each summary resembles an agency FAQ.

One important qualification: I can provide a detailed Oklahoma statutory and regulatory analysis, but I cannot represent that I am an attorney admitted to the Oklahoma Bar or create an attorney-client relationship.

## 1. Executive disposition

There are ten entries in the table, but only nine distinct rule subjects. The two VIN-inspection entries should be treated as successive versions of the same rule, not independent requirements.

| Rule | Version | Disposition |
| --- | --- | --- |
| OK-PREREG-001 | 0.2.0 | Approve with change |
| OK-TEMP-TAG-001 | 0.2.0 | Approve with change |
| OK-PLATE-TRANSFER-001 | 0.2.0 | Approve with change |
| OK-TITLE-TYPE-001 | 0.2.0 | Reject |
| OK-TITLE-ETBS-001 | 0.1.0 | Approve |
| OK-TITLE-VIN-INSPECTION-001 | 0.1.0 | Approve with change |
| OK-TEMP-TAG-FLEET-001 | 0.1.0 | Approve with change |
| OK-TEMP-TAG-DEALER-60-001 | 0.1.0 | Approve with change |
| OK-REG-DEADLINE-001 | 0.1.0 | Approve with change |
| OK-TITLE-VIN-INSPECTION-001 | 0.3.0 | Approve with change |

These dispositions distinguish three things:

- What Oklahoma law requires.
- What Service Oklahoma instructs dealers to do.
- What a dealership's software should enforce, warn about, or simply record.

Those are not interchangeable.

## 2. Individual rule assessments

### 1. OK-PREREG-001 — Pre-registration within two business days

Approve with change
Existing rule: Pre-registration must be submitted within two business days of sale.

This is supported by Service Oklahoma's dealer guidance. The agency expressly states that dealers must submit pre-registration information within two business days of the sale. Business days exclude weekends and state holidays.

https://oklahoma.gov/service/all-services/auto-vehicle/auto-dealer.html

Wholesale question

The important language is the agency's statement:

> The process applies to all vehicles (new or used) purchased in the state of Oklahoma.

The published guidance does not provide an express wholesale-deal exemption.

I would therefore not implement a blanket wholesale exemption based on an assumption that the wholesale transaction is outside the process.

However, the guidance does not expressly explain how dealer-to-dealer inventory transfers should be handled, particularly where there is no retail purchaser or ordinary consumer registration transaction.

Recommended change:

- Retain the two-business-day requirement for transactions within the agency's stated scope.
- Do not create an automatic wholesale exemption.
- Distinguish a dealer-to-dealer inventory transfer from a completed retail sale.
- Flag wholesale transactions for a separate applicability determination rather than automatically treating them as ordinary retail transactions.

The current wording is too broad if the software interprets every inventory acquisition as an ordinary consumer sale.

### 2. OK-TEMP-TAG-001 — Ten-day temporary paper tag

Approve with change
Existing rule: A buyer not transferring an existing plate needs a ten-day temporary paper tag.

This accurately reflects the existing process, but it is now subject to the HB 3982 transition.

Service Oklahoma's October 30, 2026 announcement establishes:

- November 1–December 31, 2026: the ten-day paper tag remains applicable to ordinary dealer purchases.
- November 1, 2026 onward: qualifying out-of-state commercial fleet vehicles receive a 90-day tag.
- January 1, 2027 onward: dealer purchases generally move to 60-day paper tags.

https://content.govdelivery.com/accounts/OKSERVICE/bulletins/4308675?

Recommended change:

Make the duration conditional on:

- Date of sale.
- Dealer versus private sale.
- Commercial fleet eligibility.
- Whether the vehicle is to be registered out of state.

The existing rule should not remain a universal ten-day rule.

### 3. OK-PLATE-TRANSFER-001 — Existing plate transferred

Approve with change
Existing rule: A transferred plate must be affixed and its details submitted, drafted as a warning.

The warning treatment is defensible for the current process.

Service Oklahoma's dealer instructions say the dealer should ensure the existing metal plate is affixed to the newly purchased vehicle. The customer must subsequently affix the pre-registration decals within ten days.

The word should matters. The agency's published instruction is not itself equivalent to an express statutory prohibition on completing the sale.

I would not make failure to affix the plate a contracting block based solely on that wording.

Tribal plate treatment

There is an important omission in the proposed model.

Service Oklahoma expressly distinguishes:

- Chickasaw Nation and Choctaw Nation plates: existing plates can be transferred during pre-registration.
- Other tribal nations: existing tribal plates cannot be transferred through this process; the customer must obtain a new Oklahoma plate during pre-registration.

The agency nevertheless requires pre-registration even where the purchaser intends to register through their tribe.

Recommended change:

Model the tribal distinction explicitly.

Do not create a generic rule that allows every tribal plate to be transferred.

Also, do not make this a hard transaction block simply because the transferred plate has not yet been physically affixed. The rule should distinguish dealer instructions from the buyer's subsequent obligations.

There is a further complication effective January 1, 2027, discussed in section 4 below.

### 4. OK-TITLE-TYPE-001 — Title type established before contracting

Reject
Existing rule: The title type must be established before contracting; refuses UNKNOWN.

I cannot substantiate this as a Service Oklahoma requirement.

Service Oklahoma does say that a Vehicle Information Request (VIR) identifies the type of title issued, and that both free and paid versions provide this information. It also explains that dealers normally receive paper titles unless they elect electronic titles.

But those statements do not establish that:

1. The title type must be conclusively determined before contracting.
2. A transaction involving an unknown title type is prohibited.
3. Service Oklahoma requires a dealership to refuse to proceed.

Recommended replacement:

Use a data-quality or operational warning:

- Obtain a VIR where title status is uncertain.
- Identify whether the ownership document is a paper title, electronic title, or MCO.
- Require the appropriate ownership documentation before the relevant title transaction.

I would reject the proposed hard refusal of `UNKNOWN` unless a separate statutory, contractual, or documented dealership policy justifies it.

### 5. OK-TITLE-ETBS-001 — Notarized Electronic Title Bill of Sale

Approve
This is correct.

Service Oklahoma states that where an electronically titled vehicle is sold, the Electronic Title Bill of Sale replaces the physical title as the ownership-transfer document.

It also expressly answers that the document must be notarized.

The agency's guidance is particularly clear:

- The seller completes the Electronic Title Bill of Sale.
- The buyer receives it instead of a paper title.
- The document is notarized.
- The buyer uses it in the subsequent title and registration transaction.

Implementation recommendation: Keep the requirement, but scope it to vehicles with an existing electronic title. Do not apply it indiscriminately to MCO transactions or vehicles with valid paper titles.

### 6. OK-TITLE-VIN-INSPECTION-001 v0.1.0 — Out-of-state title VIN inspection

Approve with change
Service Oklahoma states that VIN inspections are required for out-of-state vehicle titles.

Its electronic-title guidance also says inspections should be performed before submission of the dealer's slip-in title request. An incomplete inspection causes the request to be placed on hold.

This supports the proposed distinction between blocking the title request and blocking the underlying sale contract.

Recommended change:

The rule should:

- Require a completed VIN inspection before the relevant title request can proceed.
- Not prevent contract execution solely because the inspection has not yet occurred.
- Include statutory exclusions.
- Recognize the expanded inspector authorization effective November 1, 2026.

There is an important distinction between an inspection being legally required and a particular person being authorized to perform it.

### 7. OK-TEMP-TAG-FLEET-001 — Ninety-day commercial fleet tag

Approve with change
HB 3982 became effective November 1, 2026 for the commercial fleet provision.

Service Oklahoma's October 30 announcement explains that the 90-day tag is available when:

1. The commercial vehicle will be registered outside Oklahoma.
2. The purchaser attests to that intended out-of-state registration.
3. The purchaser provides a valid manufacturer fleet number.

If the conditions are not met, the agency says the dealer issues a ten-day paper tag during the November–December transition period.

Is the 90-day tag mandatory or elective?

The statutory mechanism is conditional: the purchaser's attestation and manufacturer fleet number establish eligibility.

This is not an unrestricted dealer option to give any commercial buyer a 90-day tag.

Nor should the system assume that every commercial fleet vehicle automatically qualifies.

I would model the qualifying conditions as mandatory eligibility conditions, with the purchaser's attestation as a required input.

Recommended change:

The rule should be conditional rather than universally mandatory.

It should also record the evidence supporting eligibility.

### 8. OK-TEMP-TAG-DEALER-60-001 — Sixty-day dealer-issued tag

Approve with change
The January 1, 2027 effective date is correct.

Service Oklahoma says that, from that date, dealers will issue 60-day temporary paper tags for dealer purchases generally. This includes customers who intend to transfer an existing metal plate.

Is there a fleet fallback?

Yes.

The agency expressly says that commercial fleet vehicles that do not meet the 90-day eligibility requirements receive a ten-day tag until January 1, 2027.

From January 1, 2027, the general 60-day dealer-tag process applies.

The rule should not exclude every commercial fleet vehicle from the 60-day provision merely because a separate 90-day category exists.

Recommended change:

Model the rules as:

- Eligible out-of-state commercial fleet: 90-day tag.
- Nonqualifying commercial fleet: ten-day tag during November and December 2026.
- From January 1, 2027: 60-day dealer tag under the general dealer-sale provision, subject to the statutory commercial-fleet exception and any applicable in-transit provisions.

The fleet rule and the general dealer rule need to be coordinated, not implemented as mutually exclusive categories without a fallback.

### 9. OK-REG-DEADLINE-001 — Full registration within two months

Approve with change
The two-month period is supported by Oklahoma's registration framework.

The important distinction is who has the obligation.

The statutory language places the responsibility on the new owner to apply for registration within two months and pay the applicable taxes and fees.

https://govt.westlaw.com/okleg/Document/I96241F40489611F18DD5FDA11351CDBF?contextData=%28sc.Default%29&originationContext=documenttoc&transitionType=CategoryPageItem&viewType=FullText

Service Oklahoma likewise explains that customers have two months from purchase to complete registration.

Should a dealer-facing system raise this warning?

My recommendation is yes, but only as a customer-facing or informational reminder.

The dealer is not the person responsible for completing the buyer's full registration.

I would not:

- Block the dealership's sale.
- Treat the dealer as legally responsible for the customer's failure.
- Generate a dealer compliance violation merely because the customer has not registered.

A reminder to explain the deadline to the purchaser is reasonable.

If the software is intended strictly to enforce dealer obligations, however, this rule should not be included as a dealer compliance rule. It should instead be classified as a purchaser-obligation notification.

### 10. OK-TITLE-VIN-INSPECTION-001 v0.3.0 — Who may perform the VIN inspection

Approve with change
HB 3148 took effect November 1, 2026.

It expands the people authorized to conduct VIN inspections. Service Oklahoma confirms that authorized employees of the following organizations may perform them:

- Licensed motor vehicle dealerships.
- Salvage companies and salvage pools.
- Auction houses.
- Automotive dismantlers and parts recyclers.

The dealership must designate at least one authorized inspector and submit the authorization information to Service Oklahoma.

The inspection must use the prescribed inspection form.
https://content.govdelivery.com/accounts/OKSERVICE/bulletins/42fd57e?

Is dealer participation mandatory?

No. Service Oklahoma expressly describes participation as optional.

Dealers may continue to use licensed operators.

Recommended change:

Approve the new version, but distinguish:

- The legal requirement to have an inspection.
- The authorization to conduct that inspection.
- The dealership's election to perform inspections internally.
- The prescribed documentation and submission requirements.

HB 3148 changes who may discharge the inspection requirement. It does not make dealer-performed inspections compulsory.

## 3. The seven outstanding questions

The following are my conclusions on the specific interpretive questions, including where the proposed implementation should be changed.

### Question 1 — Does pre-registration apply to wholesale deals?

Conclusion: No express wholesale exemption appears in Service Oklahoma's published guidance. But the application to dealer-to-dealer inventory transfers needs clarification.

Service Oklahoma's guidance is deliberately broad. It says that pre-registration applies to all vehicles purchased in Oklahoma, regardless of whether they will ultimately be registered in Oklahoma, another state, or with a tribe.

That is not the same as saying that every transfer of ownership between licensed dealers must be processed as an ordinary retail pre-registration.

My recommendation:

- Do not invent a wholesale exemption.
- Do not automatically classify dealer inventory acquisitions as retail sales.
- Create a separate wholesale applicability status pending confirmation from Service Oklahoma.

The appropriate question to the agency is whether a dealer-to-dealer wholesale transfer constitutes a pre-registration-triggering purchase under the applicable provisions.

### Question 2 — Plate transfer: block or warn, and what about tribal nations?

Conclusion: Warning for the existing physical-affixing instruction; model tribal plate eligibility separately.

The agency uses the language that the dealer should ensure the plate is affixed.

That supports a warning rather than a transaction-blocking rule.

However, the tribal treatment must not be omitted:

| Customer's plate | Treatment |
| --- | --- |
| Existing Oklahoma metal plate | Transfer permitted, subject to applicable rules |
| Chickasaw Nation plate | Transfer permitted under Service Oklahoma guidance |
| Choctaw Nation plate | Transfer permitted under Service Oklahoma guidance |
| Other tribal nation plate | Cannot be transferred through the stated process; new Oklahoma plate required |

This distinction is expressly addressed in Service Oklahoma's Ready, Set, Tag guidance.

Welcome to Oklahoma's Official Web Site

+1

There is a major change on January 1, 2027, which I address separately below.

### Question 3 — Does an incomplete VIN inspection stop contracting?

Conclusion: No. It should stop the affected title request, not the contract.

Service Oklahoma's electronic-title guidance specifically says that an incomplete inspection causes a dealer slip-in title request to be held.

It does not say that a dealer cannot enter into a purchase contract before the inspection is completed.

The correct system behavior is:

- Contracting: no automatic block.
- Title request: hold until inspection is complete.
- Inspection: must be performed by a legally authorized person.
- Documentation: must be uploaded or otherwise submitted as required.


### Question 4 — Is the 90-day commercial fleet tag mandatory?

Conclusion: It is conditional, not a universal commercial-fleet requirement.

The customer must satisfy the statutory eligibility conditions.

Service Oklahoma's published interpretation requires both the out-of-state registration attestation and manufacturer fleet number.

Where those conditions are not met, the agency specifies the ten-day fallback during November and December 2026.

I would not characterize this as a dealer's unrestricted election.

The purchaser's eligibility and attestation should drive the outcome.

### Question 5 — Does an ineligible fleet vehicle fall back to the 60-day tag?

Conclusion: Yes, from January 1, 2027, under the general dealer-sale process.

The transition is:

| Sale date | Qualifying fleet | Nonqualifying fleet |
| --- | --- | --- |
| Nov. 1–Dec. 31, 2026 | 90 days | 10 days |
| Jan. 1, 2027 onward | 90 days if eligible | General 60-day dealer process |

Service Oklahoma's October 30 announcement expressly describes the transition.

GovDelivery

+1

The 60-day rule should not exclude commercial vehicles merely because the separate 90-day category exists.

### Question 6 — Should the two-month registration deadline appear in dealer software?

Conclusion: It may appear as an informational warning, but should not be treated as a dealer compliance obligation.

The statutory obligation belongs to the new owner.

A dealer system can reasonably remind the customer that registration must be completed within two months.

However, the system should not:

- Block a sale.
- Record dealer noncompliance when the customer fails to register.
- Attribute the purchaser's statutory obligation to the dealership.

I would classify this as a purchaser deadline, not a dealer rule.

### Question 7 — Where do subsection L's exclusions attach?

Conclusion: The better grammatical reading is that both categories are excluded from the VIN inspection requirement.

The provision reads, in substance:

- Except for ATVs, utility vehicles, and motorcycles used exclusively off-road;
- No title for an out-of-state vehicle shall be issued without inspection;
- Except for specified commercial trucks, truck-tractors, trailers and semitrailers engaged in interstate commerce.

The two uses of the exception language qualify the general inspection requirement.

The better reading is that the following vehicles are outside the subsection's inspection requirement:

1. All-terrain vehicles.
2. Utility vehicles.
3. Motorcycles used exclusively for off-road use.
4. Qualifying commercial trucks and truck-tractors engaged in interstate commerce.
5. Qualifying trailers and semitrailers engaged in interstate commerce.

The interstate-commerce exclusions are subject to the specified registration provisions in the statute.

This is supported by the text of 47 O.S. § 1105(L).

https://law.justia.com/codes/oklahoma/title-47/section-47-1105/

Implementation recommendation: Do not treat the exclusions as merely exceptions to the first three vehicle types. Model them as exclusions from the inspection requirement itself.

I would nevertheless obtain confirmation from Oklahoma counsel or Service Oklahoma before deploying a rule that automatically rejects or bypasses inspections based on these classifications. In particular, interstate-commerce status and the specified registration classification must be verified.

## 4\. The two additional legal questions

These are particularly important because they affect the implementation date and the relationship between two statutory subdivisions.

### Question 1 — What happens to dealer sales between November 1 and December 31, 2026?

Resolved by Service Oklahoma guidanceThere is no operational gap for ordinary dealer sales.

The apparent gap arises from reading the ten-day provision as applying exclusively to private sales, while the 60-day dealer provision does not become effective until January 1, 2027.

However, Service Oklahoma's October 30, 2026 announcement expressly addresses this interim period.

The agency states that:

- Qualifying out-of-state commercial fleet vehicles receive a 90-day paper tag.
- Commercial fleet vehicles that do not qualify receive a ten-day paper tag.
- Other dealer purchases receive a ten-day paper tag until January 1, 2027.
- Beginning January 1, 2027, dealers issue 60-day paper tags for dealer purchases generally.

My conclusion: The November–December 2026 period is covered by the existing ten-day dealer process, subject to the new 90-day fleet exception.

I would implement the following date logic:

November 1 – December 31, 2026

Eligible commercial fleet

90 days

Out-of-state registration attestation and manufacturer fleet number required.

All other dealer purchases

10 days

Includes commercial fleet vehicles that do not qualify for the 90-day provision.


January 1, 2027 onward

Eligible commercial fleet

90 days

General dealer purchases

60 days

Pre-registration continues for dealer sales.

One important distinction: the new 60-day dealer tag does not eliminate the two-month full-registration obligation or the dealer's pre-registration submission requirement.

### Question 2 — Does OK-PLATE-TRANSFER-001 have a successor from January 1, 2027?

Requires statutory reconciliation
This is the most significant unresolved issue in the proposed rules.

There are two relevant statutory instructions in 47 O.S. § 1112.2, as amended by HB 3982.

Subdivision (2)(a) provides that, for a dealer sale effective January 1, 2027, no license plate shall be issued and instead the dealer seller shall issue a 60-day temporary license plate.

Subdivision (3) continues to address situations where an existing license plate has been transferred, providing for issuance of a temporary decal to that existing plate.

There is a potential conflict in how those provisions operate together.

#### The competing interpretations

Interpretation A — Existing plate transfer continues

Subdivision (3) is read as continuing to govern transactions where the purchaser transfers an existing plate.

Under this interpretation:

- The customer transfers the existing plate.
- A temporary decal is issued.
- The 60-day provision applies to customers who are not transferring a plate.

Interpretation B — The 60-day dealer tag replaces the transfer process

The dealer-sale provision is read as establishing a new process for all dealer purchases.

Under this interpretation:

- The dealer issues a 60-day paper tag.
- The existing metal plate is not transferred at the point of sale.
- The purchaser transfers the existing plate during full registration.

#### What does Service Oklahoma say?

Service Oklahoma's October 30 announcement adopts the second operational approach.

It expressly states that customers wishing to use their existing metal plate:

- Still receive a 60-day temporary paper tag.
- Do not receive a temporary metal plate or pre-registration decals.
- Transfer their existing metal plate during full registration within two months of purchase.


This is an important agency interpretation, but it does not eliminate the need to reconcile the statutory language.

My recommendation

For the January 1, 2027 software implementation, I would provisionally implement the Service Oklahoma procedure:

1. Do not require the customer to transfer the existing metal plate at the point of sale.
2. Issue the 60-day dealer temporary paper tag.
3. Continue dealer pre-registration.
4. Record the customer's intention to transfer the existing plate.
5. Remind the customer that the plate transfer occurs during full registration.

However, I would not mark the legal interpretation as finally resolved.

The continued language in subdivision (3) warrants written confirmation from Service Oklahoma or an Oklahoma legal opinion addressing the interaction between subdivisions (2)(a) and (3).

In particular, the agency's operational announcement should not be treated as an amendment to the statute.

## 5\. Final implementation recommendations

I would make the following changes before approving this rule set for production.

| Rule | Recommended implementation |
| --- | --- |
| PREREG | Two-business-day dealer submission; wholesale applicability requires clarification |
| TEMP-TAG | Date-sensitive 10/60/90-day logic |
| PLATE-TRANSFER | Warning under current process; tribal eligibility distinctions |
| TITLE-TYPE | Remove hard refusal of UNKNOWN |
| ETBS | Mandatory notarized document for electronic-title transfers |
| VIN v0.1 | Hold title request pending inspection |
| FLEET | Conditional 90-day eligibility |
| DEALER-60 | General dealer-sale rule effective January 1, 2027, with fleet coordination |
| REG-DEADLINE | Purchaser-facing informational reminder |
| VIN v0.3 | Optional authorized dealer inspection capability, with required authorization and certification |

### Four matters I would keep on the legal review register

1. Wholesale applicability: Service Oklahoma's published wording is broad, but does not specifically resolve dealer-to-dealer inventory transfers.
2. Tribal plates: The Chickasaw and Choctaw distinction must be represented accurately.
3. VIN inspection exclusions: The statutory exceptions need careful vehicle-classification logic.
4. Plate transfer from January 1, 2027: The agency's stated procedure and the continued statutory language in subdivision (3) need reconciliation.

## 6\. Primary authorities and agency materials

These are the materials I would retain in the rule's audit trail.

| Authority | Relevance |
| --- | --- |
| [Service Oklahoma – Auto Dealer](<https://oklahoma.gov/service/all-services/auto-vehicle/auto-dealer.html>) | Dealer pre-registration and plate procedures |
| [Service Oklahoma – Ready, Set, Tag](<https://oklahoma.gov/service/popular-services/readysettag.html>) | Tribal treatment, deadlines and pre-registration |
| [Service Oklahoma – Electronic Titles](<https://oklahoma.gov/service/all-services/auto-vehicle/electronic-titles.html>) | Electronic Title Bill of Sale and VIN inspection |
| [Service Oklahoma – October 30, 2026 temporary tag announcement](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/4308675>) | HB 3982 transition and January 2027 procedure |
| [HB 3982 – 2026 Oklahoma Session Law](<https://govt.westlaw.com/okleg/Document/I96241F40489611F18DD5FDA11351CDBF?contextData=%28sc.Default%29&originationContext=documenttoc&transitionType=CategoryPageItem&viewType=FullText>) | Statutory changes to temporary tags |
| [HB 3148 – 2026 Oklahoma Session Law](<https://govt.westlaw.com/okleg/Document/IF66D02A048D111F1BE57FB380432B73B?needToInjectTerms=False&originationContext=document&ppcid=f79680d03b1248608f1ce9f122dc2c5a&transitionType=StatuteNavigator&viewType=FullText>) | VIN inspection amendments |
| [47 O.S. § 1105(L)](<https://law.justia.com/codes/oklahoma/title-47/section-47-1105/>) | VIN inspection exclusions |

Overall legal assessment: I would approve the majority of the proposed rules with the stated changes. I would reject the hard title-type refusal. I would not approve a production implementation that treats all tribal plates alike, excludes all commercial fleet vehicles from the 60-day fallback, or assumes the January 2027 plate-transfer question has been conclusively settled.

The most important architectural recommendation is to keep statutory obligations, agency operational instructions, and dealership risk controls as separate rule attributes. That will allow the system to enforce actual legal requirements without turning every agency recommendation or unresolved statutory interpretation into a mandatory transaction block.

## Signed Attorney


# CPA APPROVALS
#
#
#

# Oklahoma motor vehicle excise tax review

Effective-law review date: December 5, 2026.

There is an important legislative change that must be incorporated into this review: HB 1183, 2025 Oklahoma Session Laws, Chapter 252, became effective July 1, 2026. It changed the valuation rules in 68 O.S. § 2104.

I would distinguish three things in your proposed configuration:

1. The statutory excise-tax rate under 68 O.S. § 2103.
2. The taxable value under 68 O.S. § 2104.
3. The additional taxes and fees that apply to a vehicle transaction under other provisions.

The distinction matters because a configuration can have the correct rate but the wrong taxable-price calculation.

## 1. Review of the proposed statement

Your proposed statement:

> $20 on the first $1,500 of value, plus 3.25% of the remainder, rounded to the nearest dollar, on a basis of actual sales price.

Approve with stated changesThe underlying used-vehicle rate structure is correct. However, the valuation language needs to reflect the law effective July 1, 2026.

The statutory structure in 68 O.S. § 2103 distinguishes:

- New vehicles: 3.25% of vehicle value.
- Used vehicles: $20 on the first $1,500 or less of value, plus 3.25% of the remaining value.

The $1,500 threshold is not a new 2026 provision. It is the established threshold applicable since July 1, 2002.

The Oklahoma Senate's legislative brief expressly describes the distinction between new and used vehicles. See [Oklahoma Senate – Motor Vehicle Tags and Taxes](<https://oksenate.gov/sites/default/files/2019-12/vehicle_tags.pdf#page=1>). The statutory text is also available through [68 O.S. § 2103](<https://law.justia.com/codes/oklahoma/title-68/section-68-2103/>).

Recommended revised language:

> Used vehicles: $20 on the first $1,500 or less of taxable value, plus 3.25% of the taxable value exceeding $1,500. Taxable value is based on actual sales price under 68 O.S. § 2104, effective July 1, 2026.

I would not independently approve the phrase "rounded to the nearest dollar" as a statutory requirement without identifying the specific statutory rounding provision applicable to this calculation. The rate provision and the rounding rule should be separately documented.

### Important distinction concerning § 2104

HB 1183 amended § 2104(B), effective July 1, 2026.

The former provision required the vehicle's value to be within 20% of the average retail value published in prescribed automotive reference material.

The amended provision removes that requirement and establishes actual sales price as the valuation basis.

The enrolled legislation is available here:

- [2025 Oklahoma Session Laws, Chapter 252 – HB 1183](<https://govt.westlaw.com/okleg/Document/I71CE26E031DB11F0B53FA62C18D24EE8?contextData=%28sc.Default%29&originationContext=documenttoc&transitionType=DocumentItem&viewType=FullText>).
- [Oklahoma Legislature – HB 1183 bill history](<https://www.oklegislature.gov/billinfo.aspx?bill=hb+1183>).
- [Service Oklahoma – Excise Tax Change to Take Effect, June 30, 2026](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>).

Service Oklahoma expressly states that the new valuation method applies to vehicles purchased on or after July 1, 2026.

## 2. Proposed database row: used vehicles

Approve with stated changesYour finding that the drafted row covers used vehicles is correct.

I agree that one `sales.rule_set` row per jurisdiction and effective date cannot accurately represent both new and used vehicle rates if the row has only one rate structure.

I recommend separate rule classifications:

| Vehicle classification | Excise tax |
| --- | --- |
| New | 3.25% of taxable value |
| Used | $20 on first $1,500 or less, plus 3.25% of excess |

The effective-date dimension should also distinguish transactions before and after July 1, 2026, because the valuation methodology changed on that date.

The new-versus-used classification is not merely a database preference. It follows directly from § 2103.

One additional caution: § 2103 contains other vehicle classifications and special provisions. Do not assume these two rows cover every vehicle type.

## 3. Field-by-field findings

The following answers distinguish the excise-tax treatment from the separate 1.25% motor vehicle sales tax. That distinction is particularly important for trade-ins and rebates.

### A. `tradeInCreditPolicy`

Approve with stated changeDoes a trade-in reduce the taxable amount? Is there a cap?

There are two different answers depending on which tax is being calculated.

| Tax | Trade-in treatment |
| --- | --- |
| Motor vehicle excise tax – 3.25% / used-vehicle formula | No trade-in reduction |
| Motor vehicle sales tax – 1.25% | Trade-in credit allowed for qualifying dealer transactions |

Excise tax: Service Oklahoma's June 30, 2026 bulletin expressly says actual sales price is calculated before application of trade-in credit.

Sales tax: Service Oklahoma's Motor License Agent Manual explains that trade-in value is considered for sales tax on dealer purchases beginning November 1, 2023, provided a valid purchase agreement is supplied.

I would not apply the sales-tax trade-in credit to the excise-tax calculation.

Sources:

- [Service Oklahoma – June 30, 2026 bulletin](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>) (actual sales price and trade-ins).
- [Service Oklahoma – 2025 Motor License Agent Manual, page 199](<https://content.govdelivery.com/attachments/OKSERVICE/2025/08/19/file_attachments/3360272/MLA%20Manual%202025.pdf#page=199>) (separate sales-tax treatment).

Configuration recommendation: Maintain separate taxable bases for excise tax and motor vehicle sales tax. Do not impose a single trade-in-credit policy across both.

### B. `vehicleSalesTax`

ApproveIs there a vehicle sales tax alongside the excise tax, and at what rate?

Yes. Oklahoma imposes a separate 1.25% state motor vehicle sales tax in addition to the motor vehicle excise tax.

This is not the ordinary 4.5% state sales tax rate.

The relevant statutory authority is:

- 68 O.S. § 1355(2).
- 68 O.S. § 2106.
- Oklahoma Administrative Code 710:65-19-215.

Service Oklahoma's Motor License Agent Manual expressly states:

> MV Sales Tax is to be assessed in addition to the existing Excise Tax assessment.

Source: [Service Oklahoma – Sales Tax, page 199](<https://content.govdelivery.com/attachments/OKSERVICE/2025/08/19/file_attachments/3360272/MLA%20Manual%202025.pdf#page=199>).

The Oklahoma Legislature's statutory text is also available here: [68 O.S. § 1355](<https://oksenate.gov/sites/default/files/2019-12/os68.pdf#page=459>).

Configuration recommendation: Create a separate 1.25% motor vehicle sales tax rule. Do not combine it with the 3.25% excise-tax calculation.

### C. `localRateSource`

ApproveDoes municipal or county sales tax reach a vehicle sale? Is it sourced to destination or origin?

No. Ordinary municipal and county sales taxes do not apply to a motor vehicle sale subject to Oklahoma's motor vehicle excise-tax regime.

68 O.S. § 2106 expressly provides that motor vehicle sales are not subject to sales and use taxes levied by cities, counties, or other jurisdictions of Oklahoma.

This is an express statutory exclusion, not merely a conclusion based on the state motor vehicle rate.

The same exclusion appears in 68 O.S. § 1355(2).

Sources:

- [68 O.S. § 2106](<https://law.justia.com/codes/oklahoma/title-68/section-68-2106/>).
- [68 O.S. § 1355](<https://oksenate.gov/sites/default/files/2019-12/os68.pdf#page=459>).

Configuration recommendation: No municipal or county sales-tax rate should be applied to a qualifying motor vehicle sale.

Destination-versus-origin sourcing is therefore not applicable to that vehicle sale.

Important distinction: This does not exempt separate sales of accessories, parts, or other taxable products that are not included in the vehicle sale.

### D. `rebateTaxable`

Approve with stated changeDoes a manufacturer rebate reduce actual sales price?

Yes, under the current Service Oklahoma guidance.

Service Oklahoma's June 30, 2026 bulletin states that actual sales price is:

- After dealer discounts or rebates.
- Before trade-in credits.

That is an important distinction.

For excise-tax purposes, the actual sales price is reduced by qualifying dealer discounts and rebates, but not by the trade-in credit.

Source: [Service Oklahoma – Excise Tax Change to Take Effect](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>).

Configuration recommendation: The taxable excise value should recognize qualifying discounts and rebates before calculating the excise tax. Do not treat trade-in credit as an additional reduction.

### E. `docFeeCap`

Approve with stated changeIs there a statutory or commission limit on a dealer documentation fee, and is the fee taxable?

There are two separate issues.

1. Fee cap

I have not identified an Oklahoma statute establishing a fixed dollar cap on a dealer documentation fee.

The Oklahoma Motor Vehicle Commission's rules recognize dealer-added fees, including documentary and processing fees, and prohibit representing those fees as legally required government charges.

See [Oklahoma Motor Vehicle Commission – Rules, Title 465](<https://oklahoma.gov/content/dam/ok/en/onmvc/documents/ONMVC%20Rules%2007-26.pdf#page=10>).

I would not enter a numerical cap into your configuration without a specific statutory or regulatory authority.

2. Taxability

Service Oklahoma's June 30, 2026 bulletin specifically excludes fees for services provided by the seller or an outside party from the actual sales price used for excise-tax purposes.

It expressly identifies documentary fees.

Consequently:

- Excise tax: documentation fee excluded from the vehicle's actual sales price.
- Motor vehicle sales tax: the excise-tax exclusion should not automatically be treated as a sales-tax exemption. The sales-tax treatment needs to be evaluated separately under the gross-receipts provisions and applicable rules.

Source: [Service Oklahoma – Actual Sales Price, June 30, 2026](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>).

Configuration recommendation: Exclude separately stated documentary fees from the excise-tax base. Do not create a statutory fee cap. Keep sales-tax treatment as a separately documented rule rather than assuming the two tax bases are identical.

### F. `titleFee`

ApproveWhat is the title fee, and under which Title 47 provision?

The current standard Oklahoma certificate-of-title fee is $11.00.

The applicable provision is:

47 O.S. § 1105(H).

This is important because 68 O.S. § 2106 contains an older reference to a $1 title fee. That is not the current amount to use for the standard title fee.

The current Title 47 provision specifies $11.

Sources:

- [47 O.S. § 1105(H)](<https://law.justia.com/codes/oklahoma/title-47/section-47-1105/>).
- [Service Oklahoma – Fees and Exemptions](<https://oklahoma.gov/service/all-services/auto-vehicle/fees.html>).
- [Service Oklahoma – Motor License Agent Manual, title information](<https://content.govdelivery.com/attachments/OKSERVICE/2025/08/19/file_attachments/3360272/MLA%20Manual%202025.pdf#page=14>).

Configuration recommendation: $11 standard title fee, with separate handling for special title transactions where applicable.

### G. `registrationFees`

ApproveWhat are the registration and tag fees, which vary by vehicle age and type?

Service Oklahoma publishes the following standard annual registration fees.

Standard passenger vehicles

| Registration year | Annual fee |
| --- | --- |
| 1st–4th | $96 |
| 5th–8th | $86 |
| 9th–12th | $66 |
| 13th–16th | $46 |
| 17th and subsequent | $26 |

Motorcycles

| Registration year | Annual fee |
| --- | --- |
| 1st–4th | $99 |
| 5th–8th | $89 |
| 9th–12th | $69 |
| 13th–16th | $49 |
| 17th and subsequent | $29 |

These are the published full-year registration amounts. Additional fees may apply.

Commercial vehicles have separate registration schedules, generally based on laden weight, vehicle classification, and registration year.

Other fees include:

| Fee | Amount |
| --- | --- |
| Standard title | $11 |
| Transfer | $17 |
| Insurance fee | $1.50 |
| VIN inspection | $4 |

Sources:

- [Service Oklahoma – Fees and Exemptions](<https://oklahoma.gov/service/all-services/auto-vehicle/fees.html>).
- [Service Oklahoma – Title Transfers, Appendix B](<https://oklahoma.gov/content/dam/service-oklahoma/intranet/job-resources/sops/g--motor-vehicles/G.02%20-%20Title%20Transfers.pdf#page=22>).
- [Service Oklahoma – 2025 Motor License Agent Manual](<https://content.govdelivery.com/attachments/OKSERVICE/2025/08/19/file_attachments/3360272/MLA%20Manual%202025.pdf#page=149>).

Configuration recommendation: Registration fees should be separate from excise and sales taxes. Use vehicle classification and registration year as calculation dimensions. Do not use vehicle model year alone without implementing the applicable registration-year determination.

### H. `maximumTax`

Approve with stated changeDoes Oklahoma cap vehicle tax at all?

For the ordinary new- and used-vehicle excise-tax formulas, I have identified no general maximum dollar cap.

The used-vehicle formula is:

$$
20 + 0.0325(V-1500)
$$

For taxable values above $1,500, where $V$ is the taxable value.

The new-vehicle formula is:

$$
0.0325V
$$

Neither formula establishes a general maximum excise-tax amount.

However, I would distinguish the absence of a general cap from special statutory treatment for particular vehicle classes.

For example, § 2103 contains special provisions for certain heavy commercial vehicles.

Source: [68 O.S. § 2103](<https://law.justia.com/codes/oklahoma/title-68/section-68-2103/>).

Configuration recommendation: Do not impose a general maximum-tax field or maximum dollar amount on ordinary passenger-vehicle excise tax unless a particular statutory exemption or special vehicle classification requires it.

### I. `accessoriesTaxable`

Approve with stated changeDo dealer-added accessories form part of actual sales price?

Yes, where the equipment or accessory is installed on the vehicle and sold as part of the vehicle transaction.

Service Oklahoma's June 30, 2026 bulletin expressly says:

> The actual sales price includes the cost of the vehicle PLUS any equipment or product installed on the vehicle.

That is direct agency guidance.

There is also an important statutory distinction in 68 O.S. § 2106:

- Optional equipment and accessories attached to the vehicle at the time of sale and sold as part of the vehicle are included in the excise-tax treatment.
- Accessories, optional equipment, and parts sold separately, rather than attached and included in the vehicle sale, remain subject to applicable sales tax.

Sources:

- [Service Oklahoma – Actual Sales Price](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>).
- [68 O.S. § 2106](<https://law.justia.com/codes/oklahoma/title-68/section-68-2106/>).
- [Oklahoma Tax Commission – 2026 Sales and Use Tax Rules](<https://evidence.opentaxrate.com/sha256/062d71eecd8268243f3342dccd834f461aa01010040645251c2133863baaf906?view=text>).

Configuration recommendation: Include installed dealer-added accessories in the excise-tax base. Maintain a separate treatment for separately sold accessories and parts.

## 4. Consolidated implementation decision

Here is how I would disposition the proposed fields based on the authorities reviewed.

| Field | Disposition | Implementation |
| --- | --- | --- |
| Used vehicle excise rate | Approve with change | $20 first $1,500; 3.25% remainder |
| New vehicle excise rate | Approve | 3.25% |
| Actual sales price | Approve | Effective July 1, 2026 |
| Trade-in credit | Approve with change | Separate excise and sales-tax bases |
| Vehicle sales tax | Approve | Additional 1.25% |
| Local rate source | Approve | No municipal/county tax on qualifying vehicle sale |
| Manufacturer rebate | Approve with change | Reduces excise taxable price |
| Documentation fee | Approve with change | Exclude from excise base; separately determine sales-tax treatment |
| Title fee | Approve | $11 under 47 O.S. § 1105(H) |
| Registration fees | Approve | Separate vehicle-class and registration-year schedules |
| Maximum tax | Approve with change | No general passenger-vehicle excise-tax cap identified |
| Accessories | Approve with change | Include installed accessories; separately classify other sales |

## 5. The most important source documents for your project

I would retain these documents as the primary evidence behind the rule set.

1. Service Oklahoma – Excise Tax Change to Take Effect

Most important current agency guidanceJune 30, 2026. Covers the new actual-sales-price methodology, dealer rebates, trade-in credits, installed accessories, and documentary fees.

[Read Service Oklahoma bulletin](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>)

2. Oklahoma Legislature – HB 1183, Chapter 252

Establishes the July 1, 2026 amendment to 68 O.S. § 2104.

[Read enacted legislation](<https://govt.westlaw.com/okleg/Document/I71CE26E031DB11F0B53FA62C18D24EE8?contextData=%28sc.Default%29&originationContext=documenttoc&transitionType=DocumentItem&viewType=FullText>)

3. Service Oklahoma – Fees and Exemptions

Current published registration and title fee schedules.

[Read official fee schedule](<https://oklahoma.gov/service/all-services/auto-vehicle/fees.html>)

4. Service Oklahoma – Motor License Agent Manual

Pages 181 and 199 are particularly useful for the excise-tax and motor vehicle sales-tax distinctions.

[Excise Tax section](<https://content.govdelivery.com/attachments/OKSERVICE/2025/08/19/file_attachments/3360272/MLA%20Manual%202025.pdf#page=181>)

[Sales Tax section](<https://content.govdelivery.com/attachments/OKSERVICE/2025/08/19/file_attachments/3360272/MLA%20Manual%202025.pdf#page=199>)

5. Oklahoma Legislature – 68 O.S. § 2103

Statutory new- and used-vehicle rate structure.

[Read § 2103](<https://law.justia.com/codes/oklahoma/title-68/section-68-2103/>)

## 6. Final observations on the database design

There are three design decisions I would insist on before approving this configuration for production:

1. Separate tax types. Excise tax and motor vehicle sales tax must have independent taxable bases, rates, and trade-in treatment.

2. Separate effective dates. July 1, 2026, is a material legal boundary. Do not retroactively apply the new actual-sales-price methodology to purchases made before that date.

3. Separate vehicle classifications. New and used vehicles have different excise-tax formulas. Special commercial and off-road vehicle classes may require additional rule classifications.

One further point: Service Oklahoma's June 30, 2026 bulletin is particularly valuable because it addresses the precise operational questions your database is trying to resolve, rather than simply repeating statutory language.

Scope limitation: This is a statutory and agency-guidance comparison, not a tax opinion or legal representation. I have distinguished express statutory authority from agency implementation guidance and from matters for which I have not identified a definitive primary-source answer. In particular, the documentation-fee sales-tax treatment and a statutory rounding rule deserve separate verification before being hard-coded.


#================================================================================================

# Oklahoma motor vehicle tax rule-set acceptance specification

Implementation specification · Law effective December 5, 2026 · Oklahoma

I would structure the production configuration around separate tax rules, taxable-base definitions, vehicle classifications, and effective dates.

One correction is important before implementation: the 1.25% motor vehicle sales tax and the 3.25% excise tax have different trade-in rules. Oklahoma's SB 984 changed the sales-tax calculation effective November 1, 2023. The excise-tax calculation remains before trade-in credits under § 2104 and Service Oklahoma's 2026 bulletin.

Also, HB 1183 is Chapter 252, Session Laws 2025, effective July 1, 2026. Its change is to the excise-tax valuation methodology, not the excise-tax rate.

Primary references:

- [Service Oklahoma – Excise Tax Change to Take Effect, June 30, 2026](<https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff>).
- [68 O.S. § 2104 – current statutory text](<https://www.oscn.net/applications/oscn/DeliverDocument.asp?CiteID=438854>).
- [Oklahoma House – HB 1183 signed into law](<https://www.okhouse.gov/posts/news-20250522_3>).
- [Service Oklahoma – 2023 Licensed Operator Conference, SB 984](<https://oklahoma.gov/content/dam/service-oklahoma/Documents/LicensedOperatorConference9.2023.pdf#page=5>).

## 1. Rule architecture

I recommend these independent rule families:

| Rule family | Purpose |
| --- | --- |
| `vehicle_excise_tax` | 3.25% excise tax and used-vehicle minimum-band calculation |
| `vehicle_sales_tax` | Separate 1.25% state sales tax |
| `vehicle_excise_valuation` | Actual sales price and exclusions |
| `vehicle_sales_tax_valuation` | Sales price less qualifying trade-in |
| `vehicle_registration_fee` | Age, vehicle class, weight and registration year |
| `vehicle_title_fee` | Title and associated statutory charges |
| `vehicle_exemption` | Statutory exemption classifications |

Do not use one generic `vehicle_tax_rate` rule to represent all these liabilities.

## 2. Excise-tax rule acceptance

Approve with stated changes| Rule ID | Vehicle class | Effective from | Rate structure |
| --- | --- | --- | --- |
| `OK-EXCISE-NEW` | New | 2026-07-01 | 3.25% |
| `OK-EXCISE-USED` | Used | 2026-07-01 | $20 first $1,500; 3.25% excess |

The effective-date boundary must also preserve the previous valuation method for purchases before July 1, 2026.

Used vehicle calculation

$$
T=20+0.0325\max(0,V-1500)
$$

New vehicle calculation

$$
T=0.0325V
$$

Where $V$ is the applicable taxable value.

For example, a used vehicle with a $20,000 taxable value:

$$
20+(20,000-1,500)(0.0325)
$$

$$
=\$621.25
$$

The system should retain the unrounded calculated amount and apply the statutory rounding instruction at the correct final calculation stage.

Vehicle classification rule: A vehicle sold by a dealer for the first time is treated as new for excise-tax rate purposes, regardless of model year. A subsequent resale is generally treated as used. See Oklahoma Administrative Code 710:60-7-2.

Source: [Oklahoma Tax Commission – Motor Vehicle Rules, Chapter 60](<https://oklahoma.gov/content/dam/ok/en/tax/documents/resources/rules-and-policies/motor-vehicle-policy/Chapter60-MotorVehicles.pdf#page=95>).

## 3. Excise-tax taxable-base rule

ApproveThe new § 2104(B) and Service Oklahoma's implementation bulletin support the following:

| Component | Excise taxable base |
| --- | --- |
| Negotiated vehicle selling price | Include |
| Dealer discount | Subtract |
| Qualifying manufacturer rebate | Subtract |
| Trade-in allowance | Do not subtract |
| Dealer-installed accessories | Include |
| Equipment affixed to vehicle | Include |
| Documentary fee | Exclude |
| Financing fee | Exclude |
| Insurance coverage fee | Exclude |
| Maintenance agreement fee | Exclude |

Service Oklahoma expressly identifies these inclusions and exclusions in its June 30, 2026 bulletin.

https://content.govdelivery.com/accounts/OKSERVICE/bulletins/41cd9ff

Recommended calculation sequence:

1. Start with the agreed vehicle selling price.
2. Subtract qualifying dealer discounts and rebates.
3. Add included equipment and installed accessories if not already included.
4. Exclude separately stated service fees.
5. Do not subtract trade-in credit.
6. Apply the appropriate new- or used-vehicle excise formula.

A potential accounting issue: do not add accessories twice when they are already included in the agreed selling price.

## 4. Separate motor vehicle sales-tax rule

Approve with stated change| Attribute | Configuration |
| --- | --- |
| Jurisdiction | Oklahoma |
| Tax type | State motor vehicle sales tax |
| Rate | 1.25% |
| Local sales tax | Excluded |
| Trade-in | Qualifying trade-in reduces taxable gross receipts |
| Effective trade-in date | November 1, 2023 |

SB 984 is the controlling legislative change.

The Oklahoma Tax Commission's proposed rule amendment expressly identifies SB 984 as the reason for changing Rule 710:65-19-215. Importantly, that document is a proposed rulemaking notice, not the enacted statute. Use the legislation itself as the legal authority.

Sources:

- [Service Oklahoma – SB 984, Licensed Operator Conference](<https://oklahoma.gov/content/dam/service-oklahoma/Documents/LicensedOperatorConference9.2023.pdf#page=5>).
- [Oklahoma Tax Commission – proposed Rule 710:65-19-215 amendment](<https://oklahoma.gov/content/dam/ok/en/tax/documents/resources/rules-and-policies/agency-rules/notices/Chapter-65-NRI-Rules-RIS.pdf#page=7>).
- [Oklahoma Legislature – statutory language concerning 1.25% vehicle sales tax and local-tax exclusion](<https://www3.oklegislature.gov/cf_pdf/2025-26%20INT/hB/HB1236%20INT.PDF#page=6>).

Implementation formula:

$$
\text{Sales tax}=0.0125(P-C)
$$

Where:

- $P$ = actual vehicle sales price.
- $C$ = qualifying trade-in value.

The trade-in credit must be limited to the applicable statutory transaction requirements. Do not allow a negative taxable base.

One distinction: the excise-tax base and sales-tax base should not share a common `trade_in_credit_applied` calculation.

## 5. Effective-date matrix

This is the minimum date structure I would approve.

| Effective date | Excise valuation | Sales-tax trade-in |
| --- | --- | --- |
| Before 2023-11-01 | Prior statutory treatment | Prior treatment |
| 2023-11-01 to 2026-06-30 | Actual price subject to prior NADA valuation restriction | Trade-in reduction |
| 2026-07-01 onward | Actual sales price, without former NADA restriction | Trade-in reduction |

The third row is the current configuration.

The distinction between the 2023 and 2026 changes is essential. SB 984 affects sales tax; HB 1183 affects excise-tax valuation.

## 6. Suggested database structure

The following is a proposed logical schema, not a representation of an existing Oklahoma agency database.

sql

```sql
CREATE TABLE sales_rule_set (
    rule_id                 VARCHAR(50) PRIMARY KEY,
    jurisdiction            VARCHAR(10) NOT NULL,
    tax_type                VARCHAR(40) NOT NULL,
    vehicle_class           VARCHAR(30) NOT NULL,

    effective_from          DATE NOT NULL,
    effective_to            DATE,

    rate                    DECIMAL(9,6),
    fixed_amount            DECIMAL(12,2),
    threshold_amount        DECIMAL(12,2),

    taxable_base_rule       VARCHAR(50) NOT NULL,
    rounding_rule           VARCHAR(30),

    source_statute          VARCHAR(100),
    source_url              VARCHAR(500),

    approval_status         VARCHAR(30) NOT NULL
);
```

Suggested rule records:

| Rule ID | Tax type | Class | Rate | Fixed amount | Threshold |
| --- | --- | --- | --- | --- | --- |
| OK-EXCISE-NEW | Excise | New | 3.25% | $0 | $0 |
| OK-EXCISE-USED | Excise | Used | 3.25% | $20 | $1,500 |
| OK-SALES-VEHICLE | Sales | Applicable vehicle | 1.25% | $0 | $0 |

For the used-vehicle record, the fixed amount and threshold must be interpreted together as the statutory banded formula, not as an additional flat fee.

I would also maintain a separate `vehicle_taxable_base_rule` table so that taxable-base logic is not duplicated in individual rate rows.

## 7. Required acceptance tests

I would require the following tests before approving the production release.

| Test | Input | Expected result |
| --- | --- | --- |
| New vehicle | $30,000 | $975 excise |
| Used vehicle | $1,500 | $20 excise |
| Used vehicle | $2,000 | $36.25 before statutory rounding |
| Used vehicle | $20,000 | $621.25 before statutory rounding |
| Used vehicle with trade-in | $20,000 sale; $5,000 trade | $621.25 excise |
| New vehicle with trade-in | $30,000 sale; $10,000 trade | $975 excise |
| Sales tax with trade-in | $30,000 sale; $10,000 trade | $250 sales tax |
| Dealer discount | $30,000 price; $2,000 qualifying discount | $910 new-vehicle excise |
| Installed accessory | $1,000 additional installed equipment | Include in excise base |
| Documentary fee | $599 separately stated | Exclude from excise base |
| Local tax | Oklahoma vehicle sale | No local vehicle sales tax |

The examples above assume the stated price is the applicable taxable price and no other exemptions apply.

## 8. Items I would leave pending rather than hard-code

These are the items requiring a final legal-source check or a more specific transaction definition.

| Item | Status | Reason |
| --- | --- | --- |
| Nearest-dollar rounding | Pending verification | Confirm statutory rounding language and calculation stage |
| Manufacturer rebate eligibility | Conditional approval | Service Oklahoma says rebates reduce actual sales price; conditional and selective incentives need transaction-level treatment |
| Documentation fee sales-tax treatment | Pending | Excise exclusion does not automatically establish sales-tax exclusion |
| Dealer documentation-fee cap | No cap established | Do not invent a statutory maximum |
| Maximum excise tax | No general cap identified | Special vehicle classifications must be checked separately |
| Commercial vehicle classifications | Separate implementation | Weight and vehicle type may trigger special rules |
| Special mobilized machinery/off-road vehicles | Separate implementation | Do not apply ordinary passenger-vehicle rules indiscriminately |

For dealer advertising, the Oklahoma New Motor Vehicle Commission provides particularly useful guidance concerning manufacturer rebates, dealer discounts, installed accessories, and documentary fees. See [ONMVC Dealer Advertising Rules Compliance Information](<https://oklahoma.gov/onmvc/laws-rules-statutes/dealer-advertising-rules-compliance-information.html>).

## 9. Final release decision

## Recommended disposition

Excise-rate structure

Approve

Actual-sales-price methodology

Approve

New/used classification split

Approve

Separate 1.25% sales tax

Approve

Separate trade-in calculations

Approve

Rounding implementation

Hold

Special vehicle classifications

Hold

Documentation-fee sales-tax treatment

Hold

My recommendation: Approve the basic new/used excise-tax architecture and the independent vehicle sales-tax rule. Do not release the configuration until the rounding rule and special vehicle classifications have been independently verified against the applicable statutory provisions.

One final limitation: the proposed schema is an implementation specification, not a certified tax determination. The primary statutory provisions and agency documents cited above should be retained in the rule audit trail so future changes can be traced to their legal authority.


## Signed CPA


#=================================================================================================
#=================================================================================================


3. The product owner — 8 decisions


3.1 Retain the two reviewers
Attorney and CPA are going to be advisors, as needed.

3.2 The mautodesk_app platform-scope audit chain — a latent defect
audit.chain_event() runs BEFORE INSERT as the calling role and reads the previous row to compute prev_hash. audit.event is FORCE row-level security, so a role that may INSERT but cannot SELECT gets zero rows rather than an error — the row then claims to begin the chain, and audit.verify_chain() reports the chain broken at every such row. An append-only ledger whose links are quietly absent is worse than no ledger, because it still looks like evidence.


This is expess permission to fix as needed and employ best practices.

3.3 How new vehicles are expressed in a tax rule set
New vehicles tax rules are highlighted in the CPA review. This app is mostly for use cars which will be subject to used car tax rules.

3.4 Four merged pull requests that no human has read
#1, #2, #4 and #5 were green on every check and squash-merged with CI as the only reviewer. That includes the migration that made sales.rule_set append-only and the engine change that redefined what GREEN means. Worth a deliberate read, or a deliberate decision not to.
Go ahead and create a PDF file that contains a summary of these merge pull requests, for review.

3.5 RISK-SEC-001 — no hardware-backed KMS · open
Shelf this for now. We shall address this before we go on Enterprise scale and sale. DO NOT let this go unfixed in the near future. Make sure to document it as a blocker to be resolved.


3.6 F-8 — rate limiter partitions are in-process · accepted for now
An explicit acceptance, recorded in 09-security-review.md. Worth re-confirming at the point of a multi-instance deployment, because that is when the acceptance stops holding.

Keep loose, in-memory limits on public inventory browsing, but apply much stricter thresholds on write-heavy or paid-API endpoints (e.g., lead submissions, VIN decoders, financing calculators).
### F-8: In-Process Rate Limiter Partitions
* **Status:** Accepted Risk (Temporary — Single-Instance Only)
* **Severity:** Low (Current Architecture) / Medium (Multi-Instance)
* **Context:** Rate limiting state is currently stored in-process memory. On a single application instance, request thresholds are enforced accurately per client partition.
* **Risk:** If the application scales horizontally ($N > 1$ replicas) behind a load balancer, rate limit budgets multiply by $N$ and state resets on container restarts. In the context of the dealership platform, this exposes high-cost or sensitive workflows to multiplied abuse:
  * **Inventory / VIN Scraping:** Competitors or aggregators bypassing crawl limits.
  * **Paid Third-Party Lookups:** Unchecked calls to metered APIs (e.g., vehicle history reports, valuation/KBB lookups, credit pre-qualification).
  * **Lead & Appointment Forms:** Automated spam polluting CRM pipelines or triggering outbound SMS/email notifications.
* **Mitigating Controls:**
  * Deployment is currently constrained to a single active instance (`replicaCount = 1`).
  * Edge/CDN layer (if applicable) provides coarse IP-level burst protection.
* **Trigger for Re-evaluation:** Mandatory blocker before enabling horizontal auto-scaling, deploying multiple replicas, or migrating to stateless/serverless compute. At that point, migrate the rate limiter store to a shared centralized backend (e.g., Redis).

Consder this snippet of code:
# Pseudocode / Startup Guard Concept
if ENVIRONMENT == "production" and INSTANCE_COUNT > 1 and RATE_LIMIT_STORE == "memory":
    log.error("F-8 Security Violation: In-memory rate limiter cannot be used with multiple instances.")
    exit(1) # or trigger high-priority alert



3.7 F-11 — xUnit 2.9.3 is marked deprecated · low
Flagged Legacy in favour of xunit.v3. No vulnerability; a maintenance decision.
Archive it.

3.8 Scope the federal work, or decide to ship without it
See §4. This is the decision that governs whether the product is licensable outside Oklahoma — or inside it. Scoping Federal Work will come later. For now, shelf it, but marked as a a future blocker.

4. Nobody engaged yet — federal compliance
Entirely unmodelled. Not drafted, not registered, not flagged — absent.

TILA / Regulation Z — finance charge, APR, the required disclosures
Regulation B / ECOA — adverse action notices
FTC Used Car Rule — the Buyers Guide
FTC Holder Rule
GLBA Safeguards — the written information security programme
OFAC screening
IRS Form 8300 — cash over $10,000
For a licensable product this is larger than the Oklahoma work, and unlike the Oklahoma work it is not blocked on a person who has been identified. It needs its own engagement brief, its own reading pack and its own register items. It is also not state-specific, so it is the one body of work that does not get cheaper per state.

Shelf these for now. They will be addressed at a later time.

5. What is not a blocker
Worth stating, so this list is not read as longer than it is. None of the following needs anybody's approval — they need time:

The unbuilt endpoints: customers, leads, documents, signatures, uploads, jobs, reports — all designed in contracts/openapi.design.yaml
Lender matrix and titling — schema exists, no C#
Deal Guardian, most of the frontend, deployment, observability
Surfacing GRAY in a UI; making idempotency keys mandatory on an endpoint; giving the outbox dispatcher a real consumer
Six GitHub Actions a major or more behind — none on a deprecation clock (docs/12 §10)

All of these (in #5) need to be built.