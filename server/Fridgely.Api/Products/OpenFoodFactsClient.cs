using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Fridgely.Api.Data;

namespace Fridgely.Api.Products;

public class OpenFoodFactsClient(HttpClient http)
{
    /// <returns>Null if the barcode is unknown or its entry has no name.</returns>
    public async Task<Product?> FindAsync(string barcode, CancellationToken cancellationToken)
    {
        try
        {
            using var response = await http.GetAsync(
                $"api/v3.6/product/{barcode}.json?fields=product_name,brands,quantity,image_front_small_url,lang,categories_tags",
                cancellationToken);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadFromJsonAsync<Response>(cancellationToken);
            var name = Clean(body?.Product?.Name, Product.NameMaxLength);

            return name is null
                ? null
                : new Product
                {
                    Barcode = barcode,
                    Name = name,
                    Brand = Clean(body!.Product!.Brands, Product.BrandMaxLength),
                    PackageSize = Clean(body.Product.Quantity, Product.PackageSizeMaxLength),
                    ImageUrl = Clean(body.Product.ImageUrl, Product.ImageUrlMaxLength),
                    EnglishCategory = EnglishCategory(body.Product),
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
        [property: JsonPropertyName("categories_tags")] IReadOnlyList<string>? Categories);
}