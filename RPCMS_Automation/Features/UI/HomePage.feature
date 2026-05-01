@ui
Feature: Home page
  As a user
  I want to open the UI
  So that I can validate basic app availability

  Scenario Outline: Open home page and verify title
    Given I open the home page at "<base_url>"
    Then the page title should contain "<expected_title>"

    Examples:
      | base_url               | expected_title |
      | https://playwright.dev | Playwright     |
