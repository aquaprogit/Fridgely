namespace Fridgely.Api.Products;

public class ProductSourceUnavailableException(Exception? inner = null)
    : Exception("Open Food Facts could not be reached.", inner);