@auth
Feature: Authentication
  As an API consumer
  I want to authenticate against DummyJSON
  So that I can call endpoints that require an access token

  @AUTH-01
  Scenario: Authenticate a user and store the access token
    Given I have valid credentials for user "emilys"
    When I send a login request
    Then the response status code should be 200
    And the response should contain a well-formed access token
    And the access token should be stored for later requests

  @AUTH-02
  Scenario: Validate the details of the current authenticated user
    Given I am authenticated as "emilys"
    When I request the current authenticated user
    Then the response status code should be 200
    And the authenticated user should have the following details
      | Id | FirstName | LastName |
      | 1  | Emily     | Johnson  |
