using Fridgely.Api.Data;

namespace Fridgely.Api.Products;

public static class Barcode
{
    /// <summary>
    /// Gives every spelling of a barcode the same form, the one Open Food Facts uses:
    /// phones disagree on whether a 12-digit code gets a leading zero.
    /// </summary>
    /// <returns>Null if the input cannot be a retail barcode.</returns>
    public static string? Normalize(string input)
    {
        if (input.Length > Product.BarcodeMaxLength || !input.All(char.IsAsciiDigit))
        {
            return null;
        }

        var digits = input.TrimStart('0');

        return digits.Length switch
        {
            0 => null,
            <= 8 => digits.PadLeft(8, '0'),
            <= 13 => digits.PadLeft(13, '0'),
            _ => digits,
        };
    }
}