Feature: Create project
  A project groups one or more services.

  Scenario: Create a project
    When I create a project named "Payments"
    Then the project list contains "Payments"

  Scenario: Project names are unique
    Given a project named "Payments" exists
    When I create a project named "Payments"
    Then I see the error "A project named 'Payments' already exists."

  Scenario: Project name is required
    When I create a project named ""
    Then I see the error "Project name is required."

  Scenario: Whitespace-only project name is required
    When I create a project named "   "
    Then I see the error "Project name is required."

  Scenario: Error clears when the name is edited
    When I create a project named ""
    Then I see the error "Project name is required."
    When I change the name to "Payments"
    Then I see no error

  Scenario: Surrounding spaces don't count toward the name length
    When I create a project named with 100 characters and a leading and trailing space
    Then the project list contains that name without the spaces

  Scenario: Project name too long
    When I create a project named with 101 characters
    Then I see the error "Project name must be at most 100 characters."
