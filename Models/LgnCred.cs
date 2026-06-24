using Newtonsoft.Json;

namespace VStoDB.Models
{
    public class LgnCred
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("LoginName")]
        public string LoginName { get; set; }

        [JsonProperty("LoginPass")]
        public string LoginPass { get; set; }
    }
}
