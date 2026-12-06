using MautoDesk.SharedKernel;

namespace MautoDesk.Sales.Domain;

/// <summary>
/// One tax a jurisdiction levies on a vehicle sale, with its own base, its own
/// rate structure and its own source.
/// </summary>
/// <remarks>
/// <para>
/// A jurisdiction is not guaranteed to levy one tax. Oklahoma levies two, and
/// they are not variations of each other — they differ in base, rate structure,
/// trade-in treatment and rounding, and they are authorised by different
/// statutes:
/// </para>
/// <list type="bullet">
/// <item><description>
/// Motor vehicle <b>excise</b> tax, graduated for a used vehicle
/// (<c>$20</c> on the first <c>$1,500</c> plus a rate on the remainder), assessed
/// on the full price with <b>no</b> trade-in reduction, rounded to the dollar.
/// </description></item>
/// <item><description>
/// Motor vehicle <b>sales</b> tax, a flat rate assessed on the price
/// <b>less</b> the trade-in allowance, rounded to the cent.
/// </description></item>
/// </list>
/// <para>
/// Modelling that as one tax with one trade-in policy is not a simplification,
/// it is a wrong number: on a deal with a trade, whichever policy is chosen is
/// wrong for one of the two taxes. So a rule set holds a list of these, each
/// computed independently against its own base, and the deal carries a line per
/// component rather than a single blended figure nobody can reconcile.
/// </para>
/// <para>
/// <b>Every rate here is nullable, and null is not zero.</b> Null means the rate
/// has not been established from a primary source, and the engine refuses the
/// deal and names the component. Zero means the jurisdiction levies this tax at
/// zero percent, which is a finding. Collapsing the two would let an unsourced
/// tax silently cost nothing — the exact failure
/// <c>CLAUDE.md</c> forbids and the reason conditions are three-valued.
/// </para>
/// </remarks>
public sealed record TaxComponent
{
    /// <summary>
    /// Stable identifier for this tax within the jurisdiction, e.g. <c>excise</c>
    /// or <c>mv_sales</c>. Appears in the calculation step keys and in the
    /// snapshot breakdown, so it is part of the contract once published.
    /// </summary>
    public required string Code { get; init; }

    /// <summary>What this tax is called on a contract a customer signs.</summary>
    public required string Label { get; init; }

    /// <summary>The statute, rule or bulletin this component's figures were read from.</summary>
    /// <remarks>
    /// Per component, not per rule set. Oklahoma's two taxes come from different
    /// titles, and a reviewer approving one has not read the other.
    /// </remarks>
    public string SourceCitation { get; init; } = string.Empty;

    /// <summary>The state's portion of this tax's rate, or null if not established.</summary>
    public Percentage? StateRate { get; init; }

    /// <summary>The local portion, or null if not established.</summary>
    /// <remarks>
    /// Oklahoma's answer is a hard zero for both taxes — 68 O.S. § 2106 and
    /// § 1355(2) exclude motor vehicle sales from city and county tax — which is
    /// a finding to be cited, not an absence to be assumed.
    /// </remarks>
    public Percentage? LocalRate { get; init; }

    /// <summary>A graduated rate, lowest band first, where this tax is banded.</summary>
    public IReadOnlyList<TaxBand> Bands { get; init; } = [];

    /// <summary>How a trade-in is credited against <em>this</em> tax's base.</summary>
    /// <remarks>
    /// The field that makes components necessary. In Oklahoma the excise tax
    /// allows no credit and the sales tax allows a full one, from the same deal.
    /// </remarks>
    public TradeInCreditPolicy TradeInCredit { get; init; } = TradeInCreditPolicy.None;

    /// <summary>The cap, where <see cref="TradeInCredit"/> is <see cref="TradeInCreditPolicy.Capped"/>.</summary>
    public Money? TradeInCreditCap { get; init; }

    /// <summary>Whether a rebate reduces this tax's base.</summary>
    public RebateTaxTreatment RebateTreatment { get; init; } = RebateTaxTreatment.Taxable;

    /// <summary>Whether dealer-installed accessories enter this tax's base.</summary>
    public bool AccessoriesTaxable { get; init; } = true;

    /// <summary>A ceiling on this tax, where the jurisdiction caps it.</summary>
    public Money? MaximumTax { get; init; }

    /// <summary>Whether this tax line rounds to the cent or to the nearest dollar.</summary>
    public TaxRounding Rounding { get; init; } = TaxRounding.Cents;

    /// <summary>True when this tax is graduated rather than flat.</summary>
    public bool IsBanded => Bands.Count > 0;

    /// <summary>The combined flat rate, for a component that is not banded.</summary>
    /// <remarks>
    /// Null when either portion is unestablished, because a sum with an unknown
    /// term is unknown rather than partial. Meaningless for a banded component;
    /// read <see cref="IsBanded"/> first, as the engine does.
    /// </remarks>
    public Percentage? CombinedRate => StateRate is { } state && LocalRate is { } local
        ? state + local
        : null;

    /// <summary>
    /// Why this component cannot be used to price a deal, if it cannot.
    /// </summary>
    /// <remarks>
    /// Checked by the engine before it prices anything and by the approval tool
    /// before a reviewer can sign. Every branch below would otherwise produce a
    /// confident wrong figure on a signed retail contract rather than a refusal.
    /// </remarks>
    public string? Error
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Code))
            {
                return "A tax component has no code, so its figures cannot be attributed to a "
                    + "tax on the contract or in the snapshot.";
            }

            if (IsBanded)
            {
                if (StateRate is { IsZero: false } || LocalRate is { IsZero: false })
                {
                    return $"Tax component '{Code}' carries both a flat rate and a banded rate. "
                        + "That does not describe one tax, and choosing between them would be a "
                        + "guess about money on a contract.";
                }

                for (var index = 0; index < Bands.Count - 1; index++)
                {
                    if (Bands[index].UpTo is null)
                    {
                        return $"Band {index + 1} of {Bands.Count} in tax component '{Code}' is "
                            + "unbounded but is not the last band, so the bands above it can "
                            + "never be reached.";
                    }
                }

                if (Bands[^1].UpTo is not null)
                {
                    return $"The last band of tax component '{Code}' has an upper bound, so a "
                        + "vehicle valued above it would be taxed on only part of its value. "
                        + "The top band must be unbounded.";
                }

                for (var index = 1; index < Bands.Count; index++)
                {
                    var previous = Bands[index - 1].UpTo;
                    var current = Bands[index].UpTo;

                    if (previous is not null && current is not null
                        && current.Value <= previous.Value)
                    {
                        return $"Band {index + 1} of tax component '{Code}' ends at {current} but "
                            + $"band {index} already ends at {previous}. Bands must ascend.";
                    }
                }

                return null;
            }

            // Not banded, so it needs a rate — and an unestablished rate is the
            // case this nullability exists to catch. A component drafted with its
            // structure known and its figure not yet sourced lands here, which is
            // a refusal naming the missing fact rather than a tax of zero.
            if (StateRate is null || LocalRate is null)
            {
                var missing = (StateRate is null, LocalRate is null) switch
                {
                    (true, true) => "neither its state nor its local rate",
                    (true, false) => "its state rate",
                    _ => "its local rate",
                };

                return $"Tax component '{Code}' ({Label}) does not have {missing} established, "
                    + "and has no bands either. The rate is not zero — it is unknown, and a tax "
                    + "of unknown amount cannot be put on a contract. Establish it from a primary "
                    + "source and approve a new rule set version.";
            }

            if (TradeInCredit == TradeInCreditPolicy.Capped && TradeInCreditCap is null)
            {
                return $"Tax component '{Code}' credits a trade-in up to a cap, but no cap is "
                    + "stated, so the credit is unbounded in practice.";
            }

            return null;
        }
    }
}
