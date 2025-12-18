using Newtonsoft.Json;
using NUnit.Framework;
using RestSharp;
using TechTalk.SpecFlow;
//using Testing.lab3.Models;
using System.Collections.Generic;
using System.Linq;
//using Testing.lab3;

namespace Testing.lab3
{
    [Binding]
    public class AotSteps
    {
        private RestClient client;
        private RestRequest request;
        private RestResponse response;

        [Given(@"the base URL is ""(.*)""")]
        public void GivenTheBaseURLIs(string baseUrl)
        {
            client = new RestClient(baseUrl);
        }

        [When(@"I send a GET request to ""(.*)""")]
        public void WhenISendAGETRequestTo(string resource)
        {
            request = new RestRequest(resource, Method.Get);
            response = client.Execute(request);
        }

        [Then(@"the AOT response status code should be (.*)")]
        public void ThenTheAotResponseStatusCodeShouldBe(int statusCode)
        {
            Assert.AreEqual(statusCode, (int)response.StatusCode, $"Очікуваний код {statusCode}, отримано {(int)response.StatusCode}. Content: {response.Content}");
        }

        [Then(@"the response content should be a valid AOT quote object")]
        public void ThenTheResponseContentShouldBeAValidAOTQuoteObject()
        {
            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                Assert.Fail($"Очікувався статус 200 OK, але отримано {(int)response.StatusCode}. Відповідь: {response.Content}");
            }

            // Перевіряємо, чи об'єкт має властивість 'author'
            var quote = JsonConvert.DeserializeObject<AotQuote>(response.Content);

            Assert.IsNotNull(quote, "Неможливо десеріалізувати відповідь у об'єкт AotQuote. Перевірте модель і відповідь API.");
            Assert.IsFalse(string.IsNullOrWhiteSpace(quote.author), "Поле 'author' відсутнє або пусте.");
        }

        [Then(@"the quote should not be empty")]
        public void ThenTheQuoteShouldNotBeEmpty()
        {
            var quote = JsonConvert.DeserializeObject<AotQuote>(response.Content);
            Assert.IsFalse(string.IsNullOrWhiteSpace(quote.quote), "Поле 'quote' пусте.");
        }


        [Then(@"the response content should contain a list of AOT quotes")]
        public void ThenTheResponseContentShouldContainAListOfAOTQuotes()
        {
            var quotes = JsonConvert.DeserializeObject<List<AotQuote>>(response.Content);
            Assert.IsNotNull(quotes, "Неможливо десеріалізувати відповідь у список AotQuote.");
            Assert.IsTrue(quotes.Any(), "Список цитат виявився порожнім.");
        }

        [Then(@"all returned quotes should belong to ""(.*)""")]
        public void ThenAllReturnedQuotesShouldBelongTo(string expectedCharacter)
        {
            var quotes = JsonConvert.DeserializeObject<List<AotQuote>>(response.Content);

            Assert.IsTrue(quotes.All(q => q.author.Equals(expectedCharacter, System.StringComparison.OrdinalIgnoreCase)),
                $"Знайдено цитати, що належать іншому автору, ніж {expectedCharacter}.");
        }
    }
}