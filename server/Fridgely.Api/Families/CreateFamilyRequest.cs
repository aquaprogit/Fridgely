using System.ComponentModel.DataAnnotations;
using Fridgely.Api.Data;

namespace Fridgely.Api.Families;

public record CreateFamilyRequest([Required, MaxLength(Family.NameMaxLength)] string Name);