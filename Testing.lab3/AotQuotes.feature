Feature: AttackOnTitanQuotesAPI
  Мета: Тестування API цитат з Attack on Titan (AOT)

@aot
Scenario: Get a single random quote
  Given the base URL is "https://aot-api.vercel.app/"
  When I send a GET request to "/quote"
  Then the AOT response status code should be 200
  And the response content should be a valid AOT quote object
  And the quote should not be empty
