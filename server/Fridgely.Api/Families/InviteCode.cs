using System.Security.Cryptography;

namespace Fridgely.Api.Families;

public static class InviteCode
{
    public const int Length = 8;

    // No 0/O or 1/I, so a code can be read out loud or retyped without mistakes.
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Generate() => RandomNumberGenerator.GetString(Alphabet, Length);

    /// <summary>Accepts what people type: lower case, spaces and dashes.</summary>
    public static string Normalize(string input) =>
        input.Replace(" ", "").Replace("-", "").ToUpperInvariant();
}