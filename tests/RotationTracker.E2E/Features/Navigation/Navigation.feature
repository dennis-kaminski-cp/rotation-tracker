Feature: Navigation
  Every page shows the app shell, so the project list is one click away.

  Scenario: The app bar shows the app name
    Given I am on the new project page
    Then I see "Rotation Tracker" in the app bar

  Scenario: Projects is reachable from the navigation
    Given I am on the new project page
    When I follow "Projects" in the navigation
    Then I see the project list

  Scenario: An unknown page keeps the navigation
    When I open a page that doesn't exist
    Then I see "Projects" in the navigation

  Scenario: The browser tab names the page
    Given I am on the new project page
    Then the browser tab shows "New project"
