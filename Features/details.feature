@details
Feature: Flight results and checkout details
  As a traveller
  I want the results table and the checkout pages to carry the right details
  So that I can trust what I am booking

  Scenario Outline: The results headers name the searched cities and every route lists five flights
    Given I open the travel agency
    When I search flights from "<from>" to "<to>"
    Then I see the heading "Flights from <from> to <to>:"
    And the results table has the columns:
      | Choose          |
      | Flight #        |
      | Airline         |
      | Departs: <from> |
      | Arrives: <to>   |
      | Price           |
    And I see 5 flights

    Examples:
      | from        | to     |
      | Portland    | Berlin |
      | San Diego   | Rome   |
      | Mexico City | Dublin |

  Scenario: The flights are operated by four airlines
    Given I open the travel agency
    When I search flights from "Boston" to "London"
    Then the airlines listed are:
      | Virgin America  |
      | United Airlines |
      | Aer Lingus      |
      | Virgin America  |
      | Lufthansa       |

  Scenario: The purchase form pre-fills the card expiry and leaves Remember me unticked
    Given I open the travel agency
    And I search flights from "Boston" to "London"
    When I choose flight 1
    Then the purchase form field "month" is "11"
    And the purchase form field "year" is "2017"
    And Remember me is not ticked

  Scenario: The purchase form hints every text field with a placeholder
    Given I open the travel agency
    And I search flights from "Boston" to "London"
    When I choose flight 1
    Then the purchase form placeholders are:
      | name         | First Last         |
      | address      | 123 Main St.       |
      | city         | Anytown            |
      | state        | State              |
      | zip code     | 12345              |
      | card number  | Credit Card Number |
      | name on card | John Smith         |

  Scenario: The confirmation JSON mirrors the confirmation table
    Given I open the travel agency
    And I search flights from "Boston" to "London"
    And I choose flight 2
    When I purchase the flight with:
      | name        | Test User        |
      | card number | 4111111111111111 |
    Then the confirmation JSON matches the table for:
      | id         | Id          |
      | status     | Status      |
      | authCode   | Auth Code   |
      | cardNumber | Card Number |
    And the confirmation JSON amount and currency make up the Amount
    And the confirmation JSON links point at the authorization id

  Scenario: The brand link on the confirmation page returns to the search page
    Given I open the travel agency
    And I search flights from "Boston" to "London"
    And I choose flight 1
    And I purchase the flight with an empty form
    When I follow the brand link on the confirmation page
    Then I am back on the search page
