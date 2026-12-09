@products
Feature: Products
  As an API consumer
  I want to search, page through and update products
  So that I can rely on the Products resource behaving as documented

  @PRODUCTS-01
  Scenario: Verify the price of iPhone 13 Pro
    When I search for products matching "iPhone 13 Pro"
    Then the response status code should be 200
    And the search results should contain exactly one product titled "iPhone 13 Pro"
    And the product "iPhone 13 Pro" should be priced at 1099.99

  # The 15th product sits at offset 14, so limit=1&skip=14 returns it and nothing else.
  @PRODUCTS-02
  Scenario: Retrieve the 15th product using pagination
    When I request a page of products with limit 1 and skip 14 selecting "title,price"
    Then the response status code should be 200
    And the page should contain only 1 product with limit 1 and skip 14
    And the paged product should have the following details
      | Id | Title                            | Price  |
      | 15 | Wooden Bathroom Sink With Mirror | 799.99 |
    And the paged product should only expose the fields "id,title,price"

  # DummyJSON simulates writes, so the second check proves the update was not persisted.
  @PRODUCTS-03
  Scenario: Update the title of product 121
    When I update the title of product 121 to "iPhone 5s (Refurbished)"
    Then the response status code should be 200
    And the response product should have id 121 and title "iPhone 5s (Refurbished)"
    And product 121 should still be titled "iPhone 5s" in the dataset
