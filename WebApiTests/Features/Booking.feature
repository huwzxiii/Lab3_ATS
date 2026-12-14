Feature: Restful Booker CRUD
    Тестування CRUD-операцій Web API сервісу бронювання
    https://restful-booker.herokuapp.com/

    Background:
        Given the Restful Booker API is available

    Scenario: Get an authorization token
        When I request a token with username "admin" and password "password123"
        Then the response status code should be 200
        And the response should contain a token

    Scenario: Authorization with wrong credentials is rejected
        When I request a token with username "admin" and password "wrong"
        Then the response status code should be 200
        And the response reason should be "Bad credentials"

    Scenario: Create a new booking (Create)
        When I create a booking with the following data
            | firstname | lastname   | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
            | Nadiia    | Semchyshyn | 150        | true        | 2026-11-01 | 2026-11-05 | Breakfast       |
        Then the response status code should be 200
        And the response should contain a booking id
        And the created booking should match the sent data

    Scenario: Get list of bookings (Read)
        When I request the list of bookings
        Then the response status code should be 200
        And the list of bookings should not be empty

    Scenario: Get a booking by id (Read)
        Given a booking exists for "Ivan" "Petrenko"
        When I get the booking by its id
        Then the response status code should be 200
        And the booking first name should be "Ivan"
        And the booking last name should be "Petrenko"

    Scenario: Filter bookings by name (Read)
        Given a booking exists for "Filter" "Testcase"
        When I search bookings by first name "Filter" and last name "Testcase"
        Then the response status code should be 200
        And the search result should contain the created booking

    Scenario: Fully update a booking (Update - PUT)
        Given a booking exists for "Olena" "Koval"
        And I am authorized
        When I update the booking with the following data
            | firstname | lastname | totalprice | depositpaid | checkin    | checkout   | additionalneeds |
            | Olena     | Shevchuk | 999        | false       | 2026-12-10 | 2026-12-20 | Dinner          |
        Then the response status code should be 200
        And the booking last name should be "Shevchuk"
        And the booking total price should be 999

    Scenario: Partially update a booking (Update - PATCH)
        Given a booking exists for "Taras" "Bondar"
        And I am authorized
        When I partially update the booking first name to "Andrii"
        Then the response status code should be 200
        And the booking first name should be "Andrii"
        And the booking last name should be "Bondar"

    Scenario: Update without token is forbidden
        Given a booking exists for "No" "Token"
        When I update the booking first name to "Hacker" without a token
        Then the response status code should be 403

    Scenario: Delete a booking (Delete)
        Given a booking exists for "Delete" "Me"
        And I am authorized
        When I delete the booking
        Then the response status code should be 201
        When I get the booking by its id
        Then the response status code should be 404

    Scenario Outline: Create bookings with different data
        When I create a booking for "<firstname>" "<lastname>" with price <price> and deposit <deposit>
        Then the response status code should be 200
        And the booking total price should be <price>

        Examples:
            | firstname | lastname | price | deposit |
            | Anna      | Melnyk   | 100   | true    |
            | Bohdan    | Kravets  | 2500  | false   |
            | Sofiia    | Tkachuk  | 1     | true    |
