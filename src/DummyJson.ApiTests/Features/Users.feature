@users
Feature: Users
  As an API consumer
  I want to query and create users
  So that I can rely on the Users resource behaving as documented

  @USERS-01
  Scenario: Verify how many users have red hair
    When I filter users where "hair.color" is "Red"
    Then the response status code should be 200
    And the filter should return 25 users
    And every returned user should have hair colour "Red"
    And the filtered count should match an independent count across all users

  # DummyJSON simulates writes: the new user is echoed back with a generated id but is not persisted.
  @USERS-02
  Scenario: Add a new user with personal, hair and full address details
    Given I have a new user with the following details
      | Field     | Value  |
      | FirstName | Ada    |
      | LastName  | Byron  |
      | Age       | 36     |
      | Gender    | female |
    And the new user has hair colour "Auburn" and hair type "Curly"
    And the new user lives at the following address
      | Field      | Value             |
      | Address    | 221B Baker Street |
      | City       | London            |
      | State      | Greater London    |
      | StateCode  | LND               |
      | PostalCode | NW1 6XE           |
      | Country    | United Kingdom    |
      | Latitude   | 51.523767         |
      | Longitude  | -0.158555         |
    When I submit the new user
    Then the response status code should be 201
    And the response should contain a newly generated user id
    And the created user in the response should match the submitted details
