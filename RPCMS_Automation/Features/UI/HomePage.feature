@ui
Feature: Home page
  As a user
  I want to open the UI
  So that I can validate basic app availability

  Scenario: Open home page and verify title
    Given I open the home page
    Then the page title should contain "Playwright"
