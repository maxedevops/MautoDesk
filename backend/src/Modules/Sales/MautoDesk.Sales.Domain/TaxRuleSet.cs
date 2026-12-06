using MautoDesk.SharedKernel;

namespace MautoDesk.Sales.Domain;

/// <summary>How a jurisdiction credits a trade-in against the taxable amount.</summary>
/// <remarks>
/// This single field is worth thousands of dollars on a deal and differs across
/// the launch states, which is exactly why it is data rather than a branch in the
/// engine. The engine implements all three; which one applies is a fact about a
/// jurisdiction on a date, read from an approved, source-cited rule set.
/// </remarks>
public enum TradeInCreditPolicy
{
    /// <summary>No credit. Tax is assessed on the full selling price.</summary>
    None,

    /// <summary>The full trade allowance reduces the taxable amount.</summary>
    Full,

    /// <summary>The allowance reduces the taxable amount up to a stated cap.</summary>
    Capped,
}

/// <summary>Whether a rebate reduces the taxable amount.</summary>
public enum RebateTaxTreatment
{
    /// <summary>The rebate is taxed — tax is computed before it is applied.</summary>
    Taxable,

    /// <summary>The rebate reduces the taxable amount.</summary>
    NotTaxable,
}

/// <summary>How the tax line itself is rounded.</summary>
/// <remarks>
/// Separate from <c>roundingScale</c>, which governs the deal's money generally.
/// Oklahoma is the reason this exists: 68 O.S. § 2103 says the excise tax
/// "shall be rounded to the nearest dollar", while every other line on the same
/// contract is to the cent. One jurisdiction rounding one line differently is a
/// fact about that jurisdiction, so it is data.
/// </remarks>
public enum TaxRounding
{
    /// <summary>To the cent, like every other figure on the deal.</summary>
    Cents,

    /// <summary>To the nearest whole dollar, as some excise statutes require.</summary>
    Dollars,
}

/// <summary>
/// One band of a graduated tax.
/// </summary>
/// <param name="UpTo">
/// The upper bound of this band, exclusive of the next one. Null means
/// unbounded, which only the last band may be.
/// </param>
/// <param name="Rate">The rate on the portion of the base falling inside this band.</param>
/// <param name="Flat">
/// A fixed charge for this band, levied in full the moment the base reaches the
/// band at all. Oklahoma's "$20.00 on the first $1,500.00 <b>or less</b>" is
/// exactly this: a nine-hundred-dollar car still pays the full twenty.
/// </param>
/// <param name="Note">The sentence of the statute this band came from.</param>
/// <remarks>
/// A band may carry a flat amount, a rate, or both. Both is well defined — the
/// flat charge plus the rate on the portion — and no launch jurisdiction needs
/// it, but forbidding it would be a guess about the next statute.
/// </remarks>
public sealed record TaxBand(
    Money? UpTo,
    Percentage Rate,
    Money? Flat = null,
    string? Note = null);

/// <summary>A fee the jurisdiction recognises, with whatever limits apply to it.</summary>
/// <param name="Code">The fee code, matching <c>sales.fee_definition.code</c>.</param>
/// <param name="IsTaxable">Whether the fee enters the taxable base.</param>
/// <param name="IsStateFee">A pass-through to the state rather than dealer revenue.</param>
/// <param name="StatutoryCap">The most that may be charged, where a cap exists.</param>
public sealed record FeeRule(
    string Code,
    bool IsTaxable,
    bool IsStateFee,
    Money? StatutoryCap = null);

/// <summary>
/// The tax and fee rules for one jurisdiction over one span of dates.
/// </summary>
/// <remarks>
/// <para>
/// The strongly-typed form of a <c>sales.rule_set</c> row. The database stores
/// <c>rules</c> as jsonb because the shape varies by jurisdiction and modelling
/// every variation relationally produces a schema nobody can read; the engine
/// deserializes it into this record, so it is flexible in storage and typed where
/// it matters — inside the calculation (ADR-0008).
/// </para>
/// <para>
/// <b><see cref="IsApproved"/> is not advisory.</b> The engine refuses to price a
/// deal against an unapproved rule set and returns an error saying so. Every rule
/// set seeded today is unapproved and carries <c>'UNVERIFIED'</c> placeholders,
/// which means the engine currently refuses every jurisdiction — deliberately.
/// Shipping plausible-looking tax numbers sourced from nothing is how a DMS puts
/// a wrong figure on a signed retail contract.
/// </para>
/// <para>
/// <b>A jurisdiction levies a list of taxes, not one tax.</b> Before schema
/// version 3 this record held a single rate, a single band set and a single
/// trade-in policy, which cannot express Oklahoma: two taxes on the same sale,
/// with opposite trade-in treatment and different rounding. Those fields now
/// live on <see cref="TaxComponent"/> and a rule set holds one or more. A
/// single-tax jurisdiction is the one-element case, not a different shape.
/// </para>
/// </remarks>
public sealed record TaxRuleSet
{
    /// <summary>The <c>sales.rule_set</c> row this came from.</summary>
    public required Guid RuleSetId { get; init; }

    /// <summary>The row's version number, recorded on every snapshot it produces.</summary>
    public required int Version { get; init; }

    /// <summary>The taxing jurisdiction these rules belong to.</summary>
    public required Guid JurisdictionId { get; init; }

    /// <summary>First date these rules govern.</summary>
    public required DateOnly EffectiveFrom { get; init; }

    /// <summary>Last date these rules govern, exclusive. Null means open-ended.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>
    /// Whether a named human approved this rule set.
    /// </summary>
    /// <remarks>
    /// Mirrors <c>approved_at is not null</c>. False makes the engine refuse.
    /// </remarks>
    public required bool IsApproved { get; init; }

    /// <summary>The statute, publication or bulletin these rules were read from.</summary>
    /// <remarks>
    /// The rule set's overall provenance. Each <see cref="TaxComponent"/> also
    /// carries its own citation, because two taxes on one sale come from two
    /// different statutes and a reviewer who read one has not read the other.
    /// </remarks>
    public string SourceCitation { get; init; } = string.Empty;

    /// <summary>
    /// Every tax this jurisdiction levies on a vehicle sale, each with its own
    /// base, rate structure, trade-in treatment and rounding.
    /// </summary>
    /// <remarks>
    /// Order is the order the taxes appear on the deal. The first component is
    /// the <see cref="PrimaryTax"/>, which is what the snapshot's legacy scalar
    /// tax columns describe.
    /// </remarks>
    public IReadOnlyList<TaxComponent> Taxes { get; init; } = [];

    /// <summary>Fee rules, keyed by code.</summary>
    public IReadOnlyList<FeeRule> Fees { get; init; } = [];

    /// <summary>
    /// The component the snapshot's single <c>taxable_amount</c> and
    /// <c>tax_rate</c> columns refer to. Null when the rule set names no tax.
    /// </summary>
    /// <remarks>
    /// Those two columns predate multi-tax jurisdictions and cannot be honest
    /// about two different bases. Rather than blend them into a figure that
    /// reconciles to nothing, they describe the primary component and the
    /// snapshot's per-tax breakdown is authoritative. See
    /// <c>DealCalculation.TaxLines</c>.
    /// </remarks>
    public TaxComponent? PrimaryTax => Taxes.Count > 0 ? Taxes[0] : null;

    /// <summary>True when this jurisdiction levies more than one tax on a sale.</summary>
    public bool HasMultipleTaxes => Taxes.Count > 1;

    /// <summary>
    /// Why these rules cannot price a deal, if they cannot.
    /// </summary>
    /// <remarks>
    /// Aggregates every component's own <see cref="TaxComponent.Error"/>, plus
    /// the two things only the set can be wrong about: naming no tax at all, and
    /// naming the same tax twice.
    /// </remarks>
    public string? RuleError
    {
        get
        {
            if (Taxes.Count == 0)
            {
                return "This rule set names no tax at all. A jurisdiction that levies nothing is "
                    + "a finding to be cited, not an empty list — an empty list is far more "
                    + "likely to be a rule set nobody finished.";
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var tax in Taxes)
            {
                if (!seen.Add(tax.Code))
                {
                    return $"Tax component '{tax.Code}' appears more than once. Two components "
                        + "sharing a code cannot be told apart on a contract or in the audit "
                        + "trail, and one of them is silently ignored by anything keyed on it.";
                }
            }

            foreach (var tax in Taxes)
            {
                if (tax.Error is { } error)
                {
                    return error;
                }
            }

            return null;
        }
    }

    /// <summary>True when <paramref name="date"/> falls inside this rule set's window.</summary>
    public bool CoversDate(DateOnly date) =>
        date >= EffectiveFrom && (EffectiveTo is null || date < EffectiveTo.Value);

    /// <summary>Finds the rule for a fee code, if the jurisdiction names one.</summary>
    public FeeRule? FeeFor(string? code) => code is null
        ? null
        : Fees.FirstOrDefault(fee => string.Equals(fee.Code, code, StringComparison.OrdinalIgnoreCase));
}
