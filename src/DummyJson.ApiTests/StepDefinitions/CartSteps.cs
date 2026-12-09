using DummyJson.ApiTests.Context;
using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Endpoints;
using DummyJson.ApiTests.Models;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class CartSteps(CartsApi cartsApi, ProductsApi productsApi, ScenarioState state, IReqnrollOutputHelper output)
{
    private AddCartRequest? _cart;

    // ---------- Add cart ----------

    [Given(@"^I have a cart for user (\d+) with the following products$")]
    public void GivenIHaveACartForUser(int userId, Table table) =>
        _cart = new AddCartRequest(
            userId,
            table.Rows.Select(r => new CartItemRequest(int.Parse(r["ProductId"]), int.Parse(r["Quantity"]))).ToList());

    [When(@"^I add the cart$")]
    public async Task WhenIAddTheCart() =>
        state.LastResponse = await cartsApi.AddAsync(_cart!);

    [Then(@"^the cart should contain (\d+) products with a total quantity of (\d+)$")]
    public void ThenTheCartShouldContain(int products, int quantity)
    {
        var cart = state.LastResponse.As<Cart>();

        Assert.Multiple(() =>
        {
            Assert.That(cart.Products, Has.Count.EqualTo(products), "products array");
            Assert.That(cart.TotalProducts, Is.EqualTo(products), "totalProducts");
            Assert.That(cart.TotalQuantity, Is.EqualTo(quantity), "totalQuantity");
            Assert.That(cart.UserId, Is.EqualTo(_cart!.UserId), "userId");
            Assert.That(cart.Products.Select(p => p.Id), Is.EquivalentTo(_cart.Products.Select(p => p.Id)), "product ids");
        });
    }

    /// <summary>
    /// The expected total in the feature is only meaningful if each per-product percentage is right,
    /// so check every line against the live catalogue before checking the sum.
    /// </summary>
    [Then(@"^each cart product's discount percentage should match the product catalogue$")]
    public async Task ThenEachCartProductsDiscountPercentageShouldMatchTheCatalogue()
    {
        var catalogueResponse = await productsApi.GetAllAsync(select: "discountPercentage");
        Assert.That(catalogueResponse.StatusCode, Is.EqualTo(200), "Could not load the product catalogue");

        var catalogue = catalogueResponse.As<ProductListResponse>().Products
            .ToDictionary(p => p.Id, p => p.DiscountPercentage);

        Assert.Multiple(() =>
        {
            foreach (var line in state.LastResponse.As<Cart>().Products)
                Assert.That(line.DiscountPercentage, Is.EqualTo(catalogue[line.Id]),
                    $"discountPercentage for product {line.Id} ({line.Title})");
        });
    }

    [Then(@"^the total discount percentage across the cart should be ([\d.]+)$")]
    public void ThenTheTotalDiscountPercentageShouldBe(decimal expected)
    {
        var cart = state.LastResponse.As<Cart>();
        var totalDiscountPercentage = Math.Round(cart.Products.Sum(p => p.DiscountPercentage), 2);

        // Logged for context only: this is the *price* saving, a different figure from the one asserted.
        var effectiveSaving = cart.Total == 0 ? 0 : Math.Round((cart.Total - cart.DiscountedTotal) / cart.Total * 100, 2);
        output.WriteLine($"Sum of discountPercentage = {totalDiscountPercentage}%; " +
                         $"price saving = {cart.Total - cart.DiscountedTotal:F2} ({effectiveSaving}% of {cart.Total:F2})");

        Assert.That(totalDiscountPercentage, Is.EqualTo(expected), "Sum of discountPercentage across the cart");
    }

    // ---------- Delete cart ----------

    [When(@"^I delete the cart with id (\d+)$")]
    public async Task WhenIDeleteTheCartWithId(int id) =>
        state.LastResponse = await cartsApi.DeleteAsync(id);

    [Then(@"^the response should confirm that cart (\d+) has been deleted$")]
    public void ThenTheResponseShouldConfirmThatCartHasBeenDeleted(int id)
    {
        var cart = state.LastResponse.As<Cart>();

        Assert.Multiple(() =>
        {
            Assert.That(cart.Id, Is.EqualTo(id), "id");
            Assert.That(cart.IsDeleted, Is.True, "isDeleted");
            Assert.That(cart.DeletedOn, Is.Not.Null, "deletedOn");
            Assert.That(cart.DeletedOn!.Value, Is.EqualTo(DateTimeOffset.UtcNow).Within(TimeSpan.FromHours(1)),
                "deletedOn should be a current timestamp");
        });
    }
}
