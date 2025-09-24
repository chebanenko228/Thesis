using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class MessageDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("user_name")]
        public string UserName { get; set; }

        [JsonPropertyName("text")]
        public string? Text { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonPropertyName("nlp_sentiment")]
        public float? NLPSentiment { get; set; }

        [JsonPropertyName("llama_sentiment")]
        public float? Llama3Sentiment { get; set; }
    }
}
