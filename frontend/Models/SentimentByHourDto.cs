using System.Text.Json.Serialization;

// Модель для розрахунку сентименту по днях сесії
namespace Blazor_chat_analysis.Models
{
    public class SentimentByHourDto
    {
        [JsonPropertyName("hour")]
        public int Hour { get; set; }

        [JsonPropertyName("llama_sentiment")]
        public float? LlamaSentiment { get; set; }

        [JsonPropertyName("nlp_sentiment")]
        public float NlpSentiment { get; set; }
    }
}
