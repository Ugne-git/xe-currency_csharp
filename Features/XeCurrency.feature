Feature: XE Currency Tables Feature
  User navigates to XE Currency Tables

  @DefaultElements
  Scenario: Verify default currency tables page elements
    Given I am on the XE currency tables page
    Then verify the "Currency and Date" form heading is visible
    And verify the default currency is "USD – US Dollar"
    And verify the default date is yesterday
    And verify the "Live Currency Rates" table heading is visible
    And verify the "Central Bank Rates" table heading is visible

  @CalendarNavigation
  Scenario: Navigate calendar using arrow buttons
    Given I am on the XE currency tables page
    When I open the date picker
    And I click the previous month button
    Then verify the calendar shows a different month
    And verify both navigation buttons are enabled
    When I click the next month button
    Then verify the calendar shows the original month

  @ExchangeRates
  Scenario Outline: Verify per EUR exchange rate for currencies
    Given I am on the XE currency tables page
    When I select date "<Date>"
    And I select currency "<Currency>"
    And I click the confirm button
    Then verify the EUR exchange rate is <ExpectedRate> for currency "<CurrencyCode>"

    Examples:
      | Currency | CurrencyCode | Date       | ExpectedRate       |
      | GBP      | GBP          | 2023-02-01 | 0.8871386636267415 |
      | USD      | USD          | 2023-02-01 | 1.0918121631244302 |
      | GBP      | GBP          | 2022-08-27 | 0.8494195776483949 |
      | USD      | USD          | 2022-08-27 | 0.996683310509376  |
