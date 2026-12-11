using System.Globalization;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fridgely.Api.Data;

namespace Fridgely.Api.Products;

public class OpenFoodFactsClient(HttpClient http)
{
    private const string Fields = "product_name,brands,quantity,image_front_small_url,lang,categories_tags,"
        + "product_quantity,product_quantity_unit,nutriscore_grade,nutrition";

    /// <returns>Null if the barcode is unknown or its entry has no name.</returns>
    public async Task<Product?> FindAsync(string barcode, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(
                $"api/v3.6/product/{barcode}.json?fields={Fields}",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<Response>(cancellationToken);
            var entry = body?.Product;
            var name = Clean(entry?.Name, Product.NameMaxLength);

            if (entry is null || name is null)
            {
                return null;
            }

            var amount = PackageAmount(entry);

            return new Product
            {
                Barcode = barcode,
                Name = name,
                Brand = Clean(entry.Brands, Product.BrandMaxLength),
                PackageSize = Clean(entry.Quantity, Product.PackageSizeMaxLength),
                ImageUrl = Clean(entry.ImageUrl, Product.ImageUrlMaxLength),
                EnglishCategory = EnglishCategory(entry),
                PackageAmount = amount,
                PackageUnit = amount is null ? null : entry.AmountUnit,
                NutriScore = entry.NutriScore is ['a' or 'b' or 'c' or 'd' or 'e'] grade ? grade : null,
                Nutrition = ReadNutrition(entry.Nutrition?.AggregatedSet?.Nutrients),
            };
        }
        catch (Exception e) when (e is HttpRequestException or JsonException
            || (e is OperationCanceledException && !cancellationToken.IsCancellationRequested))
        {
            throw new ProductSourceUnavailableException(e);
        }
    }

    // Open Food Facts' English names are often missing or untranslated. Its categories are not.
    private static string? EnglishCategory(Entry entry)
    {
        if (entry.Language == "en")
        {
            return null;
        }

        // Categories run from general to specific, for example "en:vegetable-oils", "en:rapeseed-oils".
        var tag = entry.Categories?.LastOrDefault(c => c.StartsWith("en:", StringComparison.Ordinal));
        var words = Clean(tag?[3..].Replace('-', ' '), Product.EnglishCategoryMaxLength);

        return words is null ? null : char.ToUpperInvariant(words[0]) + words[1..];
    }

    // Open Food Facts converts the amount to grams or millilitres, whatever the label says.
    private static decimal? PackageAmount(Entry entry)
    {
        return entry.AmountUnit is "g" or "ml" && Number(entry.Amount) is > 0 and < 1_000_000 and var amount
            ? Math.Round(amount, 3)
            : null;
    }

    // Since API v3.5, nutrition comes as sets; the aggregated one combines them per 100 g or 100 ml.
    private static Nutrition? ReadNutrition(Dictionary<string, Nutrient>? nutrients)
    {
        if (nutrients is null)
        {
            return null;
        }

        decimal? Per100g(string name)
        {
            if (!nutrients.TryGetValue(name, out var nutrient) || Number(nutrient.Value) is not { } value)
            {
                return null;
            }

            // Energy stays in kcal; everything else is converted to grams.
            decimal? grams = nutrient.Unit switch
            {
                "kcal" or "g" => value,
                "mg" => value / 1000,
                "µg" or "mcg" => value / 1_000_000,
                _ => null,
            };

            return grams is >= 0 and < 100_000 ? Math.Round(grams.Value, 2) : null;
        }

        var nutrition = new Nutrition
        {
            EnergyKcal = Per100g("energy-kcal"),
            Proteins = Per100g("proteins"),
            Fat = Per100g("fat"),
            SaturatedFat = Per100g("saturated-fat"),
            Carbohydrates = Per100g("carbohydrates"),
            Sugars = Per100g("sugars"),
            Fiber = Per100g("fiber"),
            Salt = Per100g("salt"),
            Water = Per100g("water"),
        };

        decimal?[] values =
        [
            nutrition.EnergyKcal, nutrition.Proteins, nutrition.Fat, nutrition.SaturatedFat, nutrition.Carbohydrates,
            nutrition.Sugars, nutrition.Fiber, nutrition.Salt, nutrition.Water,
        ];

        return values.Any(v => v is not null) ? nutrition : null;
    }

    // Open Food Facts writes numbers either as numbers or as strings.
    private static decimal? Number(JsonElement? value)
    {
        return value switch
        {
            { ValueKind: JsonValueKind.Number } number when number.TryGetDecimal(out var d) => d,
            { ValueKind: JsonValueKind.String } text when decimal.TryParse(
                text.GetString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var d) => d,
            _ => null,
        };
    }

    private static string? Clean(string? value, int maxLength)
    {
        var trimmed = value?.Trim();

        if (string.IsNullOrEmpty(trimmed))
        {
            return null;
        }

        return trimmed.Length <= maxLength ? trimmed : trimmed[..maxLength];
    }

    private sealed record Response(Entry? Product);

    private sealed record Entry(
        [property: JsonPropertyName("product_name")] string? Name,
        string? Brands,
        string? Quantity,
        [property: JsonPropertyName("image_front_small_url")] string? ImageUrl,
        [property: JsonPropertyName("lang")] string? Language,
        [property: JsonPropertyName("categories_tags")] IReadOnlyList<string>? Categories,
        [property: JsonPropertyName("product_quantity")] JsonElement? Amount,
        [property: JsonPropertyName("product_quantity_unit")] string? AmountUnit,
        [property: JsonPropertyName("nutriscore_grade")] string? NutriScore,
        [property: JsonPropertyName("nutrition")] NutritionSets? Nutrition);

    private sealed record NutritionSets(
        [property: JsonPropertyName("aggregated_set")] NutritionSet? AggregatedSet);

    private sealed record NutritionSet(Dictionary<string, Nutrient>? Nutrients);

    private sealed record Nutrient(JsonElement? Value, string? Unit);
}