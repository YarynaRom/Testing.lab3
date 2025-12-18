using Newtonsoft.Json;

namespace Testing.lab3/*.Models*/
{
    public class AotQuote
    {
        [JsonProperty("quote")]
        public string quote { get; set; }

        [JsonProperty("author")]
        public string author { get; set; }

    }
}