namespace Fridgely.Api.Data;

public class Family
{
    public const int NameMaxLength = 100;

    public Guid Id { get; set; }

    public required string Name { get; set; }

    public required string InviteCode { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public List<FamilyMember> Members { get; set; } = [];
}