using Fridgely.Api.Data;

namespace Fridgely.Api.Products;

/// <summary>Per 100 g or 100 ml. Energy in kcal, the rest in grams. Null when unknown.</summary>
public record NutritionResponse(
    decimal? EnergyKcal,
    decimal? Proteins,
    decimal? Fat,
    decimal? SaturatedFat,
    decimal? Carbohydrates,
    decimal? Sugars,
    decimal? Fiber,
    decimal? Salt,
    decimal? Water)
{
    public static NutritionResponse? From(Nutrition? nutrition)
    {
        return nutrition is null
            ? null
            : new NutritionResponse(
                nutrition.EnergyKcal,
                nutrition.Proteins,
                nutrition.Fat,
                nutrition.SaturatedFat,
                nutrition.Carbohydrates,
                nutrition.Sugars,
                nutrition.Fiber,
                nutrition.Salt,
                nutrition.Water);
    }
}