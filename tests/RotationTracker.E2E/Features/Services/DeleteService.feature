Feature: Delete service
  Deleting a service removes it from its project for good.

  Background:
    Given a project named "Payments" exists
    And project "Payments" has a service named "Checkout API"

  Scenario: Delete a service after confirming
    When I delete the service "Checkout API" from project "Payments" and confirm
    Then project "Payments" lists no services

  Scenario: An unconfirmed delete expires and keeps the service
    When I click delete on the service "Checkout API" in project "Payments"
    And I do not confirm within 5 seconds
    Then the service "Checkout API" in project "Payments" shows "Delete" again
    And project "Payments" lists the service "Checkout API" after reloading

  Scenario: Double-clicking Delete does not delete the service
    When I double-click delete on the service "Checkout API" in project "Payments"
    Then the service "Checkout API" in project "Payments" shows "Confirm delete"
    And project "Payments" lists the service "Checkout API" after reloading

  Scenario: Arming another service disarms the first
    Given project "Payments" has a service named "Refunds API"
    When I click delete on the service "Checkout API" in project "Payments"
    And I wait 3 seconds
    And I click delete on the service "Refunds API" in project "Payments"
    And I wait 3 seconds
    Then the service "Checkout API" in project "Payments" shows "Delete"
    And the service "Refunds API" in project "Payments" shows "Confirm delete"

  Scenario: Only the chosen service is deleted
    Given project "Payments" has a service named "Refunds API"
    And a project named "Billing" exists
    And project "Billing" has a service named "Checkout API"
    When I delete the service "Checkout API" from project "Payments" and confirm
    Then project "Payments" lists the service "Refunds API"
    And project "Payments" does not list the service "Checkout API"
    And project "Billing" lists the service "Checkout API"

  Scenario: A deleted service's name can be used again
    Given I deleted the service "Checkout API" from project "Payments"
    When I create a service named "Checkout API" in project "Payments"
    Then project "Payments" lists the service "Checkout API"

  Scenario: Deleting a service that is already gone
    Given I am on the projects list
    And the service "Checkout API" in project "Payments" was deleted in another tab
    When I delete the service "Checkout API" from project "Payments" and confirm
    Then project "Payments" lists no services
