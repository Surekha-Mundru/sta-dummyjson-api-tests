@carts
Feature: Carts
  As an API consumer
  I want to create and delete carts
  So that I can rely on the Carts resource behaving as documented

  # "Total discount percentage" is the sum of each product's discountPercentage.
  # It is deliberately different from discountedTotal, which is a price.
  @CARTS-01
  Scenario: Add 5 products to a cart and validate the total discount percentage
    Given I have a cart for user 1 with the following products
      | ProductId | Quantity |
      | 1         | 1        |
      | 2         | 2        |
      | 3         | 1        |
      | 4         | 3        |
      | 5         | 1        |
    When I add the cart
    Then the response status code should be 201
    And the cart should contain 5 products with a total quantity of 8
    And each cart product's discount percentage should match the product catalogue
    And the total discount percentage across the cart should be 62.11

  @CARTS-02
  Scenario: Delete a cart
    When I delete the cart with id 1
    Then the response status code should be 200
    And the response should confirm that cart 1 has been deleted
