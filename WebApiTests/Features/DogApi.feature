Feature: Dog CEO API
    Тестування публічного API з категорії "Animals"
    (https://github.com/public-api-lists/public-api-lists) - https://dog.ceo/dog-api/

    Scenario: Get list of all breeds
        When I request the list of all dog breeds
        Then the dog API response status code should be 200
        And the dog API status should be "success"
        And the breeds list should contain "hound"
        And the breeds list should contain "retriever"

    Scenario: Get a random dog image
        When I request a random dog image
        Then the dog API response status code should be 200
        And the dog API status should be "success"
        And the image url should be a valid image link

    Scenario Outline: Get several random dog images
        When I request <count> random dog images
        Then the dog API response status code should be 200
        And I should receive <count> image urls

        Examples:
            | count |
            | 1     |
            | 3     |
            | 5     |

    Scenario Outline: Get sub-breeds of a breed
        When I request the sub-breeds of "<breed>"
        Then the dog API response status code should be 200
        And the sub-breeds list should contain "<subbreed>"

        Examples:
            | breed     | subbreed |
            | hound     | afghan   |
            | retriever | golden   |
            | bulldog   | french   |

    Scenario: Get a random image of a specific breed
        When I request a random image of breed "husky"
        Then the dog API response status code should be 200
        And the image url should contain "husky"

    Scenario: Request a non-existing breed
        When I request a random image of breed "unicorn"
        Then the dog API response status code should be 404
        And the dog API status should be "error"
