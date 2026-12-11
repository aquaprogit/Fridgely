namespace Fridgely.Api.Data;

/// <summary>What a barcode stands for. Shared by all families: it is public data.</summary>
public class Product
{
    public const int BarcodeMaxLength = 14;
    public const int NameMaxLength = 300;
    public const int BrandMaxLength = 200;
    public const int PackageSizeMaxLength = 100;
    public const int ImageUrlMaxLength = 500;
    public const int EnglishCategoryMaxLength = 100;
    public const int PackageUnitMaxLength = 2;
    public const int NutriScoreMaxLength = 1;

    public Guid Id { get; set; }

    public required string Barcode { get; set; }

    public required string Name { get; set; }

    public string? Brand { get; set; }

    public string? PackageSize { get; set; }

    public string? ImageUrl { get; set; }

    /// <summary>Gets or sets what the product is, in English, when its name is in another language.</summary>
    public string? EnglishCategory { get; set; }

    /// <summary>Gets or sets <see cref="PackageSize"/> as a number, in <see cref="PackageUnit"/>.</summary>
    public decimal? PackageAmount { get; set; }

    /// <summary>Gets or sets "g" or "ml".</summary>
    public string? PackageUnit { get; set; }

    /// <summary>Gets or sets the Nutri-Score grade, "a" to "e".</summary>
    public string? NutriScore { get; set; }

    public Nutrition? Nutrition { get; set; }

    /// <summary>
    /// Gets or sets when the package amount, Nutri-Score and nutrition were last read.
    /// Null for products saved before they were read, which get them when first shown in detail.
    /// </summary>
    public DateTimeOffset? DetailsFetchedAt { get; set; }
}