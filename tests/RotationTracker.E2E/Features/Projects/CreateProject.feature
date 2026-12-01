Feature: Create project
  A project groups zero or more services.

  Scenario: Create a project
    When I create a project named "Payments"
    Then the project list contains "Payments"

  Scenario: Spaces around a name don't count toward its length
    When I create a project whose name is 100 "x" characters surrounded by spaces
    Then the project list contains a project whose name is 100 "x" characters

  Scenario: Project name is at most 100 characters
    When I create a project whose name is 101 "x" characters
    Then I see the error "Project name must be at most 100 characters."

  Scenario: Project name is required
    When I create a project named ""
    Then I see the error "Project name is required."

  Scenario: A name of only spaces is blank
    When I create a project named "   "
    Then I see the error "Project name is required."

  Scenario Outline: Project name is plain ASCII
    When I create a project named "<name>"
    Then I see the error "Project name may only contain ASCII letters, digits, spaces and punctuation."

    Examples:
      | name        |
      | Café        |
      | Payments 🚀 |

  Scenario: Project names are unique
    Given a project named "Payments" exists
    When I create a project named "Payments"
    Then I see the error "A project named 'Payments' already exists."
    And Create and the name field are enabled

  Scenario: Double-clicking Create creates one project
    When I double-click Create on a project named "Payments"
    Then the project list contains "Payments" exactly once
