@api
Feature: Users API
  As a consumer
  I want to call the users endpoint
  So that API behavior can be validated

  Scenario: Get user details
    When I send a GET request to "/users/1"
    Then the API response status code should be 200
    And the API response should contain a value for "name"
