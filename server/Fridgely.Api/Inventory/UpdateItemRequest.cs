using System.ComponentModel.DataAnnotations;

namespace Fridgely.Api.Inventory;

/// <summary>Fields left out stay as they are.</summary>
/// <param name="Quantity">Packages left. A fraction is an opened package.</param>
public record UpdateItemRequest(DateOnly? ExpiresOn, [Range(0.001, 999)] decimal? Quantity);