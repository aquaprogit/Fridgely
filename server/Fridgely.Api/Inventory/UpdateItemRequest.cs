using System.ComponentModel.DataAnnotations;

namespace Fridgely.Api.Inventory;

/// <summary>Fields left out stay as they are.</summary>
public record UpdateItemRequest(DateOnly? ExpiresOn, [Range(1, 999)] int? Quantity);