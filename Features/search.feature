@search
Feature: Flight search
  As a traveller
  I want to search flights between cities
  So that I can pick one to book

  Scenario: Home page lists departure and destination cities
    Given I open the travel agency
    Then the departure cities are:
      | Paris        |
      | Philadelphia |
      | Boston       |
      | Portland     |
      | San Diego    |
      | Mexico City  |
      | São Paolo    |
    And the destination cities are:
      | Buenos Aires |
      | Rome         |
      | London       |
      | Berlin       |
      | New York     |
      | Dublin       |
      | Cairo        |

  Scenario Outline: Searching a route shows the flights for that route
    Given I open the travel agency
    When I search flights from "<from>" to "<to>"
    Then I see the heading "Flights from <from> to <to>:"
    And I see 5 flights

    Examples:
      | from      | to     |
      | Boston    | London |
      | Paris     | Rome   |
      | San Diego | Cairo  |

  Scenario: Every flight shows number, airline, times and a price
    Given I open the travel agency
    When I search flights from "Boston" to "London"
    Then every flight has a flight number, an airline, departure and arrival times and a price
