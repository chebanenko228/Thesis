using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class SentimentCorrelationPerDayDto
    {
        [JsonPropertyName("day")]
        public string Day { get; set; }

        [JsonPropertyName("pearson_correlation")]
        public float PearsonCorrelation { get; set; }

        [JsonPropertyName("count")]
        public int Count { get; set; }
    }
}
