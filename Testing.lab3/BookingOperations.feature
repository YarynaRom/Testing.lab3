Feature: BookingOperations

@booking
Scenario: Create a new booking
  Given I have a booking payload
  When I send a POST request to create a booking
  Then the response status code should be 200
  And the created booking name should be "Jim"

@booking
Scenario: Get booking details
  Given I have a valid booking ID
  When I send a GET request to fetch the booking
  Then the response status code should be 200

@booking
Scenario: Try to get a non-existent booking
  Given I have a non-existent booking ID
  When I send a GET request to fetch the booking
  Then the response status code should be 404
  
  @booking
Scenario: Update the booking
  Given I have a valid booking ID
  And I have an auth token
  When I update the booking name to "James"
  Then the response status code should be 200
  And the created booking name should be "James"

@booking
Scenario: Delete the booking
  Given I have a valid booking ID
  And I have an auth token
  When I delete the booking
  Then the response status code should be 201