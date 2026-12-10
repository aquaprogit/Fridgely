using System.ComponentModel.DataAnnotations;

namespace Fridgely.Api.Families;

public record JoinFamilyRequest([Required, MaxLength(32)] string InviteCode);