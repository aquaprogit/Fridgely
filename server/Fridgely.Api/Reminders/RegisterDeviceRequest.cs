using System.ComponentModel.DataAnnotations;
using Fridgely.Api.Data;

namespace Fridgely.Api.Reminders;

public record RegisterDeviceRequest(
    [Required, MaxLength(PushDevice.TokenMaxLength)] string Token,
    [MaxLength(Family.TimeZoneMaxLength)] string? TimeZone);