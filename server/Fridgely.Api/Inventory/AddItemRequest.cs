using System.ComponentModel.DataAnnotations;

namespace Fridgely.Api.Inventory;

public record AddItemRequest(
    [Required] string Barcode,
    [Required] DateOnly? ExpiresOn,
    [Range(1, 999)] int Quantity = 1);