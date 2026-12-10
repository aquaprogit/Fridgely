namespace Fridgely.Api.Families;

public record FamilyResponse(Guid Id, string Name, string InviteCode, IReadOnlyList<MemberResponse> Members);