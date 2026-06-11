namespace Domain.Enums;

/// <summary>
/// The kind of stock movement recorded in <c>StockMovements</c>.
/// </summary>
public enum StockMovementType
{
    /// <summary>Goods received into the warehouse.</summary>
    In = 1,

    /// <summary>Goods issued / shipped out of the warehouse.</summary>
    Out = 2,

    /// <summary>Goods moved between warehouses.</summary>
    Transfer = 3,

    /// <summary>Manual stock count correction.</summary>
    Adjustment = 4,

    /// <summary>Goods returned back into the warehouse.</summary>
    Return = 5
}
