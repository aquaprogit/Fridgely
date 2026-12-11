using System.ComponentModel.DataAnnotations;

namespace Fridgely.Api.Inventory;

/// <param name="Amount">Packages used, for example 0.5 for half of one. More than is left uses up the item.</param>
public record UseItemRequest([Required, Range(0.001, 999)] decimal? Amount);