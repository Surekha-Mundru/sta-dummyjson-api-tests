using System.Globalization;
using DummyJson.ApiTests.Context;
using DummyJson.ApiTests.Core;
using DummyJson.ApiTests.Endpoints;
using DummyJson.ApiTests.Models;
using NUnit.Framework;
using Reqnroll;

namespace DummyJson.ApiTests.StepDefinitions;

[Binding]
public sealed class ProductSteps(ProductsApi productsApi, ScenarioState state)
{
    // ---------- iPhone 13 Pro ----------

    [When(@"^I search for products matching ""(.*)""$")]
    public async Task WhenISearchForProductsMatching(string term) =>
        state.LastResponse = await productsApi.SearchAsync(term);

    [Then(@"^the search results should contain exactly one product titled ""(.*)""$")]
    public void ThenTheSearchResultsShouldContainExactlyOneProductTitled(string title)
    {
        // Search is a fuzzy match, so assert on the exact title rather than on result position.
        var matches = state.LastResponse.As<ProductListResponse>().Products.Where(p => p.Title == title).ToList();
        Assert.That(matches, Has.Count.EqualTo(1), $"Expected exactly one product titled '{title}'");
    }

    [Then(@"^the product ""(.*)"" should be priced at ([\d.]+)$")]
    public void ThenTheProductShouldBePricedAt(string title, decimal price)
    {
        var product = state.LastResponse.As<ProductListResponse>().Products.Single(p => p.Title == title);
        Assert.That(product.Price, Is.EqualTo(price), $"Price of '{title}'");
    }

    // ---------- Pagination ----------

    [When(@"^I request a page of products with limit (\d+) and skip (\d+) selecting ""(.*)""$")]
    public async Task WhenIRequestAPageOfProducts(int limit, int skip, string select) =>
        state.LastResponse = await productsApi.GetPageAsync(limit, skip, select);

    [Then(@"^the page should contain only (\d+) product with limit (\d+) and skip (\d+)$")]
    public void ThenThePageShouldContainOnly(int count, int limit, int skip)
    {
        var page = state.LastResponse.As<ProductListResponse>();

        Assert.Multiple(() =>
        {
            Assert.That(page.Products, Has.Count.EqualTo(count), "products in the response");
            Assert.That(page.Limit, Is.EqualTo(limit), "limit echoed by the API");
            Assert.That(page.Skip, Is.EqualTo(skip), "skip echoed by the API");
            Assert.That(page.Total, Is.GreaterThan(skip), "catalogue must be large enough to have this position");
        });
    }

    [Then(@"^the paged product should have the following details$")]
    public void ThenThePagedProductShouldHaveTheFollowingDetails(Table table)
    {
        var expected = table.Rows.Single();
        var product = state.LastResponse.As<ProductListResponse>().Products.Single();

        Assert.Multiple(() =>
        {
            Assert.That(product.Id, Is.EqualTo(int.Parse(expected["Id"])), "id");
            Assert.That(product.Title, Is.EqualTo(expected["Title"]), "title");
            Assert.That(product.Price, Is.EqualTo(decimal.Parse(expected["Price"], CultureInfo.InvariantCulture)), "price");
        });
    }

    [Then(@"^the paged product should only expose the fields ""(.*)""$")]
    public void ThenThePagedProductShouldOnlyExposeTheFields(string fields)
    {
        var product = state.LastResponse.Json.Required("products[0]").AsObject();
        var actual = product.Select(p => p.Key).OrderBy(k => k);
        var expected = fields.Split(',').Select(f => f.Trim()).OrderBy(k => k);

        Assert.That(actual, Is.EqualTo(expected), "fields present on the returned product");
    }

    // ---------- Update ----------

    [When(@"^I update the title of product (\d+) to ""(.*)""$")]
    public async Task WhenIUpdateTheTitleOfProduct(int id, string title) =>
        state.LastResponse = await productsApi.UpdateTitleAsync(id, title);

    [Then(@"^the response product should have id (\d+) and title ""(.*)""$")]
    public void ThenTheResponseProductShouldHave(int id, string title)
    {
        var product = state.LastResponse.As<Product>();

        Assert.Multiple(() =>
        {
            Assert.That(product.Id, Is.EqualTo(id), "id");
            Assert.That(product.Title, Is.EqualTo(title), "title");
        });
    }

    /// <summary>
    /// DummyJSON is stateless: a successful PUT must not change the stored record. Checking this
    /// documents the behaviour and would flag it if the API ever started persisting writes.
    /// </summary>
    [Then(@"^product (\d+) should still be titled ""(.*)"" in the dataset$")]
    public async Task ThenProductShouldStillBeTitledInTheDataset(int id, string originalTitle)
    {
        var current = await productsApi.GetByIdAsync(id);
        Assert.That(current.StatusCode, Is.EqualTo(200));
        Assert.That(current.As<Product>().Title, Is.EqualTo(originalTitle),
            "The simulated update appears to have been persisted");
    }
}
