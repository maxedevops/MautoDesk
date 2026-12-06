using FluentAssertions;
using MautoDesk.Sales.Domain;
using MautoDesk.SharedKernel;

namespace MautoDesk.UnitTests;

/// <summary>
/// A jurisdiction that levies two taxes on one sale, with different bases.
/// </summary>
/// <remarks>
/// <para>
/// Oklahoma is why this exists: a motor vehicle excise tax assessed on the full
/// price with no trade-in credit, and a separate motor vehicle sales tax assessed
/// on the price <em>less</em> the trade-in. Before <see cref="TaxComponent"/> the
/// engine held one rate, one band set and one trade-in policy, so on any deal
/// with a trade whichever policy was configured was wrong for one of the two
/// taxes.
/// </para>
/// <para>
/// <b>The rates below are invented, and that is deliberate.</b> Oklahoma's real
/// second rate has not been read from a primary source yet — the Service Oklahoma
/// bulletins and 68 O.S. §§ 1355(2) and 2106 are still unarchived (docs/21 §7) —
/// and putting the figure in a test would be putting an unsourced tax rate in the
/// repository, where it would be copied into a rule set by the next person who
/// needed one. So these tests prove the <em>mechanism</em> with figures that are
/// obviously fictional, and the arithmetic is hand-computed from them. The real
/// Oklahoma numbers belong in an approved, source-cited
/// <c>sales.rule_set</c> row and nowhere else.
/// </para>
/// </remarks>
public sealed class TwoTaxJurisdictionTests
{
    private static readonly Guid RuleSetId = Guid.Parse("0a000000-0000-4000-8000-00000000dd01");
    private static readonly Guid JurisdictionId = Guid.Parse("0b000000-0000-4000-8000-00000000dd02");

    // ------------------------------------------------- the shape that matters --

    /// <summary>
    /// The two taxes see different bases on the same deal.
    /// </summary>
    /// <remarks>
    /// The whole point. $30,000 vehicle, $10,000 trade. The excise-shaped tax is
    /// assessed on all $30,000; the sales-shaped tax on $20,000.
    /// </remarks>
    [Fact]
    public void Each_tax_is_assessed_on_its_own_base()
    {
        var calculation = Price(price: 30_000m, trade: 10_000m);

        calculation.TaxLines.Should().HaveCount(2);

        var excise = calculation.TaxLines.Single(line => line.Code == "excise");
        var sales = calculation.TaxLines.Single(line => line.Code == "mv_sales");

        excise.TaxableAmount.Amount.Should().Be(30_000m, "no trade credit against this tax");
        sales.TaxableAmount.Amount.Should().Be(20_000m, "the trade is credited in full here");

        // 4% of 30,000 = 1,200, rounded to the dollar. 2% of 20,000 = 400.00.
        excise.Amount.Amount.Should().Be(1_200m);
        sales.Amount.Amount.Should().Be(400m);
    }

    /// <summary>The deal's tax is the sum of the components, and nothing else.</summary>
    [Fact]
    public void The_total_is_the_sum_of_every_component()
    {
        var calculation = Price(price: 30_000m, trade: 10_000m);

        calculation.SalesTax.Amount.Should().Be(1_600m);
        calculation.SalesTax.Should().Be(
            calculation.TaxLines.Aggregate(Money.Zero, (sum, line) => sum + line.Amount));
    }

    /// <summary>
    /// A deal with no trade is the case where a single-tax engine looked correct.
    /// </summary>
    /// <remarks>
    /// Worth asserting precisely because it is the case that hid the defect: with
    /// no trade the two bases coincide, so a wrong trade-in policy costs nothing
    /// and a test that only ever priced cash deals would pass against the old
    /// model. The bases must still be reported separately.
    /// </remarks>
    [Fact]
    public void With_no_trade_the_two_bases_coincide_but_are_still_reported_separately()
    {
        var calculation = Price(price: 30_000m, trade: null);

        calculation.TaxLines.Should().HaveCount(2);
        calculation.TaxLines.Should().AllSatisfy(
            line => line.TaxableAmount.Amount.Should().Be(30_000m));
        calculation.SalesTax.Amount.Should().Be(1_800m, "4% + 2% of 30,000");
    }

    /// <summary>The snapshot's scalar tax columns describe the primary component.</summary>
    /// <remarks>
    /// They cannot describe two bases at once, and blending them would produce a
    /// figure that reconciles to neither tax. So they describe the first component
    /// and <c>TaxLines</c> is authoritative.
    /// </remarks>
    [Fact]
    public void The_scalar_columns_describe_the_primary_tax_not_a_blend()
    {
        var calculation = Price(price: 30_000m, trade: 10_000m);

        calculation.TaxableAmount.Amount.Should().Be(30_000m);
        calculation.TaxRate.Should().Be(Percentage.FromPercent(4m));
        calculation.TaxableAmount.Should().Be(calculation.TaxLines[0].TaxableAmount);
    }

    /// <summary>Each tax line carries the source it was read from.</summary>
    /// <remarks>
    /// Per component, because two taxes on one sale come from two different
    /// statutes and a reviewer who read one has not read the other.
    /// </remarks>
    [Fact]
    public void Every_tax_line_carries_its_own_citation()
    {
        var calculation = Price(price: 30_000m, trade: 10_000m);

        calculation.TaxLines.Should().AllSatisfy(
            line => line.SourceCitation.Should().NotBeNullOrWhiteSpace());

        calculation.TaxLines.Select(line => line.SourceCitation).Should().OnlyHaveUniqueItems();
    }

    /// <summary>The step trace names which tax each step belongs to.</summary>
    [Fact]
    public void The_trace_attributes_each_step_to_its_tax()
    {
        var calculation = Price(price: 30_000m, trade: 10_000m);

        calculation.Steps.Select(step => step.Code).Should()
            .Contain("tax.excise.basis")
            .And.Contain("tax.excise.amount")
            .And.Contain("tax.mv_sales.basis")
            .And.Contain("tax.mv_sales.amount")
            .And.Contain("tax.total");

        // The step that explains why the two bases differ, on the step itself
        // rather than only in someone's head.
        calculation.Steps.Single(step => step.Code == "tax.excise.basis")
            .Note.Should().Contain("NOT credited");
    }

    // --------------------------------------------------------- the refusals ----

    /// <summary>
    /// A tax whose rate has not been sourced refuses the deal; it does not cost zero.
    /// </summary>
    /// <remarks>
    /// This is the behaviour that lets the second Oklahoma tax be modelled before
    /// its rate is known. The component exists, its structure is right, and the
    /// engine will not price anything until somebody reads the statute.
    /// </remarks>
    [Fact]
    public void A_tax_with_no_established_rate_refuses_rather_than_charging_nothing()
    {
        var rules = Rules() with
        {
            Taxes = [Excise(), Sales() with { StateRate = null }],
        };

        var result = DealEngine.Calculate(Input(30_000m, 10_000m), rules);

        result.IsFailure.Should().BeTrue();
        result.Error!.Code.Should().Be("deal.rule_set_invalid");
        result.Error!.Message.Should().Contain("mv_sales")
            .And.Contain("not zero");
    }

    /// <summary>Two taxes sharing a code cannot be told apart, so the set is refused.</summary>
    [Fact]
    public void Two_taxes_cannot_share_a_code()
    {
        var rules = Rules() with { Taxes = [Excise(), Excise()] };

        DealEngine.Calculate(Input(30_000m, null), rules).Error!.Message
            .Should().Contain("more than once");
    }

    /// <summary>A rule set naming no tax at all is a rule set nobody finished.</summary>
    [Fact]
    public void A_rule_set_with_no_taxes_is_refused()
    {
        var rules = Rules() with { Taxes = [] };

        DealEngine.Calculate(Input(30_000m, null), rules).Error!.Message
            .Should().Contain("names no tax at all");
    }

    /// <summary>An override replaces every tax at once, and says so.</summary>
    /// <remarks>
    /// With two taxes an override that silently replaced only one of them would be
    /// the worst of both worlds. It replaces the total, emits no per-tax lines, and
    /// the advisory names how many taxes were skipped.
    /// </remarks>
    [Fact]
    public void An_override_replaces_every_tax_and_leaves_no_misleading_breakdown()
    {
        var input = Input(30_000m, 10_000m) with
        {
            LineItems =
            [
                new DealLineItem(
                    LineItemKind.TaxOverride, "tax.exempt", "Exempt: inherited vehicle",
                    Money.Zero),
            ],
        };

        var calculation = DealEngine.Calculate(input, Rules()).Value;

        calculation.SalesTax.Should().Be(Money.Zero);
        calculation.TaxLines.Should().BeEmpty(
            "a breakdown beside an override would be read as what was charged");
        calculation.Advisories.Should().Contain(
            advisory => advisory.Contains("overridden") && advisory.Contains("2 tax(es)"));
    }

    // ----------------------------------------------------------- the fixture --

    private static DealCalculation Price(decimal price, decimal? trade)
    {
        var result = DealEngine.Calculate(Input(price, trade), Rules());

        result.IsSuccess.Should().BeTrue(
            result.IsFailure ? result.Error!.Message : "the rule set should price this deal");

        return result.Value;
    }

    private static DealInput Input(decimal price, decimal? trade) => new()
    {
        DealId = Guid.Parse("0c000000-0000-4000-8000-00000000dd03"),
        DealDate = new DateOnly(2026, 11, 15),
        VehiclePrice = Money.FromDecimal(price),
        Trade = trade is null
            ? null
            : new TradeIn(Money.FromDecimal(trade.Value), Money.Zero),
    };

    /// <summary>
    /// An excise-shaped tax: banded, no trade credit, rounded to the dollar.
    /// </summary>
    /// <remarks>
    /// A single unbounded 4% band rather than Oklahoma's real two-band structure,
    /// because the band arithmetic is already proved by <c>TaxBandTests</c> against
    /// the archived statute. What is being proved here is that this tax sees a
    /// different base from the one beside it.
    /// </remarks>
    private static TaxComponent Excise() => new()
    {
        Code = "excise",
        Label = "Excise tax",
        SourceCitation = "Fixture only — an invented excise statute, not Oklahoma's.",
        Bands = [new TaxBand(null, Percentage.FromPercent(4m))],
        LocalRate = Percentage.Zero,
        TradeInCredit = TradeInCreditPolicy.None,
        Rounding = TaxRounding.Dollars,
    };

    /// <summary>A sales-shaped tax: flat, full trade credit, rounded to the cent.</summary>
    private static TaxComponent Sales() => new()
    {
        Code = "mv_sales",
        Label = "Motor vehicle sales tax",
        SourceCitation = "Fixture only — an invented sales tax statute, not Oklahoma's.",
        StateRate = Percentage.FromPercent(2m),
        LocalRate = Percentage.Zero,
        TradeInCredit = TradeInCreditPolicy.Full,
        Rounding = TaxRounding.Cents,
    };

    private static TaxRuleSet Rules() => new()
    {
        RuleSetId = RuleSetId,
        Version = 1,
        JurisdictionId = JurisdictionId,
        EffectiveFrom = new DateOnly(2026, 1, 1),
        IsApproved = true,
        SourceCitation = "Fixture only. Not a real jurisdiction, and not real rates.",
        Taxes = [Excise(), Sales()],
    };
}
