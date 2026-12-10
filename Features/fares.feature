@fares
Feature: Fares and the destination of the week
  As a traveller
  I want to compare fares and see the full cost before paying
  So that I pick the right flight

  Background:
    Given I open the travel agency

  Scenario: Every fare on the results page is a positive amount
    When I search flights from "Boston" to "London"
    Then every fare is a positive amount with two decimals

  Scenario: The cheapest flight on a route can be chosen
    When I search flights from "Paris" to "Rome"
    And I choose the cheapest flight
    Then I see the reservation message "has been reserved"
    And the reservation summary shows the airline, flight number, price and total cost

  Scenario: The total cost is the price plus the fees and taxes
    When I search flights from "Boston" to "London"
    And I choose flight 1
    Then the total cost equals the price plus the fees and taxes

  Scenario: The destination of the week opens the vacation page
    When I open the destination of the week
    Then the page title is "BlazeDemo - vacation"

  Scenario: The brand link returns from the results to the search page
    When I search flights from "San Diego" to "Cairo"
    And I follow the Travel The World link
    Then I am back on the search page
