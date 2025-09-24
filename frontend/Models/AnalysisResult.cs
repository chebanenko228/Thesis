using System.Text.Json.Serialization;

namespace Blazor_chat_analysis.Models
{
    public class AnalysisResult
    {
        [JsonPropertyName("updated_messages")]
        public float UpdatedMessages { get; set; }

        [JsonPropertyName("total_duration")]
        public double ElapsedSeconds { get; set; }

        [JsonPropertyName("total_messages")]
        public float TotalMessages { get; set; }

        [JsonPropertyName("empty_messages")]
        public int EmptyMessages { get; set; }

        [JsonPropertyName("llama_duration")]
        public double? LlamaSeconds { get; set; }

        [JsonPropertyName("nlp_duration")]
        public double? NLPSeconds { get; set; }
    }
}
