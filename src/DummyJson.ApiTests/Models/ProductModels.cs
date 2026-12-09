namespace DummyJson.ApiTests.Models;

public sealed record Product(int Id, string Title, decimal Price, decimal DiscountPercentage);

public sealed record ProductListResponse(List<Product> Products, int Total, int Skip, int Limit);

public sealed record UpdateProductTitleRequest(string Title);
