@db
Feature: Database checks
  As a QA engineer
  I want to run validation queries
  So that I can verify backend data state

  Scenario: Validate database connectivity
    When I execute the scalar query "SELECT 1"
    Then the scalar result should be 1
