namespace Fridgely.Api.Data;

/// <summary>
/// Per 100 g, or 100 ml for drinks, as Open Food Facts gives it. Energy is in kcal, the rest in grams.
/// A missing value is unknown, not zero.
/// </summary>
public class Nutrition
{
    public decimal? EnergyKcal { get; set; }

    public decimal? Proteins { get; set; }

    public decimal? Fat { get; set; }

    public decimal? SaturatedFat { get; set; }

    public decimal? Carbohydrates { get; set; }

    public decimal? Sugars { get; set; }

    public decimal? Fiber { get; set; }

    public decimal? Salt { get; set; }

    public decimal? Water { get; set; }
}