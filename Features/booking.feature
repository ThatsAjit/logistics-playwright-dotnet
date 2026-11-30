@booking
Feature: Flight booking
  As a traveller
  I want to choose a flight and pay for it
  So that I receive a booking confirmation

  Background:
    Given I open the travel agency
    And I search flights from "Boston" to "London"

  Scenario: Choosing a flight opens the purchase page with a reservation summary
    When I choose flight 1
    Then I see the reservation message "has been reserved"
    And the reservation summary shows the airline, flight number, price and total cost

  Scenario: Purchase page offers the card types
    When I choose flight 1
    Then the card types are:
      | Visa             |
      | American Express |
      | Diner's Club     |

  Scenario: Completing the purchase form shows a confirmation
    Given I choose flight 3
    When I purchase the flight with:
      | name           | Test User        |
      | address        | 1 Main St        |
      | city           | Austin           |
      | state          | TX               |
      | zip code       | 73301            |
      | card type      | Visa             |
      | card number    | 4111111111111111 |
      | month          | 12               |
      | year           | 2027             |
      | name on card   | Test User        |
    Then I see the confirmation "Thank you for your purchase today!"
    And the confirmation shows:
      | Status      | PendingCapture   |
      | Amount      | 555 USD          |
      | Card Number | xxxxxxxxxxxx1111 |
      | Auth Code   | 888888           |
    And the confirmation has a numeric Id and a Date

  Scenario: Remember me can be ticked before purchase
    Given I choose flight 2
    When I tick Remember me
    Then Remember me is ticked

  Scenario: The demo accepts an empty purchase form
    Given I choose flight 1
    When I purchase the flight with an empty form
    Then I see the confirmation "Thank you for your purchase today!"
    And the confirmation shows:
      | Status | PendingCapture |
