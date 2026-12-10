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

    public Guid Id { get; set; }

    public required string Barcode { get; set; }

    public required string Name { get; set; }

    public string? Brand { get; set; }

    public string? PackageSize { get; set; }

    public string? ImageUrl { get; set; }

    /// <summary>Gets or sets what the product is, in English, when its name is in another language.</summary>
    public string? EnglishCategory { get; set; }
}