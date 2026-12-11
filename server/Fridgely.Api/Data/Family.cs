namespace Fridgely.Api.Data;

public class Family
{
    public const int NameMaxLength = 100;
    public const int TimeZoneMaxLength = 64;

    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string InviteCode { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    /// <summary>Gets or sets the IANA time zone of the family's phones. UTC while unknown.</summary>
    public string? TimeZone { get; set; }

    /// <summary>Gets or sets the family's local date of the last expiry reminder.</summary>
    public DateOnly? LastRemindedOn { get; set; }

    public List<FamilyMember> Members { get; set; } = [];
}