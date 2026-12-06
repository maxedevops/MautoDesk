namespace MautoDesk.Sales.Contracts;

/// <summary>
/// The Sales module's public surface.
/// </summary>
/// <remarks>
/// The only project in the Sales module another module may reference. An
/// architecture test fails the build if anything reaches into
/// <c>Sales.Domain</c>, <c>.Application</c> or <c>.Infrastructure</c> from
/// outside — which is what stops the deal engine's internals from becoming
/// everyone's dependency (ADR-0001).
/// </remarks>
public static class SalesPermissions
{
    /// <summary>Read deals the user is on.</summary>
    public const string DealRead = "sales.deal.read";

    /// <summary>Read every deal in the store.</summary>
    public const string DealReadAll = "sales.deal.read.all";

    /// <summary>Create and change deals.</summary>
    public const string DealWrite = "sales.deal.write";

    /// <summary>Approve a deal for contracting.</summary>
    public const string DealApprove = "sales.deal.approve";

    /// <summary>Void a deal.</summary>
    public const string DealVoid = "sales.deal.void";

    /// <summary>Read financing terms, including buy rate and reserve.</summary>
    /// <remarks>
    /// Sensitive. Rate participation is regulated and disclosure-sensitive, so any
    /// screen exposing buy rate against sell rate is gated on this and audited.
    /// </remarks>
    public const string FinanceRead = "sales.deal.finance.read";

    /// <summary>Change financing terms.</summary>
    public const string FinanceWrite = "sales.deal.finance.write";

    /// <summary>See gross profit on a deal.</summary>
    public const string GrossRead = "sales.gross.read";

    /// <summary>Configure dealer fees.</summary>
    public const string FeeWrite = "sales.fee.write";
}

/// <summary>A deal in a list.</summary>
/// <remarks>
/// The money here comes from the current calculation snapshot, never from a
/// column on the deal — there is no such column, on purpose.
/// </remarks>
public sealed record DealSummaryDto(
    Guid Id,
    string DealNumber,
    string Type,
    string Status,
    Guid? VehicleId,
    Guid? CustomerId,
    string? TotalSalePrice,
    string? AmountFinanced,
    string? Payment,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);

/// <summary>A deal and its current figures.</summary>
public sealed record DealDto(
    Guid Id,
    string DealNumber,
    string Type,
    string Status,
    Guid? VehicleId,
    Guid? CustomerId,
    Guid? JurisdictionId,
    Guid? SalespersonId,
    Guid? CurrentCalculationId,
    string? Notes,
    DateTimeOffset? QuotedAt,
    DateTimeOffset? ApprovedAt,
    DateTimeOffset? CancelledAt,
    string? CancelReason,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt,
    DealCalculationDto? CurrentCalculation);

/// <summary>One step of the calculation, as the desking screen shows it.</summary>
/// <remarks>Money is a decimal string, never a JSON number.</remarks>
public sealed record CalculationStepDto(
    int Order,
    string Code,
    string Label,
    string Amount,
    string? RunningTotal,
    string? Note);

/// <summary>
/// One tax on the deal, as the API returns it.
/// </summary>
/// <remarks>
/// <para>
/// A jurisdiction may levy more than one tax on a single sale, on bases that are
/// not the same. Oklahoma levies two, and a trade-in reduces the base of one of
/// them and not the other, so on any deal with a trade there are two taxable
/// amounts and no single rate that explains the total. This is the breakdown a
/// desking screen and a printed contract need in order to say which tax is
/// which.
/// </para>
/// <para>
/// <see cref="DealCalculationDto.SalesTax"/> is the total of every entry here.
/// It is the figure to show a customer as "tax"; these are the figures to show
/// when they ask what it is made of.
/// </para>
/// </remarks>
/// <param name="Code">Stable identifier for the tax, e.g. <c>excise</c>. Safe to key on.</param>
/// <param name="Label">What this tax is called on a contract, e.g. <c>Motor vehicle excise tax</c>.</param>
/// <param name="TaxableAmount">The base this tax was assessed on, as a decimal string.</param>
/// <param name="Rate">
/// The rate applied, as a decimal string. For a graduated tax this is the
/// <em>effective</em> rate — tax divided by base — because a banded tax has no
/// single statutory rate. Do not multiply it back out to re-derive the amount.
/// </param>
/// <param name="Amount">The tax itself, after rounding and any statutory cap.</param>
/// <param name="Basis">Why the base is what it is — whether a trade was credited, and so on.</param>
/// <param name="SourceCitation">The statute or bulletin this tax's figures came from, where one is recorded.</param>
public sealed record TaxLineDto(
    string Code,
    string Label,
    string TaxableAmount,
    string Rate,
    string Amount,
    string? Basis,
    string? SourceCitation);

/// <summary>
/// A calculation snapshot as other modules and the API see it.
/// </summary>
/// <remarks>
/// <para>
/// Every monetary field is a <b>string</b> holding a plain decimal. This is not
/// fussiness: a JSON number is parsed by every JavaScript client into an IEEE-754
/// double, which cannot represent 0.1 exactly. A price that round-trips through
/// one can be wrong by a cent, and this figure is printed on a retail contract.
/// </para>
/// <para>
/// <see cref="Gross"/> and the financing detail are null when the caller lacks
/// the permission to see them, rather than zero. Zero would be a lie a manager
/// might act on.
/// </para>
/// <para>
/// <see cref="TaxableAmount"/> and <see cref="TaxRate"/> describe the
/// <em>primary</em> tax only, and are kept because deployed readers refer to
/// them. Where a jurisdiction levies more than one tax, <see cref="TaxLines"/>
/// is the authoritative breakdown and <see cref="SalesTax"/> is the total.
/// Neither scalar is a blend: an average of two bases, or the sum of two rates
/// charged on different bases, is a figure that reconciles to nothing.
/// </para>
/// </remarks>
public sealed record DealCalculationDto(
    Guid Id,
    Guid DealId,
    int Version,
    string EngineVersion,
    Guid? RuleSetId,
    int? RuleSetVersion,
    DateTimeOffset CalculatedAt,
    string SellingPrice,
    string TradeAllowance,
    string TradePayoff,
    string TradeEquity,
    string TaxableAmount,
    string TaxRate,
    string SalesTax,
    IReadOnlyList<TaxLineDto> TaxLines,
    string TotalFees,
    string TotalStateFees,
    string TotalProducts,
    string Rebates,
    string CashDown,
    string TotalSalePrice,
    string BalanceDue,
    string AmountFinanced,
    DealFinancingDto? Financing,
    DealGrossDto? Gross,
    string? LoanToValue,
    IReadOnlyList<CalculationStepDto> Steps,
    IReadOnlyList<string> Advisories,
    string ContentHash);

/// <summary>The financing figures, where the deal is financed.</summary>
public sealed record DealFinancingDto(
    string Apr,
    int TermMonths,
    string Payment,
    int PaymentCount,
    string FinanceCharge,
    string TotalOfPayments,
    string PaymentMethod);

/// <summary>Gross profit, gated behind <see cref="SalesPermissions.GrossRead"/>.</summary>
public sealed record DealGrossDto(
    string? VehicleCost,
    string FrontGross,
    string BackGross,
    string TotalGross);
