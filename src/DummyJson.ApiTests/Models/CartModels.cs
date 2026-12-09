namespace DummyJson.ApiTests.Models;

public sealed record CartItemRequest(int Id, int Quantity);

public sealed record AddCartRequest(int UserId, List<CartItemRequest> Products);

public sealed record CartProduct(int Id, string Title, decimal Price, int Quantity, decimal Total, decimal DiscountPercentage);

public sealed record Cart(
    int Id,
    List<CartProduct> Products,
    decimal Total,
    decimal DiscountedTotal,
    int UserId,
    int TotalProducts,
    int TotalQuantity,
    bool? IsDeleted,
    DateTimeOffset? DeletedOn);
